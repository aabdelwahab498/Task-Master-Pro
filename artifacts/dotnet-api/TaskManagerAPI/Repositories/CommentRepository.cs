using Microsoft.EntityFrameworkCore;
using TaskManagerAPI.Data;
using TaskManagerAPI.Models;

namespace TaskManagerAPI.Repositories;

public class CommentRepository : ICommentRepository
{
    private readonly AppDbContext _context;

    public CommentRepository(AppDbContext context) => _context = context;

    public async Task<IEnumerable<TaskComment>> GetByTaskIdAsync(int taskId)
        => await _context.TaskComments
            .Include(c => c.Author)
            .Where(c => c.TaskId == taskId)
            .OrderBy(c => c.CreatedAt)
            .ToListAsync();

    public async Task<TaskComment?> GetByIdAsync(int id)
        => await _context.TaskComments
            .Include(c => c.Author)
            .FirstOrDefaultAsync(c => c.Id == id);

    public async Task<TaskComment> CreateAsync(TaskComment comment)
    {
        _context.TaskComments.Add(comment);
        await _context.SaveChangesAsync();
        await _context.Entry(comment).Reference(c => c.Author).LoadAsync();
        return comment;
    }

    public async Task<TaskComment> UpdateAsync(TaskComment comment)
    {
        _context.TaskComments.Update(comment);
        await _context.SaveChangesAsync();
        return comment;
    }
}
