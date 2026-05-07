using Microsoft.EntityFrameworkCore;
using TaskManagerAPI.Data;
using TaskManagerAPI.Models;

namespace TaskManagerAPI.Repositories;

public class TagRepository : ITagRepository
{
    private readonly AppDbContext _context;

    public TagRepository(AppDbContext context) => _context = context;

    public async Task<IEnumerable<Tag>> GetByUserIdAsync(int userId)
        => await _context.Tags
            .Where(t => t.UserId == userId)
            .OrderBy(t => t.Name)
            .ToListAsync();

    public async Task<Tag?> GetByIdAndUserAsync(int id, int userId)
        => await _context.Tags.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

    public async Task<bool> NameExistsAsync(int userId, string name, int? excludeId = null)
    {
        var query = _context.Tags.Where(t => t.UserId == userId && t.Name == name);
        if (excludeId.HasValue) query = query.Where(t => t.Id != excludeId.Value);
        return await query.AnyAsync();
    }

    public async Task<Tag> CreateAsync(Tag tag)
    {
        _context.Tags.Add(tag);
        await _context.SaveChangesAsync();
        return tag;
    }

    public async Task<Tag> UpdateAsync(Tag tag)
    {
        _context.Tags.Update(tag);
        await _context.SaveChangesAsync();
        return tag;
    }

    public async Task DeleteAsync(Tag tag)
    {
        _context.Tags.Remove(tag);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<Tag>> GetByIdsAndUserAsync(IEnumerable<int> ids, int userId)
        => await _context.Tags
            .Where(t => ids.Contains(t.Id) && t.UserId == userId)
            .ToListAsync();
}
