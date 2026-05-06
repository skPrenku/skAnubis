using System.Text;
using System.Text.Json;
using skAnubis.Shared.Models;
using skAnubis.Agent.Services;
using skAnubis.Agent.Config;
using skAnubis.Agent.Logging;

var configLoader = new ConfigLoader();
var httpClient = new HttpClient();
var collector = new MetricCollector();
var dependencyMonitor = new DependencyMonitor(); // 👈 NEW

while (true)
{
    var cfg = configLoader.Current;
    var logger = new LoggerService(cfg);

    var metric = new MetricSnapshot
    {
        ServerId = Environment.MachineName,

        Timestamp = DateTime.UtcNow,

        Cpu = collector.GetCpuUsage(),

        Memory = collector.GetMemoryUsage(),

        TotalMemoryGb = collector.GetTotalMemoryGb(),

        UsedMemoryGb = collector.GetUsedMemoryGb(),

        FreeMemoryGb = collector.GetAvailableMemoryGb(),

        Processes = collector.GetTopProcesses(5)
    };

    //  NEW PART (dependencies)
    var deps = await dependencyMonitor.CheckAll(cfg.Dependencies);
    metric.Dependencies = deps;

    metric.Relations =
    cfg.Relations.Mappings.Select(r => new DependencyRelation
    {
        SourceServer = Environment.MachineName,
        SourceProcess = r.Process,
        DependencyName = r.Dependency,
        DependencyType = r.DependencyType,
        TargetServer = r.TargetServer
    }).ToList();

    var json = JsonSerializer.Serialize(metric);
    var content = new StringContent(json, Encoding.UTF8, "application/json");

    try
    {
        await httpClient.PostAsync(cfg.Collector.Url, content);

        if (cfg.Agent.Verbose)
        {
            Console.WriteLine(
    $"CPU: {metric.Cpu}% | " +
    $"MEM: {metric.UsedMemoryGb} / " +
    $"{metric.TotalMemoryGb} GB " +
    $"({metric.Memory}%)"
);

            // Processes
            foreach (var p in metric.Processes)
            {
                Console.WriteLine(
                    $"   {p.Name} PID={p.Pid} CPU={p.Cpu}% MEM={p.MemoryMb}MB STATUS={p.Status}"
                );
            }

            // Dependencies
            foreach (var d in metric.Dependencies)
            {
                Console.WriteLine(
                    $"   [{d.Type}] {d.Name} OK={d.Success} Latency={d.LatencyMs}ms"
                );
            }
        }

        logger.Log($"Sent metrics CPU={metric.Cpu} MEM={metric.Memory}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
        logger.Log($"ERROR: {ex.Message}");
    }

    await Task.Delay(cfg.Agent.IntervalMs);
}