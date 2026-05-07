using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagerAPI.DTOs.Tags;
using TaskManagerAPI.Services;

namespace TaskManagerAPI.Controllers;

/// <summary>
/// Manage user-scoped task labels (tags).
/// Tags are private to the authenticated user and can be applied to any of their tasks.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class TagsController : ControllerBase
{
    private readonly ITagService _tagService;

    public TagsController(ITagService tagService) => _tagService = tagService;

    private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    /// <summary>Get all tags belonging to the authenticated user.</summary>
    /// <returns>Alphabetically sorted list of tags.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<TagResponseDto>), 200)]
    [ProducesResponseType(401)]
    public async Task<IActionResult> GetTags()
    {
        var tags = await _tagService.GetTagsAsync(GetUserId());
        return Ok(tags);
    }

    /// <summary>Create a new tag for the authenticated user.</summary>
    /// <remarks>Tag names must be unique per user. Color must be a 6-digit hex string (e.g. <c>#6366f1</c>).</remarks>
    [HttpPost]
    [ProducesResponseType(typeof(TagResponseDto), 201)]
    [ProducesResponseType(typeof(object), 400)]
    [ProducesResponseType(typeof(object), 409)]
    public async Task<IActionResult> CreateTag([FromBody] CreateTagDto dto)
    {
        var tag = await _tagService.CreateTagAsync(GetUserId(), dto);
        return CreatedAtAction(nameof(GetTags), new { id = tag.Id }, tag);
    }

    /// <summary>Update the name or color of an existing tag.</summary>
    /// <param name="id">Tag ID.</param>
    /// <param name="dto">Fields to update. All fields are optional.</param>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(TagResponseDto), 200)]
    [ProducesResponseType(typeof(object), 400)]
    [ProducesResponseType(typeof(object), 404)]
    [ProducesResponseType(typeof(object), 409)]
    public async Task<IActionResult> UpdateTag(int id, [FromBody] UpdateTagDto dto)
    {
        var tag = await _tagService.UpdateTagAsync(id, GetUserId(), dto);
        return Ok(tag);
    }

    /// <summary>
    /// Delete a tag. The tag is automatically removed from all tasks it was applied to.
    /// </summary>
    /// <param name="id">Tag ID.</param>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(typeof(object), 404)]
    public async Task<IActionResult> DeleteTag(int id)
    {
        await _tagService.DeleteTagAsync(id, GetUserId());
        return NoContent();
    }
}
