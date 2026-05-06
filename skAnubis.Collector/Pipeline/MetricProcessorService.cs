using Microsoft.Extensions.Configuration;
using skAnubis.Collector.Config;
using skAnubis.Collector.Storage;
using skAnubis.Core.Analysis;
using skAnubis.Shared.Models;

namespace skAnubis.Collector.Pipeline;

public class MetricProcessorService : BackgroundService
{
    private readonly DatabaseService _database;

    private readonly RootCauseAnalyzer _analyzer;

    private readonly CorrelationEngine _correlation;

    private readonly RetentionService _retention;

    public MetricProcessorService(
        DatabaseService database
    )
    {
        _database = database;

        _analyzer = new RootCauseAnalyzer();

        _correlation =
            new CorrelationEngine(database.ConnectionString);

        var config =
            new ConfigurationBuilder()
            .AddJsonFile("appsettings.json")
            .Build();

        var collectorConfig =
            config.Get<CollectorConfig>() ?? new();

        _retention =
            new RetentionService(
                database.ConnectionString,
                collectorConfig
            );
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken
    )
    {
        await foreach (
            var metric in MetricQueue.Queue.Reader.ReadAllAsync(stoppingToken)
        )
        {
            try
            {
                await ProcessMetric(metric);
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"PROCESSOR ERROR: {ex.Message}"
                );
            }
        }
    }

    private async Task ProcessMetric(
        MetricSnapshot data
    )
    {
        await Task.Run(() =>
        {
            Console.WriteLine(
                $"[{data.Timestamp}] " +
                $"{data.ServerId} CPU: {data.Cpu}% " +
                $"MEM: {data.UsedMemoryGb} / " +
                $"{data.TotalMemoryGb} GB " +
                $"({data.Memory}%)"
            );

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

            // DATABASE
            _database.SaveMetric(data);

            // INCIDENTS
            var incidents = _analyzer.Analyze(data);

            _database.SaveIncidents(incidents);

            foreach (var i in incidents)
            {
                Console.WriteLine(
                    $" INCIDENT: {i.Type} - {i.Message}"
                );

                Console.WriteLine(
                    $"   ROOT CAUSE: {i.RootCause}"
                );
            }

            // CORRELATION
            var correlations =
                _correlation.AnalyzeRecentCorrelations();

            foreach (var c in correlations)
            {
                Console.WriteLine(
                    $" CORRELATION: {c}"
                );
            }

            // RETENTION
            _retention.Cleanup();
        });
    }
}