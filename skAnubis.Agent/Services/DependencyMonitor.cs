using System.Diagnostics;
using System.Net.Http;
using skAnubis.Agent.Config;
using skAnubis.Shared.Models;
using Microsoft.Data.SqlClient;

namespace skAnubis.Agent.Services;

public class DependencyMonitor
{
    private readonly HttpClient _http = new();

    public async Task<List<DependencyMetric>> CheckAll(DependencyConfig config)
    {
        var results = new List<DependencyMetric>();

        results.AddRange(await CheckApis(config.Apis));
        results.AddRange(await CheckSql(config.Sql));
        results.AddRange(CheckProcesses(config.Processes));

        return results;
    }

    private async Task<List<DependencyMetric>> CheckApis(List<ApiDependency> apis)
    {
        var list = new List<DependencyMetric>();

        foreach (var api in apis)
        {
            var sw = Stopwatch.StartNew();

            try
            {
                var cts = new CancellationTokenSource(api.TimeoutMs);

                var response = await _http.GetAsync(api.Url, cts.Token);

                sw.Stop();

                list.Add(new DependencyMetric
                {
                    Name = api.Name,
                    Type = "API",
                    LatencyMs = sw.ElapsedMilliseconds,
                    Success = response.IsSuccessStatusCode
                });
            }
            catch (Exception ex)
            {
                sw.Stop();

                list.Add(new DependencyMetric
                {
                    Name = api.Name,
                    Type = "API",
                    LatencyMs = sw.ElapsedMilliseconds,
                    Success = false,
                    Error = ex.Message
                });
            }
        }

        return list;
    }

    private async Task<List<DependencyMetric>> CheckSql(List<SqlDependencyConfig> sqls)
    {
        var list = new List<DependencyMetric>();

        foreach (var sql in sqls)
        {
            var sw = Stopwatch.StartNew();

            try
            {
                using var conn = new SqlConnection(sql.ConnectionString);
                await conn.OpenAsync();

                using var cmd = new SqlCommand(sql.Query, conn);
                await cmd.ExecuteScalarAsync();

                sw.Stop();

                list.Add(new DependencyMetric
                {
                    Name = sql.Name,
                    Type = "SQL",
                    LatencyMs = sw.ElapsedMilliseconds,
                    Success = true
                });
            }
            catch (Exception ex)
            {
                sw.Stop();

                list.Add(new DependencyMetric
                {
                    Name = sql.Name,
                    Type = "SQL",
                    LatencyMs = sw.ElapsedMilliseconds,
                    Success = false,
                    Error = ex.Message
                });
            }
        }

        return list;
    }

    private List<DependencyMetric> CheckProcesses(List<ProcessWatch> processes)
    {
        var list = new List<DependencyMetric>();

        foreach (var p in processes)
        {
            try
            {
                var running = Process.GetProcessesByName(p.Name);

                list.Add(new DependencyMetric
                {
                    Name = p.Name,
                    Type = "PROCESS",
                    Success = running.Length > 0,
                    LatencyMs = 0
                });
            }
            catch (Exception ex)
            {
                list.Add(new DependencyMetric
                {
                    Name = p.Name,
                    Type = "PROCESS",
                    Success = false,
                    Error = ex.Message
                });
            }
        }

        return list;
    }
}