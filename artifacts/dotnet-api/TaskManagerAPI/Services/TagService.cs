using TaskManagerAPI.DTOs.Tags;
using TaskManagerAPI.Models;
using TaskManagerAPI.Repositories;

namespace TaskManagerAPI.Services;

public class TagService : ITagService
{
    private readonly ITagRepository _tagRepo;

    public TagService(ITagRepository tagRepo) => _tagRepo = tagRepo;

    public async Task<IEnumerable<TagResponseDto>> GetTagsAsync(int userId)
        => (await _tagRepo.GetByUserIdAsync(userId)).Select(TagResponseDto.FromTag);

    public async Task<TagResponseDto> CreateTagAsync(int userId, CreateTagDto dto)
    {
        if (await _tagRepo.NameExistsAsync(userId, dto.Name))
            throw new InvalidOperationException($"A tag named '{dto.Name}' already exists.");

        var tag = new Tag { Name = dto.Name, Color = dto.Color, UserId = userId };
        return TagResponseDto.FromTag(await _tagRepo.CreateAsync(tag));
    }

    public async Task<TagResponseDto> UpdateTagAsync(int id, int userId, UpdateTagDto dto)
    {
        var tag = await _tagRepo.GetByIdAndUserAsync(id, userId)
            ?? throw new KeyNotFoundException("Tag not found.");

        if (dto.Name is not null)
        {
            if (await _tagRepo.NameExistsAsync(userId, dto.Name, excludeId: id))
                throw new InvalidOperationException($"A tag named '{dto.Name}' already exists.");
            tag.Name = dto.Name;
        }

        // Allow explicit empty string to clear the color field
        if (dto.Color is not null)
            tag.Color = dto.Color == string.Empty ? null : dto.Color;

        return TagResponseDto.FromTag(await _tagRepo.UpdateAsync(tag));
    }

    public async Task DeleteTagAsync(int id, int userId)
    {
        var tag = await _tagRepo.GetByIdAndUserAsync(id, userId)
            ?? throw new KeyNotFoundException("Tag not found.");
        await _tagRepo.DeleteAsync(tag);
    }
}
