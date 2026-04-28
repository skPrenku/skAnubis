using Microsoft.Data.Sqlite;

namespace skAnubis.Collector.Storage;

public class QueryService
{
    private readonly string _connectionString;

    public QueryService(string connectionString)
    {
        _connectionString = connectionString;
    }

    public List<object> GetMetrics(int limit = 100)
    {
        var result = new List<object>();

        using var conn = new SqliteConnection(_connectionString);

        conn.Open();

        var cmd = conn.CreateCommand();

        cmd.CommandText =
        @"
SELECT Id, ServerId, Timestamp, Cpu, Memory
FROM Metrics
ORDER BY Id DESC
LIMIT $limit
";

        cmd.Parameters.AddWithValue("$limit", limit);

        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            result.Add(new
            {
                Id = reader.GetInt64(0),
                ServerId = reader.GetString(1),
                Timestamp = reader.GetString(2),
                Cpu = reader.GetDouble(3),
                Memory = reader.GetDouble(4)
            });
        }

        return result;
    }

    public List<object> GetIncidents(int limit = 100)
    {
        var result = new List<object>();

        using var conn = new SqliteConnection(_connectionString);

        conn.Open();

        var cmd = conn.CreateCommand();

        cmd.CommandText =
        @"
SELECT Id, ServerId, Timestamp, Type, Message, RootCause
FROM Incidents
ORDER BY Id DESC
LIMIT $limit
";

        cmd.Parameters.AddWithValue("$limit", limit);

        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            result.Add(new
            {
                Id = reader.GetInt64(0),
                ServerId = reader.GetString(1),
                Timestamp = reader.GetString(2),
                Type = reader.GetString(3),
                Message = reader.GetString(4),
                RootCause = reader.GetString(5)
            });
        }

        return result;
    }

    public List<object> GetProcesses(int limit = 100)
    {
        var result = new List<object>();

        using var conn = new SqliteConnection(_connectionString);

        conn.Open();

        var cmd = conn.CreateCommand();

        cmd.CommandText =
        @"
SELECT Id, MetricId, Name, Pid, Cpu, MemoryMb, Status
FROM Processes
ORDER BY Id DESC
LIMIT $limit
";

        cmd.Parameters.AddWithValue("$limit", limit);

        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            result.Add(new
            {
                Id = reader.GetInt64(0),
                MetricId = reader.GetInt64(1),
                Name = reader.GetString(2),
                Pid = reader.GetInt32(3),
                Cpu = reader.GetDouble(4),
                MemoryMb = reader.GetInt64(5),
                Status = reader.GetString(6)
            });
        }

        return result;
    }

    public List<object> GetDependencies(int limit = 100)
    {
        var result = new List<object>();

        using var conn = new SqliteConnection(_connectionString);

        conn.Open();

        var cmd = conn.CreateCommand();

        cmd.CommandText =
        @"
SELECT Id, MetricId, Name, Type, LatencyMs, Success, Error
FROM Dependencies
ORDER BY Id DESC
LIMIT $limit
";

        cmd.Parameters.AddWithValue("$limit", limit);

        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            result.Add(new
            {
                Id = reader.GetInt64(0),
                MetricId = reader.GetInt64(1),
                Name = reader.GetString(2),
                Type = reader.GetString(3),
                LatencyMs = reader.GetDouble(4),
                Success = reader.GetInt32(5) == 1,
                Error = reader.IsDBNull(6) ? "" : reader.GetString(6)
            });
        }

        return result;
    }
}