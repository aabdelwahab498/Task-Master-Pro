namespace TaskManagerAPI.Models;

public class Tag
{
    public int Id { get; set; }

    /// <summary>Display name of the tag, unique per user.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Optional hex color string, e.g. "#6366f1".</summary>
    public string? Color { get; set; }

    public DateTime CreatedAt { get; set; }

    // Owning user — tags are user-scoped
    public int UserId { get; set; }
    public AppUser User { get; set; } = null!;

    // Many-to-many navigation (via explicit join entity)
    public ICollection<TaskTag> TaskTags { get; set; } = new List<TaskTag>();
}
