using DotnetMysqlApi.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DotnetMysqlApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<HealthController> _logger;

    public HealthController(ApplicationDbContext context, ILogger<HealthController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Checks API status and MySQL database connectivity.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> CheckHealth()
    {
        bool canConnect = false;
        string dbStatus = "Disconnected";

        try
        {
            canConnect = await _context.Database.CanConnectAsync();
            dbStatus = canConnect ? "Connected" : "Unable to connect";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to connect to MySQL database.");
            dbStatus = $"Error: {ex.Message}";
        }

        return Ok(new
        {
            status = "Healthy",
            timestamp = DateTime.UtcNow,
            database = new
            {
                provider = "MySQL",
                connected = canConnect,
                details = dbStatus
            }
        });
    }
}
