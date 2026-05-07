using Microsoft.AspNetCore.Mvc;
using TaskManagerAPI.DTOs.Auth;
using TaskManagerAPI.Services;

namespace TaskManagerAPI.Controllers;

/// <summary>User authentication: register a new account or obtain a JWT token.</summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService) => _authService = authService;

    /// <summary>Register a new user account.</summary>
    /// <remarks>
    /// Passwords are hashed with BCrypt before storage. On success a signed JWT is returned
    /// immediately so the caller can start making authenticated requests without a separate login.
    /// </remarks>
    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthResponseDto), 201)]
    [ProducesResponseType(typeof(object), 400)]
    [ProducesResponseType(typeof(object), 409)]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        var result = await _authService.RegisterAsync(dto);
        return CreatedAtAction(nameof(Register), result);
    }

    /// <summary>Log in and receive a JWT bearer token.</summary>
    /// <remarks>
    /// The returned token is valid for 7 days. Include it in the <c>Authorization</c> header
    /// as <c>Bearer {token}</c> for all authenticated endpoints.
    /// </remarks>
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponseDto), 200)]
    [ProducesResponseType(typeof(object), 401)]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var result = await _authService.LoginAsync(dto);
        return Ok(result);
    }
}
