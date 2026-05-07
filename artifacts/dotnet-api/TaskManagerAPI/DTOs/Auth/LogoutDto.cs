using System.ComponentModel.DataAnnotations;

namespace TaskManagerAPI.DTOs.Auth;

/// <summary>Payload to revoke a specific refresh token.</summary>
public class LogoutDto
{
    /// <summary>The refresh token to revoke. After revocation it cannot be used to refresh.</summary>
    [Required]
    public string RefreshToken { get; set; } = string.Empty;
}
