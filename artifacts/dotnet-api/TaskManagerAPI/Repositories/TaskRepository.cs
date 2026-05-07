using Microsoft.EntityFrameworkCore;
using TaskManagerAPI.Data;
using TaskManagerAPI.Models;

namespace TaskManagerAPI.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly AppDbContext _context;

    public TaskRepository(AppDbContext context) => _context = context;

    private IQueryable<TaskItem> BaseQuery()
        => _context.Tasks
            .Include(t => t.TaskTags).ThenInclude(tt => tt.Tag)
            .Include(t => t.SubTasks);

    public async Task<IEnumerable<TaskItem>> GetByUserIdAsync(
        int userId,
        TaskItemStatus? status = null,
        TaskPriority? priority = null,
        int? parentTaskId = null,
        int page = 1,
        int pageSize = 50)
    {
        var query = BaseQuery().Where(t => t.UserId == userId);
        if (status.HasValue) query = query.Where(t => t.Status == status.Value);
        if (priority.HasValue) query = query.Where(t => t.Priority == priority.Value);
        query = parentTaskId.HasValue
            ? query.Where(t => t.ParentTaskId == parentTaskId.Value)
            : query.Where(t => t.ParentTaskId == null);

        return await query
            .OrderByDescending(t => t.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<int> CountByUserIdAsync(
        int userId,
        TaskItemStatus? status = null,
        TaskPriority? priority = null,
        int? parentTaskId = null)
    {
        var query = _context.Tasks.Where(t => t.UserId == userId);
        if (status.HasValue) query = query.Where(t => t.Status == status.Value);
        if (priority.HasValue) query = query.Where(t => t.Priority == priority.Value);
        query = parentTaskId.HasValue
            ? query.Where(t => t.ParentTaskId == parentTaskId.Value)
            : query.Where(t => t.ParentTaskId == null);
        return await query.CountAsync();
    }

    public async Task<TaskItem?> GetByIdAndUserAsync(int id, int userId)
        => await BaseQuery().FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

    public async Task<TaskItem> CreateAsync(TaskItem task)
    {
        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();
        return (await GetByIdAndUserAsync(task.Id, task.UserId))!;
    }

    public async Task<TaskItem> UpdateAsync(TaskItem task)
    {
        task.UpdatedAt = DateTime.UtcNow;
        _context.Tasks.Update(task);
        await _context.SaveChangesAsync();
        return (await GetByIdAndUserAsync(task.Id, task.UserId))!;
    }

    public async Task DeleteAsync(TaskItem task)
    {
        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync();
    }

    public async Task<(int total, int completed, int pending, int inProgress, int overdue)> GetStatsAsync(int userId)
    {
        var tasks = await _context.Tasks.Where(t => t.UserId == userId).ToListAsync();
        var now = DateTime.UtcNow;
        return (
            tasks.Count,
            tasks.Count(t => t.Status == TaskItemStatus.Completed),
            tasks.Count(t => t.Status == TaskItemStatus.Pending),
            tasks.Count(t => t.Status == TaskItemStatus.InProgress),
            tasks.Count(t => t.Status != TaskItemStatus.Completed && t.DueDate.HasValue && t.DueDate.Value < now)
        );
    }

    public async Task<IEnumerable<TaskItem>> GetSubTasksAsync(int parentTaskId, int userId)
        => await BaseQuery()
            .Where(t => t.ParentTaskId == parentTaskId && t.UserId == userId)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();

    public async Task ApplyTagAsync(int taskId, int tagId)
    {
        if (!await _context.TaskTags.AnyAsync(tt => tt.TaskId == taskId && tt.TagId == tagId))
        {
            _context.TaskTags.Add(new TaskTag { TaskId = taskId, TagId = tagId });
            await _context.SaveChangesAsync();
        }
    }

    public async Task RemoveTagAsync(int taskId, int tagId)
    {
        var taskTag = await _context.TaskTags.FindAsync(taskId, tagId);
        if (taskTag is not null)
        {
            _context.TaskTags.Remove(taskTag);
            await _context.SaveChangesAsync();
        }
    }
}
