using TaskManagerAPI.DTOs.Tasks;
using TaskManagerAPI.Models;
using TaskManagerAPI.Repositories;

namespace TaskManagerAPI.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepo;

    public TaskService(ITaskRepository taskRepo)
    {
        _taskRepo = taskRepo;
    }

    public async Task<(IEnumerable<TaskResponseDto> tasks, int total)> GetTasksAsync(int userId, Models.TaskStatus? status, TaskPriority? priority)
    {
        var tasks = (await _taskRepo.GetByUserIdAsync(userId, status, priority)).ToList();
        return (tasks.Select(TaskResponseDto.FromTask), tasks.Count);
    }

    public async Task<TaskResponseDto> GetTaskAsync(int id, int userId)
    {
        var task = await _taskRepo.GetByIdAndUserAsync(id, userId)
            ?? throw new KeyNotFoundException("Task not found.");
        return TaskResponseDto.FromTask(task);
    }

    public async Task<TaskResponseDto> CreateTaskAsync(int userId, CreateTaskDto dto)
    {
        var task = new TaskItem
        {
            Title = dto.Title,
            Description = dto.Description,
            Priority = dto.Priority,
            DueDate = dto.DueDate,
            UserId = userId
        };
        var created = await _taskRepo.CreateAsync(task);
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

        var updated = await _taskRepo.UpdateAsync(task);
        return TaskResponseDto.FromTask(updated);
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
        task.Status = Models.TaskStatus.Completed;
        var updated = await _taskRepo.UpdateAsync(task);
        return TaskResponseDto.FromTask(updated);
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
}
