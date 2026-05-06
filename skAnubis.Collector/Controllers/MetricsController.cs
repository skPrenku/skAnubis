using Microsoft.AspNetCore.Mvc;
using skAnubis.Shared.Models;
using skAnubis.Collector.Pipeline;

namespace skAnubis.Collector.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MetricsController : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Receive(
        [FromBody] MetricSnapshot data
    )
    {
        await MetricQueue.Queue.Writer.WriteAsync(data);

        return Ok(new
        {

            queued = true,
            server = data.ServerId,
            timestamp = data.Timestamp


        });
    }
}