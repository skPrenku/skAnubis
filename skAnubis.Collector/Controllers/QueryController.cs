using Microsoft.AspNetCore.Mvc;
using skAnubis.Collector.Storage;

namespace skAnubis.Collector.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QueryController : ControllerBase
{
    private static DatabaseService database = new();

    private static QueryService query =
        new(database.ConnectionString);

    [HttpGet("metrics")]
    public IActionResult Metrics(int limit = 100)
    {
        return Ok(query.GetMetrics(limit));
    }

    [HttpGet("incidents")]
    public IActionResult Incidents(int limit = 100)
    {
        return Ok(query.GetIncidents(limit));
    }

    [HttpGet("processes")]
    public IActionResult Processes(int limit = 100)
    {
        return Ok(query.GetProcesses(limit));
    }

    [HttpGet("dependencies")]
    public IActionResult Dependencies(int limit = 100)
    {
        return Ok(query.GetDependencies(limit));
    }

    [HttpGet("latest-metrics")]
    public IActionResult LatestMetrics()
    {
        return Ok(query.GetLatestMetrics());
    }

    [HttpGet("latest-processes")]
    public IActionResult LatestProcesses()
    {
        return Ok(query.GetLatestProcesses());
    }
}