using TaskManagerAPI.DTOs.Tasks;
using TaskManagerAPI.Models;

namespace TaskManagerAPI.Services;

public interface ITaskService
{
    Task<(IEnumerable<TaskResponseDto> tasks, int total)> GetTasksAsync(
        int userId,
        TaskItemStatus? status,
        TaskPriority? priority,
        int? parentTaskId,
        int page,
        int pageSize);

    Task<TaskResponseDto> GetTaskAsync(int id, int userId);
    Task<TaskResponseDto> CreateTaskAsync(int userId, CreateTaskDto dto);
    Task<TaskResponseDto> UpdateTaskAsync(int id, int userId, UpdateTaskDto dto);
    Task DeleteTaskAsync(int id, int userId);
    Task<TaskResponseDto> CompleteTaskAsync(int id, int userId);
    Task<TaskStatsDto> GetStatsAsync(int userId);

    Task<IEnumerable<TaskResponseDto>> GetSubTasksAsync(int parentTaskId, int userId);
    Task<TaskResponseDto> ApplyTagAsync(int taskId, int userId, int tagId);
    Task RemoveTagAsync(int taskId, int userId, int tagId);
}
