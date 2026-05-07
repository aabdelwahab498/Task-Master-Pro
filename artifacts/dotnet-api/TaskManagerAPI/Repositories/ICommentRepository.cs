using TaskManagerAPI.Models;

namespace TaskManagerAPI.Repositories;

public interface ICommentRepository
{
    Task<IEnumerable<TaskComment>> GetByTaskIdAsync(int taskId);
    Task<TaskComment?> GetByIdAsync(int id);
    Task<TaskComment> CreateAsync(TaskComment comment);
    Task<TaskComment> UpdateAsync(TaskComment comment);
}
