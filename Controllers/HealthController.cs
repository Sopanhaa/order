using Microsoft.AspNetCore.Mvc;

namespace order.service.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(new
    {
        Service = "order.service",
        Status = "Healthy",
        TimestampUtc = DateTime.UtcNow
    });
}
