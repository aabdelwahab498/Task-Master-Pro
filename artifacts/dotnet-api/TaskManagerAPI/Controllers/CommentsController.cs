using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagerAPI.DTOs.Comments;
using TaskManagerAPI.Services;

namespace TaskManagerAPI.Controllers;

/// <summary>
/// Manage comments on tasks.
/// Comments use soft-delete — a deleted comment is hidden but never physically removed.
/// </summary>
[ApiController]
[Route("api/tasks/{taskId:int}/comments")]
[Authorize]
[Produces("application/json")]
public class CommentsController : ControllerBase
{
    private readonly ICommentService _commentService;

    public CommentsController(ICommentService commentService) => _commentService = commentService;

    private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    /// <summary>List all (non-deleted) comments on a task, ordered by creation time ascending.</summary>
    /// <param name="taskId">Task ID.</param>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<CommentResponseDto>), 200)]
    [ProducesResponseType(typeof(object), 404)]
    public async Task<IActionResult> GetComments(int taskId)
    {
        var comments = await _commentService.GetCommentsAsync(taskId, GetUserId());
        return Ok(comments);
    }

    /// <summary>Add a new comment to a task.</summary>
    /// <param name="taskId">Task ID.</param>
    /// <param name="dto">Comment payload containing the body text.</param>
    [HttpPost]
    [ProducesResponseType(typeof(CommentResponseDto), 201)]
    [ProducesResponseType(typeof(object), 400)]
    [ProducesResponseType(typeof(object), 404)]
    public async Task<IActionResult> CreateComment(int taskId, [FromBody] CreateCommentDto dto)
    {
        var comment = await _commentService.CreateCommentAsync(taskId, GetUserId(), dto);
        return CreatedAtAction(nameof(GetComments), new { taskId }, comment);
    }

    /// <summary>
    /// Soft-delete a comment. Only the comment's author may delete it.
    /// The comment is flagged as deleted and excluded from future list responses.
    /// </summary>
    /// <param name="taskId">Task ID (used for routing; comment ownership is verified separately).</param>
    /// <param name="commentId">Comment ID.</param>
    [HttpDelete("{commentId:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(typeof(object), 401)]
    [ProducesResponseType(typeof(object), 404)]
    public async Task<IActionResult> DeleteComment(int taskId, int commentId)
    {
        await _commentService.DeleteCommentAsync(commentId, GetUserId());
        return NoContent();
    }
}
