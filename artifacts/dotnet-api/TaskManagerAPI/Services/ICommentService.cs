using TaskManagerAPI.DTOs.Comments;

namespace TaskManagerAPI.Services;

public interface ICommentService
{
    Task<IEnumerable<CommentResponseDto>> GetCommentsAsync(int taskId, int userId);
    Task<CommentResponseDto> CreateCommentAsync(int taskId, int authorId, CreateCommentDto dto);
    Task DeleteCommentAsync(int commentId, int userId);
}
