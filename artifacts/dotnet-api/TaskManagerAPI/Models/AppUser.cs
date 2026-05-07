namespace TaskManagerAPI.Models;

public class AppUser
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    // ── Navigation properties ─────────────────────────────────────────────────
    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();

    /// <summary>Tags created / owned by this user.</summary>
    public ICollection<Tag> Tags { get; set; } = new List<Tag>();

    /// <summary>All comments this user has authored.</summary>
    public ICollection<TaskComment> Comments { get; set; } = new List<TaskComment>();
}
