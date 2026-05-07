using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TaskManagerAPI.Data;
using TaskManagerAPI.DTOs.Auth;
using TaskManagerAPI.Models;
using TaskManagerAPI.Repositories;

namespace TaskManagerAPI.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepo;
    private readonly AppDbContext _context;
    private readonly IConfiguration _config;

    // Access token lifetime — short by design; refresh tokens handle long sessions.
    private static readonly TimeSpan AccessTokenLifetime = TimeSpan.FromMinutes(15);

    // Refresh token lifetime — 30 days.
    private static readonly TimeSpan RefreshTokenLifetime = TimeSpan.FromDays(30);

    public AuthService(IUserRepository userRepo, AppDbContext context, IConfiguration config)
    {
        _userRepo = userRepo;
        _context = context;
        _config = config;
    }

    // ── Register ──────────────────────────────────────────────────────────────

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto, string? ipAddress = null)
    {
        if (await _userRepo.EmailExistsAsync(dto.Email))
            throw new InvalidOperationException("Email already in use.");

        var user = new AppUser
        {
            Username = dto.Username,
            Email = dto.Email.ToLower(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = "User"
        };

        var created = await _userRepo.CreateAsync(user);
        return await BuildAuthResponseAsync(created, ipAddress);
    }

    // ── Login ─────────────────────────────────────────────────────────────────

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto, string? ipAddress = null)
    {
        var user = await _userRepo.GetByEmailAsync(dto.Email)
            ?? throw new UnauthorizedAccessException("Invalid email or password.");

        if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid email or password.");

        return await BuildAuthResponseAsync(user, ipAddress);
    }

    // ── Refresh ───────────────────────────────────────────────────────────────

    public async Task<AuthResponseDto> RefreshTokenAsync(string token, string? ipAddress = null)
    {
        var existing = await _context.RefreshTokens
            .Include(rt => rt.User)
            .FirstOrDefaultAsync(rt => rt.Token == token)
            ?? throw new UnauthorizedAccessException("Invalid refresh token.");

        if (existing.IsRevoked)
        {
            // Token has been reused after revocation — potential token theft.
            // Revoke the entire family (all active tokens for this user) as a precaution.
            await RevokeDescendantsAsync(existing, ipAddress, "Reuse detected — entire token family revoked.");
            await _context.SaveChangesAsync();
            throw new UnauthorizedAccessException("Refresh token has been revoked. Please log in again.");
        }

        if (existing.IsExpired)
            throw new UnauthorizedAccessException("Refresh token has expired. Please log in again.");

        // Rotate: revoke the old token and issue a replacement.
        var newRefreshToken = GenerateRefreshToken(existing.UserId, ipAddress);
        existing.RevokedAt = DateTime.UtcNow;
        existing.RevokedByIp = ipAddress;
        existing.ReplacedByToken = newRefreshToken.Token;

        _context.RefreshTokens.Add(newRefreshToken);
        await _context.SaveChangesAsync();

        // Issue a new access token.
        var accessToken = BuildAccessToken(existing.User);
        return BuildResponse(existing.User, accessToken, newRefreshToken);
    }

    // ── Logout ────────────────────────────────────────────────────────────────

    public async Task LogoutAsync(string token, string? ipAddress = null)
    {
        var existing = await _context.RefreshTokens
            .FirstOrDefaultAsync(rt => rt.Token == token);

        // Silent no-op if token is not found or already inactive.
        if (existing is null || !existing.IsActive) return;

        existing.RevokedAt = DateTime.UtcNow;
        existing.RevokedByIp = ipAddress;
        await _context.SaveChangesAsync();
    }

    public async Task LogoutAllAsync(int userId, string? ipAddress = null)
    {
        var activeTokens = await _context.RefreshTokens
            .Where(rt => rt.UserId == userId && rt.RevokedAt == null && rt.ExpiresAt > DateTime.UtcNow)
            .ToListAsync();

        foreach (var rt in activeTokens)
        {
            rt.RevokedAt = DateTime.UtcNow;
            rt.RevokedByIp = ipAddress;
        }

        await _context.SaveChangesAsync();
    }

    // ── Private helpers ───────────────────────────────────────────────────────

    private async Task<AuthResponseDto> BuildAuthResponseAsync(AppUser user, string? ipAddress)
    {
        // Clean up expired tokens for this user before adding new ones.
        await RemoveExpiredTokensAsync(user.Id);

        var accessToken = BuildAccessToken(user);
        var refreshToken = GenerateRefreshToken(user.Id, ipAddress);

        _context.RefreshTokens.Add(refreshToken);
        await _context.SaveChangesAsync();

        return BuildResponse(user, accessToken, refreshToken);
    }

    private (string token, DateTime expiresAt) BuildAccessToken(AppUser user)
    {
        var secret = _config["Jwt:Secret"] ?? throw new InvalidOperationException("JWT secret not configured.");
        var issuer = _config["Jwt:Issuer"] ?? "TaskManagerAPI";
        var audience = _config["Jwt:Audience"] ?? "TaskManagerClient";

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expiresAt = DateTime.UtcNow.Add(AccessTokenLifetime);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role),
            // jti prevents token reuse in scenarios where revocation checking is added later
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: expiresAt,
            signingCredentials: creds
        );

        return (new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
    }

    private static RefreshToken GenerateRefreshToken(int userId, string? ipAddress)
    {
        // 64 cryptographically random bytes → URL-safe Base64 string (88 chars, no padding issues).
        var randomBytes = RandomNumberGenerator.GetBytes(64);
        return new RefreshToken
        {
            Token = Convert.ToBase64String(randomBytes)
                .Replace('+', '-').Replace('/', '_').TrimEnd('='),
            UserId = userId,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.Add(RefreshTokenLifetime),
            CreatedByIp = ipAddress
        };
    }

    private static AuthResponseDto BuildResponse(
        AppUser user,
        (string token, DateTime expiresAt) access,
        RefreshToken refresh) => new()
    {
        Token = access.token,
        ExpiresAt = access.expiresAt,
        RefreshToken = refresh.Token,
        RefreshTokenExpiresAt = refresh.ExpiresAt,
        UserId = user.Id,
        Username = user.Username,
        Email = user.Email,
        Role = user.Role
    };

    /// <summary>
    /// Recursively revoke all tokens in the same family as <paramref name="compromised"/>.
    /// Called when token reuse after revocation is detected.
    /// </summary>
    private async Task RevokeDescendantsAsync(RefreshToken compromised, string? ipAddress, string reason)
    {
        var allTokens = await _context.RefreshTokens
            .Where(rt => rt.UserId == compromised.UserId && rt.RevokedAt == null && rt.ExpiresAt > DateTime.UtcNow)
            .ToListAsync();

        foreach (var rt in allTokens)
        {
            rt.RevokedAt = DateTime.UtcNow;
            rt.RevokedByIp = ipAddress;
        }
    }

    /// <summary>Remove expired (but not active) tokens to keep the table lean.</summary>
    private async Task RemoveExpiredTokensAsync(int userId)
    {
        var expired = await _context.RefreshTokens
            .Where(rt => rt.UserId == userId && rt.ExpiresAt <= DateTime.UtcNow)
            .ToListAsync();

        if (expired.Count > 0)
        {
            _context.RefreshTokens.RemoveRange(expired);
            await _context.SaveChangesAsync();
        }
    }
}
