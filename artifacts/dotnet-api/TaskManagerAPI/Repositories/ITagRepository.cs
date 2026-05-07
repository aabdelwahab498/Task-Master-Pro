using TaskManagerAPI.Models;

namespace TaskManagerAPI.Repositories;

public interface ITagRepository
{
    Task<IEnumerable<Tag>> GetByUserIdAsync(int userId);
    Task<Tag?> GetByIdAndUserAsync(int id, int userId);
    Task<bool> NameExistsAsync(int userId, string name, int? excludeId = null);
    Task<Tag> CreateAsync(Tag tag);
    Task<Tag> UpdateAsync(Tag tag);
    Task DeleteAsync(Tag tag);
    Task<IEnumerable<Tag>> GetByIdsAndUserAsync(IEnumerable<int> ids, int userId);
}
