using System.ComponentModel.DataAnnotations;

namespace TaskManagerAPI.DTOs.Comments;

/// <summary>Payload to add a comment to a task.</summary>
public class CreateCommentDto
{
    /// <summary>Body text of the comment (Markdown supported).</summary>
    [Required]
    [MinLength(1)]
    [MaxLength(4000)]
    public string Content { get; set; } = string.Empty;
}
