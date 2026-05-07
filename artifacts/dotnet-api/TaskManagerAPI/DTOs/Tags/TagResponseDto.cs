namespace TaskManagerAPI.DTOs.Tags;

/// <summary>Represents a tag returned from the API.</summary>
public class TagResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Color { get; set; }
    public DateTime CreatedAt { get; set; }
    public int UserId { get; set; }

    public static TagResponseDto FromTag(Models.Tag tag) => new()
    {
        Id = tag.Id,
        Name = tag.Name,
        Color = tag.Color,
        CreatedAt = tag.CreatedAt,
        UserId = tag.UserId
    };
}
