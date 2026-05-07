using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagerAPI.DTOs.Users;
using TaskManagerAPI.Repositories;

namespace TaskManagerAPI.Controllers;

/// <summary>User profile management for the currently authenticated user.</summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class UsersController : ControllerBase
{
    private readonly IUserRepository _userRepo;
    private readonly ITaskRepository _taskRepo;

    public UsersController(IUserRepository userRepo, ITaskRepository taskRepo)
    {
        _userRepo = userRepo;
        _taskRepo = taskRepo;
    }

    private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    /// <summary>Get the authenticated user's profile including their total task count.</summary>
    [HttpGet("me")]
    [ProducesResponseType(typeof(UserProfileDto), 200)]
    [ProducesResponseType(401)]
    public async Task<IActionResult> GetProfile()
    {
        var user = await _userRepo.GetByIdAsync(GetUserId())
            ?? throw new KeyNotFoundException("User not found.");
        var (total, _, _, _, _) = await _taskRepo.GetStatsAsync(GetUserId());
        return Ok(UserProfileDto.FromUser(user, total));
    }

    /// <summary>Update the authenticated user's display name.</summary>
    /// <remarks>Only the <c>username</c> field is writable. Email changes are not supported.</remarks>
    [HttpPut("me")]
    [ProducesResponseType(typeof(UserProfileDto), 200)]
    [ProducesResponseType(typeof(object), 400)]
    [ProducesResponseType(401)]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto dto)
    {
        var user = await _userRepo.GetByIdAsync(GetUserId())
            ?? throw new KeyNotFoundException("User not found.");

        if (dto.Username is not null)
            user.Username = dto.Username;

        await _userRepo.UpdateAsync(user);
        return Ok(UserProfileDto.FromUser(user));
    }
}
