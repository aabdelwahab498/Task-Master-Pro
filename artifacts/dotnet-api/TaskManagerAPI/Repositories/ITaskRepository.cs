using TaskManagerAPI.Models;

namespace TaskManagerAPI.Repositories;

public interface ITaskRepository
{
    Task<IEnumerable<TaskItem>> GetByUserIdAsync(int userId, TaskItemStatus? status = null, TaskPriority? priority = null);
    Task<TaskItem?> GetByIdAndUserAsync(int id, int userId);
    Task<TaskItem> CreateAsync(TaskItem task);
    Task<TaskItem> UpdateAsync(TaskItem task);
    Task DeleteAsync(TaskItem task);
    Task<(int total, int completed, int pending, int inProgress, int overdue)> GetStatsAsync(int userId);
}
