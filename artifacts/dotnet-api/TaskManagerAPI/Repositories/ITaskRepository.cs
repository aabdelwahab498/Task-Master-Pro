using TaskManagerAPI.Models;

namespace TaskManagerAPI.Repositories;

public interface ITaskRepository
{
    Task<IEnumerable<TaskItem>> GetByUserIdAsync(
        int userId,
        TaskItemStatus? status = null,
        TaskPriority? priority = null,
        int? parentTaskId = null,
        int page = 1,
        int pageSize = 50);

    Task<int> CountByUserIdAsync(
        int userId,
        TaskItemStatus? status = null,
        TaskPriority? priority = null,
        int? parentTaskId = null);

    Task<TaskItem?> GetByIdAndUserAsync(int id, int userId);
    Task<TaskItem> CreateAsync(TaskItem task);
    Task<TaskItem> UpdateAsync(TaskItem task);
    Task DeleteAsync(TaskItem task);

    Task<(int total, int completed, int pending, int inProgress, int overdue)> GetStatsAsync(int userId);

    Task<IEnumerable<TaskItem>> GetSubTasksAsync(int parentTaskId, int userId);

    Task ApplyTagAsync(int taskId, int tagId);
    Task RemoveTagAsync(int taskId, int tagId);
}
