using CommunityToolkit.Mvvm.ComponentModel;
using skAnubis.Controller.Models;
using skAnubis.Controller.Services;
using System.Collections.ObjectModel;

namespace skAnubis.Controller.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly ApiService _api = new();

    public ObservableCollection<AgentOverviewDto> Servers { get; } = new();

    public ObservableCollection<ProcessDto> Processes { get; } = new();

    public ObservableCollection<IncidentDto> Incidents { get; } = new();

    public ObservableCollection<DependencyDto> Dependencies { get; } = new();

    [ObservableProperty]
    private bool isLoading;

    public MainViewModel()
    {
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

        Dependencies.Clear();

        foreach (var d in dependencies.Take(100))
        {
            Dependencies.Add(d);
        }

        App.Current.Dispatcher.Invoke(() =>
        {
            Servers.Clear();

            foreach (var metric in metrics)
            {
                var serverProcesses =
                    processes
                        .Where(x => x.ServerId == metric.ServerId)
                        .Take(5)
                        .ToList();

                var metricTime =
                     DateTime.SpecifyKind(
                         DateTime.Parse(metric.Timestamp),
                         DateTimeKind.Utc
                     );

                var lastSeen =
                    DateTime.UtcNow - metricTime;

                Servers.Add(new AgentOverviewDto
                {
                    ServerId = metric.ServerId,
                    Cpu = metric.Cpu,
                    Memory = metric.Memory,
                    Timestamp = metric.Timestamp,
                    IsOnline = lastSeen.TotalSeconds < 10,
                    Processes = serverProcesses,
                    UptimeText = $"{(int)lastSeen.TotalSeconds}s ago"

                });
            }

            Incidents.Clear();

            foreach (var i in incidents.Take(50))
            {
                Incidents.Add(i);
            }
        });
    }
}