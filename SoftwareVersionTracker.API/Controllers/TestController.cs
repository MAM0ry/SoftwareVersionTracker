using Microsoft.AspNetCore.Mvc;
using SoftwareVersionTracker.Core.Interfaces;
using SoftwareVersionTracker.Core.Services;

namespace SoftwareVersionTracker.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestController : ControllerBase
{
    private readonly IServiceProvider _serviceProvider;

    public TestController(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    [HttpPost("collect-all")]
    public async Task<ActionResult> CollectAll()
    {
        using var scope = _serviceProvider.CreateScope();
        var collectors = scope.ServiceProvider.GetServices<IVersionCollector>();
        var dataService = scope.ServiceProvider.GetRequiredService<VersionDataService>();
        var results = new List<object>();

        foreach (var collector in collectors)
        {
            try
            {
                var versions = await collector.CollectAsync();
                await dataService.ProcessCollectedVersionsAsync(versions);
                results.Add(new
                {
                    Product = collector.ProductName,
                    Count = versions.Count,
                    Status = "Success"
                });
            }
            catch (Exception ex)
            {
                results.Add(new
                {
                    Product = collector.ProductName,
                    Count = 0,
                    Status = $"Error: {ex.Message}"
                });
            }
            await Task.Delay(500);
        }

        return Ok(new { Message = "Сбор завершён", Results = results });
    }
}
