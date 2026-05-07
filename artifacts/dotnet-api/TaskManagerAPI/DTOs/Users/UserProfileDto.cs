namespace TaskManagerAPI.DTOs.Users;

/// <summary>Public profile of an authenticated user.</summary>
public class UserProfileDto
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    /// <summary>Total number of tasks owned by this user.</summary>
    public int TaskCount { get; set; }

    public static UserProfileDto FromUser(Models.AppUser user, int taskCount = 0) => new()
    {
        Id = user.Id,
        Username = user.Username,
        Email = user.Email,
        CreatedAt = user.CreatedAt,
        TaskCount = taskCount
    };
}
