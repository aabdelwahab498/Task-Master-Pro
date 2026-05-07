using Microsoft.AspNetCore.Mvc;

namespace TaskManagerAPI.Controllers;

[ApiController]
[Route("api")]
public class HealthController : ControllerBase
{
    [HttpGet("healthz")]
    public IActionResult HealthCheck() => Ok(new { status = "healthy" });
}
