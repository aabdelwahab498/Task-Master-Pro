namespace TaskManagerAPI.DTOs.Auth;

/// <summary>
/// Authentication response returned on successful login, registration, or token refresh.
/// The <c>token</c> is a short-lived JWT (15 minutes); use <c>refreshToken</c>
/// to obtain a new token pair without re-entering credentials.
/// </summary>
public class AuthResponseDto
{
    /// <summary>Signed JWT bearer token. Valid for 15 minutes. Send as <c>Authorization: Bearer {token}</c>.</summary>
    public string Token { get; set; } = string.Empty;

    /// <summary>UTC timestamp when the access token expires.</summary>
    public DateTime ExpiresAt { get; set; }

    /// <summary>
    /// Long-lived opaque refresh token (valid 30 days).
    /// Exchange it at <c>POST /api/auth/refresh</c> for a new token pair.
    /// Rotated on every use — store the latest value returned.
    /// </summary>
    public string RefreshToken { get; set; } = string.Empty;

    /// <summary>UTC timestamp when the refresh token expires.</summary>
    public DateTime RefreshTokenExpiresAt { get; set; }

    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    /// <summary>User's role claim included in the JWT. Currently <c>User</c> or <c>Admin</c>.</summary>
    public string Role { get; set; } = "User";
}
