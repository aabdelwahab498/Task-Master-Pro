using System.ComponentModel.DataAnnotations;

namespace TaskManagerAPI.DTOs.Tags;

/// <summary>Payload to update an existing tag. All fields are optional.</summary>
public class UpdateTagDto
{
    /// <summary>New display name. Must be unique for the authenticated user.</summary>
    [MinLength(1)]
    [MaxLength(50)]
    public string? Name { get; set; }

    /// <summary>New hex color string, e.g. <c>#6366f1</c>. Send an empty string to clear it.</summary>
    [RegularExpression(@"^(#[0-9A-Fa-f]{6})?$", ErrorMessage = "Color must be a valid 6-digit hex color (e.g. #6366f1) or an empty string to clear.")]
    public string? Color { get; set; }
}
