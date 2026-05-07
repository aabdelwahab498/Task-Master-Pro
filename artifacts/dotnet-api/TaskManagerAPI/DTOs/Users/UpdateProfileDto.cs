using System.ComponentModel.DataAnnotations;

namespace TaskManagerAPI.DTOs.Users;

/// <summary>Payload to update the authenticated user's profile.</summary>
public class UpdateProfileDto
{
    /// <summary>New display name (3–50 characters).</summary>
    [MinLength(3)]
    [MaxLength(50)]
    public string? Username { get; set; }
}
