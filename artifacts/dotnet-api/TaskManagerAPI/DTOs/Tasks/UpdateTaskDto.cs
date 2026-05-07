using System.ComponentModel.DataAnnotations;
using TaskManagerAPI.Models;

namespace TaskManagerAPI.DTOs.Tasks;

/// <summary>Payload to update an existing task. All fields are optional.</summary>
public class UpdateTaskDto
{
    /// <summary>New title (1–200 characters).</summary>
    [MinLength(1)]
    [MaxLength(200)]
    public string? Title { get; set; }

    /// <summary>New description (up to 2 000 characters). Send an empty string to clear it.</summary>
    [MaxLength(2000)]
    public string? Description { get; set; }

    /// <summary>New status. One of: <c>Pending</c>, <c>InProgress</c>, <c>Completed</c>.</summary>
    public TaskItemStatus? Status { get; set; }

    /// <summary>New priority. One of: <c>Low</c>, <c>Medium</c>, <c>High</c>.</summary>
    public TaskPriority? Priority { get; set; }

    /// <summary>New due date. Send <c>null</c> to clear an existing due date.</summary>
    public DateTime? DueDate { get; set; }
}
