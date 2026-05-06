using CommunityToolkit.Mvvm.ComponentModel;
using skAnubis.Controller.Models;
using skAnubis.Controller.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace skAnubis.Controller.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly ApiService _api = new();

    private readonly Dictionary<string, AgentOverviewDto>
        _agentCache = new();

    public ObservableCollection<AgentOverviewDto> Servers { get; } = new();

    public ObservableCollection<ProcessDto> Processes { get; } = new();

    public ObservableCollection<IncidentDto> Incidents { get; } = new();

    public ObservableCollection<DependencyDto> Dependencies { get; } = new();

    [ObservableProperty]
    private bool isLoading;

    public MainViewModel()
    {
        // Prevent API calls inside XAML Designer
        if (DesignerProperties.GetIsInDesignMode(
            new System.Windows.DependencyObject()))
        {
            return;
        }

        _ = StartLoop();
    }

    private async Task StartLoop()
    {
        while (true)
        {
            try
            {
                IsLoading = true;

                await Refresh();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                IsLoading = false;
            }

            await Task.Delay(2000);
        }
    }

    private async Task Refresh()
    {
        var metrics = await _api.GetMetrics();

        var processes = await _api.GetProcesses();

        var incidents = await _api.GetIncidents();

        var dependencies = await _api.GetDependencies();

        App.Current.Dispatcher.Invoke(() =>
        {
            // DEPENDENCIES

            Dependencies.Clear();

            foreach (var d in dependencies.Take(100))
            {
                Dependencies.Add(d);
            }

            // SERVERS

            foreach (var metric in metrics)
            {
                // PROPER UTC PARSING

                var metricTime =
                    DateTimeOffset
                        .Parse(metric.Timestamp)
                        .UtcDateTime;

                var serverProcesses =
                    processes
                        .Where(x => x.ServerId == metric.ServerId)
                        .Take(5)
                        .ToList();

                // CREATE NEW AGENT

                if (!_agentCache.TryGetValue(
                    metric.ServerId,
                    out var existing))
                {
                    existing = new AgentOverviewDto
                    {
                        ServerId = metric.ServerId,
                        FirstSeen = metricTime
                    };

                    _agentCache[metric.ServerId] = existing;

                    Servers.Add(existing);
                }

                // UPDATE METRICS

                existing.LastSeen = metricTime;

                existing.Cpu = metric.Cpu;

                existing.Memory = metric.Memory;

                existing.TotalMemoryGb =
                    metric.TotalMemoryGb;

                existing.UsedMemoryGb =
                    metric.UsedMemoryGb;

                existing.FreeMemoryGb =
                    metric.FreeMemoryGb;

                existing.Timestamp =
                    metric.Timestamp;

                // ONLINE STATUS

                var age =
                    (
                        DateTime.UtcNow -
                        DateTime.SpecifyKind(
                            existing.LastSeen,
                            DateTimeKind.Utc
                        )
                    ).TotalSeconds;

                existing.IsOnline = age < 30;

                existing.IsStale =
                        age >= 15 &&
                        age < 30;

                // STATUS TEXT

                if (!existing.IsOnline)
                {
                    existing.UptimeText =
                        $"OFFLINE • Last seen " +
                        $"{existing.LastSeen.ToLocalTime():HH:mm:ss}";
                }
                else
                {
                    var uptime =
                        DateTime.UtcNow - existing.FirstSeen;

                    existing.UptimeText =
                        $"Connected • " +
                        $"{uptime:dd\\.hh\\:mm\\:ss}";
                }

                // PROCESS LIST

                existing.Processes.Clear();

                foreach (var p in serverProcesses)
                {
                    existing.Processes.Add(p);
                }
            }

            // INCIDENTS

            Incidents.Clear();

            foreach (var i in incidents.Take(50))
            {
                Incidents.Add(i);
            }
        });
    }
}