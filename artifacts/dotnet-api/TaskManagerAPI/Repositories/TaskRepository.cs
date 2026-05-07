using Microsoft.EntityFrameworkCore;
using TaskManagerAPI.Data;
using TaskManagerAPI.Models;

namespace TaskManagerAPI.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly AppDbContext _context;

    public TaskRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<TaskItem>> GetByUserIdAsync(int userId, TaskItemStatus? status = null, TaskPriority? priority = null)
    {
        var query = _context.Tasks.Where(t => t.UserId == userId);
        if (status.HasValue) query = query.Where(t => t.Status == status.Value);
        if (priority.HasValue) query = query.Where(t => t.Priority == priority.Value);
        return await query.OrderByDescending(t => t.CreatedAt).ToListAsync();
    }

    public async Task<TaskItem?> GetByIdAndUserAsync(int id, int userId)
        => await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

    public async Task<TaskItem> CreateAsync(TaskItem task)
    {
        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();
        return task;
    }

    public async Task<TaskItem> UpdateAsync(TaskItem task)
    {
        task.UpdatedAt = DateTime.UtcNow;
        _context.Tasks.Update(task);
        await _context.SaveChangesAsync();
        return task;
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
        var total = tasks.Count;
        var completed = tasks.Count(t => t.Status == TaskItemStatus.Completed);
        var pending = tasks.Count(t => t.Status == TaskItemStatus.Pending);
        var inProgress = tasks.Count(t => t.Status == TaskItemStatus.InProgress);
        var overdue = tasks.Count(t => t.Status != TaskItemStatus.Completed && t.DueDate.HasValue && t.DueDate.Value < now);
        return (total, completed, pending, inProgress, overdue);
    }
}
