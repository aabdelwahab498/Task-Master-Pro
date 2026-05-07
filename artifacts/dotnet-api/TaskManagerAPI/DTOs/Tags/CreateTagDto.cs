using System.ComponentModel.DataAnnotations;

namespace TaskManagerAPI.DTOs.Tags;

/// <summary>Payload to create a new tag.</summary>
public class CreateTagDto
{
    /// <summary>Display name of the tag. Must be unique for the authenticated user.</summary>
    [Required]
    [MinLength(1)]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    /// <summary>Optional hex color string, e.g. <c>#6366f1</c>.</summary>
    [RegularExpression(@"^#[0-9A-Fa-f]{6}$", ErrorMessage = "Color must be a valid 6-digit hex color (e.g. #6366f1).")]
    public string? Color { get; set; }
}
