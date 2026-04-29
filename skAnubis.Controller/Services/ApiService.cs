using Newtonsoft.Json;
using skAnubis.Controller.Models;
using System.Net.Http;

namespace skAnubis.Controller.Services;

public class ApiService
{
    private readonly HttpClient _client = new();

    private readonly string _baseUrl =
        "http://localhost:5000/api/query";

    public async Task<List<MetricDto>> GetMetrics()
    {
        var json = await _client.GetStringAsync(
            $"{_baseUrl}/latest-metrics"
        );

        return JsonConvert.DeserializeObject<List<MetricDto>>(json)
            ?? new();
    }

    public async Task<List<ProcessDto>> GetProcesses()
    {
        var json = await _client.GetStringAsync(
            $"{_baseUrl}/latest-processes"
        );

        return JsonConvert.DeserializeObject<List<ProcessDto>>(json)
            ?? new();
    }

    public async Task<List<IncidentDto>> GetIncidents()
    {
        var json = await _client.GetStringAsync(
            $"{_baseUrl}/incidents"
        );

        return JsonConvert.DeserializeObject<List<IncidentDto>>(json)
            ?? new();
    }

    public async Task<List<DependencyDto>> GetDependencies()
    {
        var json = await _client.GetStringAsync(
            $"{_baseUrl}/dependencies"
        );

        return JsonConvert.DeserializeObject<List<DependencyDto>>(json)
            ?? new();
    }
}