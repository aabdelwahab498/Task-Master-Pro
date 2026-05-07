using System.ComponentModel.DataAnnotations;

namespace TaskManagerAPI.DTOs.Auth;

/// <summary>Payload to exchange a refresh token for a new token pair.</summary>
public class RefreshTokenDto
{
    /// <summary>The refresh token obtained from a previous login or refresh call.</summary>
    [Required]
    public string RefreshToken { get; set; } = string.Empty;
}
