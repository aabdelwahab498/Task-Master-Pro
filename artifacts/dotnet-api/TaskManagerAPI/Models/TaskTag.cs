namespace TaskManagerAPI.Models;

/// <summary>
/// Explicit join entity for the many-to-many relationship between
/// <see cref="TaskItem"/> and <see cref="Tag"/>.
/// Using an explicit join entity (rather than EF's auto-generated one)
/// allows adding metadata to the join in the future (e.g. applied-at timestamp).
/// </summary>
public class TaskTag
{
    public int TaskId { get; set; }
    public TaskItem Task { get; set; } = null!;

    public int TagId { get; set; }
    public Tag Tag { get; set; } = null!;

    /// <summary>When the tag was applied to this task.</summary>
    public DateTime AppliedAt { get; set; }
}
