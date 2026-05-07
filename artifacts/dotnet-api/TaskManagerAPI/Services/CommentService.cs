using TaskManagerAPI.DTOs.Comments;
using TaskManagerAPI.Models;
using TaskManagerAPI.Repositories;

namespace TaskManagerAPI.Services;

public class CommentService : ICommentService
{
    private readonly ICommentRepository _commentRepo;
    private readonly ITaskRepository _taskRepo;

    public CommentService(ICommentRepository commentRepo, ITaskRepository taskRepo)
    {
        _commentRepo = commentRepo;
        _taskRepo = taskRepo;
    }

    public async Task<IEnumerable<CommentResponseDto>> GetCommentsAsync(int taskId, int userId)
    {
        _ = await _taskRepo.GetByIdAndUserAsync(taskId, userId)
            ?? throw new KeyNotFoundException("Task not found.");
        return (await _commentRepo.GetByTaskIdAsync(taskId)).Select(CommentResponseDto.FromComment);
    }

    public async Task<CommentResponseDto> CreateCommentAsync(int taskId, int authorId, CreateCommentDto dto)
    {
        _ = await _taskRepo.GetByIdAndUserAsync(taskId, authorId)
            ?? throw new KeyNotFoundException("Task not found.");

        var comment = new TaskComment
        {
            Content = dto.Content,
            TaskId = taskId,
            AuthorId = authorId
        };

        return CommentResponseDto.FromComment(await _commentRepo.CreateAsync(comment));
    }

    public async Task DeleteCommentAsync(int commentId, int userId)
    {
        var comment = await _commentRepo.GetByIdAsync(commentId)
            ?? throw new KeyNotFoundException("Comment not found.");

        if (comment.AuthorId != userId)
            throw new UnauthorizedAccessException("You can only delete your own comments.");

        comment.IsDeleted = true;
        await _commentRepo.UpdateAsync(comment);
    }
}
