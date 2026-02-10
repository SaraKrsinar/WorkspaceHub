using Microsoft.AspNetCore.Mvc;

namespace WorkspaceHub.Api.Controllers;

/// <summary>
/// Health check endpoint for Kubernetes liveness/readiness probes and load balancer health checks.
/// Does not require authentication.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult Get()
    {
        return Ok(new
        {
            Status = "Healthy",
            Timestamp = DateTime.UtcNow,
            Service = "WorkspaceHub.Api",
            Version = typeof(HealthController).Assembly.GetName().Version?.ToString() ?? "1.0.0"
        });
    }
}
