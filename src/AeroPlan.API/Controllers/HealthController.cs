
using Microsoft.AspNetCore.Mvc;

namespace AeroPlan.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            Application = "AeroPlan",
            Status = "Healthy",
            Timestamp = DateTime.UtcNow
        });
    }
}
