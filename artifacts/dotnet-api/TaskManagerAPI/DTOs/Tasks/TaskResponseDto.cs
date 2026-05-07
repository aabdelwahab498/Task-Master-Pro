using TaskManagerAPI.Models;

namespace TaskManagerAPI.DTOs.Tasks;

public class TaskResponseDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public DateTime? DueDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int UserId { get; set; }

    public static TaskResponseDto FromTask(TaskItem task) => new()
    {
        Id = task.Id,
        Title = task.Title,
        Description = task.Description,
        Status = task.Status switch
        {
            Models.TaskStatus.Pending => "pending",
            Models.TaskStatus.InProgress => "in_progress",
            Models.TaskStatus.Completed => "completed",
            _ => "pending"
        },
        Priority = task.Priority switch
        {
            TaskPriority.Low => "low",
            TaskPriority.Medium => "medium",
            TaskPriority.High => "high",
            _ => "medium"
        },
        DueDate = task.DueDate,
        CreatedAt = task.CreatedAt,
        UpdatedAt = task.UpdatedAt,
        UserId = task.UserId
    };
}
