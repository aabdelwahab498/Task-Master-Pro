namespace TaskManagerAPI.Models;

/// <summary>
/// A comment left by a user on a specific task.
/// Demonstrates a one-to-many relationship from both <see cref="TaskItem"/>
/// and <see cref="AppUser"/> to <see cref="TaskComment"/>.
/// </summary>
public class TaskComment
{
    public int Id { get; set; }

    public string Content { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    /// <summary>Soft-delete flag — comments are never hard-deleted.</summary>
    public bool IsDeleted { get; set; }

    // FK → TaskItem
    public int TaskId { get; set; }
    public TaskItem Task { get; set; } = null!;

    // FK → AppUser (comment author)
    public int AuthorId { get; set; }
    public AppUser Author { get; set; } = null!;
}
