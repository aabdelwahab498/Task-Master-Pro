using System.ComponentModel.DataAnnotations;
using TaskManagerAPI.Models;

namespace TaskManagerAPI.DTOs.Tasks;

/// <summary>Payload to create a new task.</summary>
public class CreateTaskDto
{
    /// <summary>Short title (required, 1–200 characters).</summary>
    [Required]
    [MinLength(1)]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    /// <summary>Optional long-form description (up to 2 000 characters).</summary>
    [MaxLength(2000)]
    public string? Description { get; set; }

    /// <summary>Initial priority. Defaults to <c>Medium</c> when omitted.</summary>
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;

    /// <summary>Optional due date in ISO-8601 format.</summary>
    public DateTime? DueDate { get; set; }

    /// <summary>
    /// When set, the new task is created as a subtask of this parent.
    /// The parent must belong to the authenticated user.
    /// </summary>
    public int? ParentTaskId { get; set; }

    /// <summary>
    /// IDs of existing tags (owned by the authenticated user) to apply immediately on creation.
    /// </summary>
    public List<int> TagIds { get; set; } = new();
}
