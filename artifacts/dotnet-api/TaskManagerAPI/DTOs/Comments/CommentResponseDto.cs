namespace TaskManagerAPI.DTOs.Comments;

/// <summary>Represents a comment returned from the API.</summary>
public class CommentResponseDto
{
    public int Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int TaskId { get; set; }
    public int AuthorId { get; set; }
    public string AuthorUsername { get; set; } = string.Empty;

    public static CommentResponseDto FromComment(Models.TaskComment comment) => new()
    {
        Id = comment.Id,
        Content = comment.Content,
        CreatedAt = comment.CreatedAt,
        TaskId = comment.TaskId,
        AuthorId = comment.AuthorId,
        AuthorUsername = comment.Author?.Username ?? string.Empty
    };
}
