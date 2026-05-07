using TaskManagerAPI.DTOs.Tags;

namespace TaskManagerAPI.DTOs.Tasks;

/// <summary>Full representation of a task returned from the API.</summary>
public class TaskResponseDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }

    /// <summary>One of: <c>pending</c>, <c>in_progress</c>, <c>completed</c>.</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>One of: <c>low</c>, <c>medium</c>, <c>high</c>.</summary>
    public string Priority { get; set; } = string.Empty;

    public DateTime? DueDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int UserId { get; set; }

    /// <summary>ID of the parent task. <c>null</c> means this is a top-level task.</summary>
    public int? ParentTaskId { get; set; }

    /// <summary>Number of direct subtasks attached to this task.</summary>
    public int SubTaskCount { get; set; }

    /// <summary>Tags currently applied to this task.</summary>
    public List<TagResponseDto> Tags { get; set; } = new();

    public static TaskResponseDto FromTask(Models.TaskItem task) => new()
    {
        Id = task.Id,
        Title = task.Title,
        Description = task.Description,
        Status = task.Status switch
        {
            Models.TaskItemStatus.Pending => "pending",
            Models.TaskItemStatus.InProgress => "in_progress",
            Models.TaskItemStatus.Completed => "completed",
            _ => "pending"
        },
        Priority = task.Priority switch
        {
            Models.TaskPriority.Low => "low",
            Models.TaskPriority.Medium => "medium",
            Models.TaskPriority.High => "high",
            _ => "medium"
        },
        DueDate = task.DueDate,
        CreatedAt = task.CreatedAt,
        UpdatedAt = task.UpdatedAt,
        UserId = task.UserId,
        ParentTaskId = task.ParentTaskId,
        SubTaskCount = task.SubTasks?.Count ?? 0,
        Tags = task.TaskTags?
            .Where(tt => tt.Tag != null)
            .Select(tt => TagResponseDto.FromTag(tt.Tag))
            .ToList() ?? new()
    };
}
