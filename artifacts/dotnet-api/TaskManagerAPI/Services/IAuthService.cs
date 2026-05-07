using TaskManagerAPI.DTOs.Auth;

namespace TaskManagerAPI.Services;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterDto dto, string? ipAddress = null);
    Task<AuthResponseDto> LoginAsync(LoginDto dto, string? ipAddress = null);

    /// <summary>
    /// Validate an active refresh token, revoke it, issue a rotated replacement,
    /// and return a fresh access + refresh token pair.
    /// </summary>
    Task<AuthResponseDto> RefreshTokenAsync(string token, string? ipAddress = null);

    /// <summary>Revoke a single refresh token (logout from one device).</summary>
    Task LogoutAsync(string token, string? ipAddress = null);

    /// <summary>Revoke all active refresh tokens for a user (logout from all devices).</summary>
    Task LogoutAllAsync(int userId, string? ipAddress = null);
}
