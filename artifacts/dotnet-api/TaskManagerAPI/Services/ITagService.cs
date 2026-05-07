using TaskManagerAPI.DTOs.Tags;

namespace TaskManagerAPI.Services;

public interface ITagService
{
    Task<IEnumerable<TagResponseDto>> GetTagsAsync(int userId);
    Task<TagResponseDto> CreateTagAsync(int userId, CreateTagDto dto);
    Task<TagResponseDto> UpdateTagAsync(int id, int userId, UpdateTagDto dto);
    Task DeleteTagAsync(int id, int userId);
}
