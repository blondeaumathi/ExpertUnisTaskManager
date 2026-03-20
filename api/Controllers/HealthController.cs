using Microsoft.AspNetCore.Mvc;

namespace ExpertUnis.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet("ping")]
    public IActionResult Ping()
    {
        return Ok(new { message = "API is running", timestamp = DateTime.UtcNow });
    }
}
