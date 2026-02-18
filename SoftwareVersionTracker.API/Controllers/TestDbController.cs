using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SoftwareVersionTracker.Infrastructure;

namespace SoftwareVersionTracker.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestDbController : ControllerBase
{
    private readonly AppDbContext _context;

    public TestDbController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("check")]
    public async Task<ActionResult> CheckConnection()
    {
        try
        {
            var canConnect = await _context.Database.CanConnectAsync();
            return Ok(new
            {
                Success = canConnect,
                Message = canConnect ? "Подключение к PostgreSQL успешно" : "Не удалось подключиться",
                Database = _context.Database.GetDbConnection().Database,
                Server = _context.Database.GetDbConnection().DataSource
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { Success = false, Message = ex.Message });
        }
    }
}