using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagerAPI.DTOs.Tasks;
using TaskManagerAPI.Models;
using TaskManagerAPI.Services;

namespace TaskManagerAPI.Controllers;

/// <summary>
/// Core task management: create, read, update, delete, and filter tasks.
/// Also exposes sub-resources for subtasks and tag assignments.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService) => _taskService = taskService;

    private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // ── Task CRUD ─────────────────────────────────────────────────────────────

    /// <summary>Get aggregated statistics for the authenticated user's tasks.</summary>
    /// <returns>Counts broken down by status, plus overdue count and completion rate.</returns>
    [HttpGet("stats")]
    [ProducesResponseType(typeof(TaskStatsDto), 200)]
    [ProducesResponseType(401)]
    public async Task<IActionResult> GetStats()
    {
        var stats = await _taskService.GetStatsAsync(GetUserId());
        return Ok(stats);
    }

    /// <summary>
    /// List top-level tasks for the authenticated user with optional filtering and pagination.
    /// Only top-level tasks (those without a parent) are returned here; use
    /// <c>GET /api/tasks/{id}/subtasks</c> to retrieve subtasks.
    /// </summary>
    /// <param name="status">Filter by status: <c>pending</c>, <c>in_progress</c>, or <c>completed</c>.</param>
    /// <param name="priority">Filter by priority: <c>low</c>, <c>medium</c>, or <c>high</c>.</param>
    /// <param name="page">1-based page number (default: 1).</param>
    /// <param name="pageSize">Items per page, 1–100 (default: 50).</param>
    [HttpGet]
    [ProducesResponseType(typeof(object), 200)]
    [ProducesResponseType(401)]
    public async Task<IActionResult> GetTasks(
        [FromQuery] string? status,
        [FromQuery] string? priority,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
    {
        if (page < 1) page = 1;
        if (pageSize is < 1 or > 100) pageSize = 50;

        var taskStatus = status switch
        {
            "pending" => (TaskItemStatus?)TaskItemStatus.Pending,
            "in_progress" => TaskItemStatus.InProgress,
            "completed" => TaskItemStatus.Completed,
            _ => null
        };

        var taskPriority = priority switch
        {
            "low" => (TaskPriority?)TaskPriority.Low,
            "medium" => TaskPriority.Medium,
            "high" => TaskPriority.High,
            _ => null
        };

        var (tasks, total) = await _taskService.GetTasksAsync(
            GetUserId(), taskStatus, taskPriority, parentTaskId: null, page, pageSize);

        return Ok(new
        {
            tasks,
            total,
            page,
            pageSize,
            totalPages = (int)Math.Ceiling((double)total / pageSize)
        });
    }

    /// <summary>Get a single task by ID, including its tags and subtask count.</summary>
    /// <param name="id">Task ID.</param>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(TaskResponseDto), 200)]
    [ProducesResponseType(typeof(object), 404)]
    public async Task<IActionResult> GetTask(int id)
    {
        var task = await _taskService.GetTaskAsync(id, GetUserId());
        return Ok(task);
    }

    /// <summary>
    /// Create a new task. Optionally set it as a subtask via <c>parentTaskId</c>
    /// and pre-apply tags via <c>tagIds</c>.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(TaskResponseDto), 201)]
    [ProducesResponseType(typeof(object), 400)]
    [ProducesResponseType(typeof(object), 404)]
    public async Task<IActionResult> CreateTask([FromBody] CreateTaskDto dto)
    {
        var task = await _taskService.CreateTaskAsync(GetUserId(), dto);
        return CreatedAtAction(nameof(GetTask), new { id = task.Id }, task);
    }

    /// <summary>Update a task's title, description, status, priority, or due date.</summary>
    /// <param name="id">Task ID.</param>
    /// <param name="dto">Fields to update. All fields are optional.</param>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(TaskResponseDto), 200)]
    [ProducesResponseType(typeof(object), 400)]
    [ProducesResponseType(typeof(object), 404)]
    public async Task<IActionResult> UpdateTask(int id, [FromBody] UpdateTaskDto dto)
    {
        var task = await _taskService.UpdateTaskAsync(id, GetUserId(), dto);
        return Ok(task);
    }

    /// <summary>Delete a task and all its subtasks (cascade).</summary>
    /// <param name="id">Task ID.</param>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(typeof(object), 404)]
    public async Task<IActionResult> DeleteTask(int id)
    {
        await _taskService.DeleteTaskAsync(id, GetUserId());
        return NoContent();
    }

    /// <summary>Mark a task as completed. Shortcut for <c>PUT /api/tasks/{id}</c> with <c>status: "Completed"</c>.</summary>
    /// <param name="id">Task ID.</param>
    [HttpPatch("{id:int}/complete")]
    [ProducesResponseType(typeof(TaskResponseDto), 200)]
    [ProducesResponseType(typeof(object), 404)]
    public async Task<IActionResult> CompleteTask(int id)
    {
        var task = await _taskService.CompleteTaskAsync(id, GetUserId());
        return Ok(task);
    }

    // ── Subtasks ──────────────────────────────────────────────────────────────

    /// <summary>List all direct subtasks of a task.</summary>
    /// <param name="id">Parent task ID.</param>
    [HttpGet("{id:int}/subtasks")]
    [ProducesResponseType(typeof(IEnumerable<TaskResponseDto>), 200)]
    [ProducesResponseType(typeof(object), 404)]
    public async Task<IActionResult> GetSubTasks(int id)
    {
        var subtasks = await _taskService.GetSubTasksAsync(id, GetUserId());
        return Ok(subtasks);
    }

    /// <summary>
    /// Create a new subtask under the specified parent task.
    /// The subtask inherits the same owner as the parent.
    /// </summary>
    /// <param name="id">Parent task ID.</param>
    /// <param name="dto">Task creation payload. The <c>parentTaskId</c> field is overridden by the route.</param>
    [HttpPost("{id:int}/subtasks")]
    [ProducesResponseType(typeof(TaskResponseDto), 201)]
    [ProducesResponseType(typeof(object), 400)]
    [ProducesResponseType(typeof(object), 404)]
    public async Task<IActionResult> CreateSubTask(int id, [FromBody] CreateTaskDto dto)
    {
        dto.ParentTaskId = id;
        var task = await _taskService.CreateTaskAsync(GetUserId(), dto);
        return CreatedAtAction(nameof(GetTask), new { id = task.Id }, task);
    }

    // ── Tag assignment ────────────────────────────────────────────────────────

    /// <summary>Apply an existing tag to a task. Idempotent — safe to call if the tag is already applied.</summary>
    /// <param name="id">Task ID.</param>
    /// <param name="tagId">Tag ID.</param>
    [HttpPost("{id:int}/tags/{tagId:int}")]
    [ProducesResponseType(typeof(TaskResponseDto), 200)]
    [ProducesResponseType(typeof(object), 404)]
    public async Task<IActionResult> ApplyTag(int id, int tagId)
    {
        var task = await _taskService.ApplyTagAsync(id, GetUserId(), tagId);
        return Ok(task);
    }

    /// <summary>Remove a tag from a task. No-op if the tag is not currently applied.</summary>
    /// <param name="id">Task ID.</param>
    /// <param name="tagId">Tag ID.</param>
    [HttpDelete("{id:int}/tags/{tagId:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(typeof(object), 404)]
    public async Task<IActionResult> RemoveTag(int id, int tagId)
    {
        await _taskService.RemoveTagAsync(id, GetUserId(), tagId);
        return NoContent();
    }
}
