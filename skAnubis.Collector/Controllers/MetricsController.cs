using Microsoft.AspNetCore.Mvc;
using skAnubis.Shared.Models;
using skAnubis.Core.Analysis;
using skAnubis.Collector.Storage;
using Microsoft.Extensions.Configuration;
using skAnubis.Collector.Config;

namespace skAnubis.Collector.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MetricsController : ControllerBase
{
    private static RootCauseAnalyzer analyzer = new();

    private static DatabaseService database = new();

    private static CorrelationEngine correlation =
    new(database.ConnectionString);

    private static IConfiguration config =
    new ConfigurationBuilder()
    .AddJsonFile("appsettings.json")
    .Build();

    private static CollectorConfig collectorConfig =
        config.Get<CollectorConfig>() ?? new();

    private static RetentionService retention =
        new(database.ConnectionString, collectorConfig);


    [HttpPost]
    public IActionResult Receive([FromBody] MetricSnapshot data)
    {
        Console.WriteLine($"[{data.Timestamp}] {data.ServerId} CPU: {data.Cpu}% MEM: {data.Memory}%");

        foreach (var p in data.Processes)
        {
            Console.WriteLine(
                $"   {p.Name} PID={p.Pid} CPU={p.Cpu}% MEM={p.MemoryMb}MB STATUS={p.Status}"
            );
        }

        foreach (var d in data.Dependencies)
        {
            Console.WriteLine(
                $"   [{d.Type}] {d.Name} OK={d.Success} Latency={d.LatencyMs}ms"
            );
        }

        database.SaveMetric(data);

        var incidents = analyzer.Analyze(data);

        database.SaveIncidents(incidents);

        foreach (var i in incidents)
        {
            Console.WriteLine($" INCIDENT: {i.Type} - {i.Message}");
            Console.WriteLine($"   ROOT CAUSE: {i.RootCause}");
        }

        var correlations = correlation.AnalyzeRecentCorrelations();

        foreach (var c in correlations)
        {
            Console.WriteLine($" CORRELATION: {c}");
        }
        return Ok();
    }
}