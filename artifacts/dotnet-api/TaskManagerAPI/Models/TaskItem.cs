namespace TaskManagerAPI.Models;

public enum TaskItemStatus
{
    Pending,
    InProgress,
    Completed
}

public enum TaskPriority
{
    Low,
    Medium,
    High
}

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TaskItemStatus Status { get; set; } = TaskItemStatus.Pending;
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public DateTime? DueDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // ── Owning user ──────────────────────────────────────────────────────────
    public int UserId { get; set; }
    public AppUser User { get; set; } = null!;

    // ── Self-referential: subtask hierarchy ──────────────────────────────────
    /// <summary>
    /// Nullable FK to a parent task. When null this task is a top-level task.
    /// Subtasks cascade-delete when their parent is deleted.
    /// </summary>
    public int? ParentTaskId { get; set; }
    public TaskItem? ParentTask { get; set; }
    public ICollection<TaskItem> SubTasks { get; set; } = new List<TaskItem>();

    // ── Many-to-many: tags (via explicit join entity) ─────────────────────────
    public ICollection<TaskTag> TaskTags { get; set; } = new List<TaskTag>();

    // ── One-to-many: comments ────────────────────────────────────────────────
    public ICollection<TaskComment> Comments { get; set; } = new List<TaskComment>();
}
