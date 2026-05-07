using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagerAPI.DTOs.Auth;
using TaskManagerAPI.Services;

namespace TaskManagerAPI.Controllers;

/// <summary>
/// User authentication: register a new account, obtain tokens, refresh tokens, and log out.
/// Access tokens are valid for <b>15 minutes</b>; use the refresh token to obtain a new pair
/// without re-entering credentials.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService) => _authService = authService;

    private string? ClientIp =>
        HttpContext.Connection.RemoteIpAddress?.ToString();

    private int GetUserId() =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // ── Register ──────────────────────────────────────────────────────────────

    /// <summary>Register a new user account.</summary>
    /// <remarks>
    /// Passwords are hashed with BCrypt before storage.
    /// On success, both an access token and a refresh token are returned immediately —
    /// no separate login call is needed.
    /// </remarks>
    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(AuthResponseDto), 201)]
    [ProducesResponseType(typeof(object), 400)]
    [ProducesResponseType(typeof(object), 409)]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        var result = await _authService.RegisterAsync(dto, ClientIp);
        return CreatedAtAction(nameof(Register), result);
    }

    // ── Login ─────────────────────────────────────────────────────────────────

    /// <summary>Log in and receive a short-lived access token and a 30-day refresh token.</summary>
    /// <remarks>
    /// Include the access token in the <c>Authorization: Bearer {token}</c> header.
    /// When it expires, call <c>POST /api/auth/refresh</c> with your refresh token
    /// to obtain a new pair without re-entering credentials.
    /// </remarks>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(AuthResponseDto), 200)]
    [ProducesResponseType(typeof(object), 401)]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var result = await _authService.LoginAsync(dto, ClientIp);
        return Ok(result);
    }

    // ── Refresh ───────────────────────────────────────────────────────────────

    /// <summary>Exchange a refresh token for a new access + refresh token pair.</summary>
    /// <remarks>
    /// Refresh tokens are **rotated** on every use — always store the latest
    /// <c>refreshToken</c> value returned by this endpoint.
    ///
    /// If a previously used (revoked) token is submitted, the entire token family
    /// for that user is revoked as a theft-detection measure.
    /// </remarks>
    [HttpPost("refresh")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(AuthResponseDto), 200)]
    [ProducesResponseType(typeof(object), 400)]
    [ProducesResponseType(typeof(object), 401)]
    public async Task<IActionResult> Refresh([FromBody] RefreshTokenDto dto)
    {
        var result = await _authService.RefreshTokenAsync(dto.RefreshToken, ClientIp);
        return Ok(result);
    }

    // ── Logout ────────────────────────────────────────────────────────────────

    /// <summary>
    /// Revoke a specific refresh token (logout from the current device).
    /// The access token will continue to work until it expires naturally (up to 15 minutes).
    /// </summary>
    [HttpPost("logout")]
    [Authorize]
    [ProducesResponseType(204)]
    [ProducesResponseType(typeof(object), 400)]
    public async Task<IActionResult> Logout([FromBody] LogoutDto dto)
    {
        await _authService.LogoutAsync(dto.RefreshToken, ClientIp);
        return NoContent();
    }

    /// <summary>
    /// Revoke all active refresh tokens for the authenticated user (logout from all devices).
    /// Useful after a password change or suspected account compromise.
    /// </summary>
    [HttpPost("logout-all")]
    [Authorize]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    public async Task<IActionResult> LogoutAll()
    {
        await _authService.LogoutAllAsync(GetUserId(), ClientIp);
        return NoContent();
    }
}
