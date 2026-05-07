using TaskManagerAPI.DTOs.Tasks;
using TaskManagerAPI.Models;

namespace TaskManagerAPI.Services;

public interface ITaskService
{
    Task<(IEnumerable<TaskResponseDto> tasks, int total)> GetTasksAsync(int userId, TaskItemStatus? status, TaskPriority? priority);
    Task<TaskResponseDto> GetTaskAsync(int id, int userId);
    Task<TaskResponseDto> CreateTaskAsync(int userId, CreateTaskDto dto);
    Task<TaskResponseDto> UpdateTaskAsync(int id, int userId, UpdateTaskDto dto);
    Task DeleteTaskAsync(int id, int userId);
    Task<TaskResponseDto> CompleteTaskAsync(int id, int userId);
    Task<TaskStatsDto> GetStatsAsync(int userId);
}
