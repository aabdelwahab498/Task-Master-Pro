using TaskManagerAPI.DTOs.Tasks;
using TaskManagerAPI.Models;
using TaskManagerAPI.Repositories;

namespace TaskManagerAPI.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepo;
    private readonly ITagRepository _tagRepo;

    public TaskService(ITaskRepository taskRepo, ITagRepository tagRepo)
    {
        _taskRepo = taskRepo;
        _tagRepo = tagRepo;
    }

    public async Task<(IEnumerable<TaskResponseDto> tasks, int total)> GetTasksAsync(
        int userId,
        TaskItemStatus? status,
        TaskPriority? priority,
        int? parentTaskId,
        int page,
        int pageSize)
    {
        var tasks = await _taskRepo.GetByUserIdAsync(userId, status, priority, parentTaskId, page, pageSize);
        var total = await _taskRepo.CountByUserIdAsync(userId, status, priority, parentTaskId);
        return (tasks.Select(TaskResponseDto.FromTask), total);
    }

    public async Task<TaskResponseDto> GetTaskAsync(int id, int userId)
    {
        var task = await _taskRepo.GetByIdAndUserAsync(id, userId)
            ?? throw new KeyNotFoundException("Task not found.");
        return TaskResponseDto.FromTask(task);
    }

    public async Task<TaskResponseDto> CreateTaskAsync(int userId, CreateTaskDto dto)
    {
        if (dto.ParentTaskId.HasValue)
        {
            _ = await _taskRepo.GetByIdAndUserAsync(dto.ParentTaskId.Value, userId)
                ?? throw new KeyNotFoundException("Parent task not found.");
        }

        var task = new TaskItem
        {
            Title = dto.Title,
            Description = dto.Description,
            Priority = dto.Priority,
            DueDate = dto.DueDate,
            UserId = userId,
            ParentTaskId = dto.ParentTaskId
        };

        var created = await _taskRepo.CreateAsync(task);

        if (dto.TagIds.Count > 0)
        {
            var validTags = await _tagRepo.GetByIdsAndUserAsync(dto.TagIds, userId);
            foreach (var tag in validTags)
                await _taskRepo.ApplyTagAsync(created.Id, tag.Id);
            created = (await _taskRepo.GetByIdAndUserAsync(created.Id, userId))!;
        }

        return TaskResponseDto.FromTask(created);
    }

    public async Task<TaskResponseDto> UpdateTaskAsync(int id, int userId, UpdateTaskDto dto)
    {
        var task = await _taskRepo.GetByIdAndUserAsync(id, userId)
            ?? throw new KeyNotFoundException("Task not found.");

        if (dto.Title is not null) task.Title = dto.Title;
        if (dto.Description is not null) task.Description = dto.Description;
        if (dto.Status.HasValue) task.Status = dto.Status.Value;
        if (dto.Priority.HasValue) task.Priority = dto.Priority.Value;
        if (dto.DueDate.HasValue) task.DueDate = dto.DueDate.Value;

        return TaskResponseDto.FromTask(await _taskRepo.UpdateAsync(task));
    }

    public async Task DeleteTaskAsync(int id, int userId)
    {
        var task = await _taskRepo.GetByIdAndUserAsync(id, userId)
            ?? throw new KeyNotFoundException("Task not found.");
        await _taskRepo.DeleteAsync(task);
    }

    public async Task<TaskResponseDto> CompleteTaskAsync(int id, int userId)
    {
        var task = await _taskRepo.GetByIdAndUserAsync(id, userId)
            ?? throw new KeyNotFoundException("Task not found.");
        task.Status = TaskItemStatus.Completed;
        return TaskResponseDto.FromTask(await _taskRepo.UpdateAsync(task));
    }

    public async Task<TaskStatsDto> GetStatsAsync(int userId)
    {
        var (total, completed, pending, inProgress, overdue) = await _taskRepo.GetStatsAsync(userId);
        return new TaskStatsDto
        {
            Total = total,
            Completed = completed,
            Pending = pending,
            InProgress = inProgress,
            Overdue = overdue,
            CompletionRate = total == 0 ? 0 : (float)completed / total * 100
        };
    }

    public async Task<IEnumerable<TaskResponseDto>> GetSubTasksAsync(int parentTaskId, int userId)
    {
        _ = await _taskRepo.GetByIdAndUserAsync(parentTaskId, userId)
            ?? throw new KeyNotFoundException("Task not found.");
        var subtasks = await _taskRepo.GetSubTasksAsync(parentTaskId, userId);
        return subtasks.Select(TaskResponseDto.FromTask);
    }

    public async Task<TaskResponseDto> ApplyTagAsync(int taskId, int userId, int tagId)
    {
        _ = await _taskRepo.GetByIdAndUserAsync(taskId, userId)
            ?? throw new KeyNotFoundException("Task not found.");
        _ = await _tagRepo.GetByIdAndUserAsync(tagId, userId)
            ?? throw new KeyNotFoundException("Tag not found.");

        await _taskRepo.ApplyTagAsync(taskId, tagId);
        return TaskResponseDto.FromTask((await _taskRepo.GetByIdAndUserAsync(taskId, userId))!);
    }

    public async Task RemoveTagAsync(int taskId, int userId, int tagId)
    {
        _ = await _taskRepo.GetByIdAndUserAsync(taskId, userId)
            ?? throw new KeyNotFoundException("Task not found.");
        await _taskRepo.RemoveTagAsync(taskId, tagId);
    }
}
