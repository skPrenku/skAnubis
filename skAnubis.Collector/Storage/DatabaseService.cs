using Microsoft.Data.Sqlite;
using skAnubis.Shared.Models;

namespace skAnubis.Collector.Storage;

public class DatabaseService
{
    private readonly string _connectionString = "Data Source=skAnubis.db";

    public string ConnectionString => _connectionString;

    public DatabaseService()
    {
        Initialize();
    }

    private void Initialize()
    {
        using var conn = new SqliteConnection(_connectionString);

        conn.Open();

        var cmd = conn.CreateCommand();

        cmd.CommandText =
        @"
CREATE TABLE IF NOT EXISTS Metrics (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    ServerId TEXT,
    Timestamp TEXT,
    Cpu REAL,
    Memory REAL,
    TotalMemoryGb REAL,
    UsedMemoryGb REAL,
    FreeMemoryGb REAL
);

CREATE TABLE IF NOT EXISTS Processes (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    MetricId INTEGER,
    Name TEXT,
    Pid INTEGER,
    Cpu REAL,
    MemoryMb INTEGER,
    Status TEXT
);

CREATE TABLE IF NOT EXISTS Dependencies (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    MetricId INTEGER,
    Name TEXT,
    Type TEXT,
    LatencyMs REAL,
    Success INTEGER,
    Error TEXT
);

CREATE TABLE IF NOT EXISTS Incidents (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    ServerId TEXT,
    Timestamp TEXT,
    Type TEXT,
    Message TEXT,
    RootCause TEXT
);

CREATE TABLE IF NOT EXISTS Relations (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    SourceServer TEXT,
    SourceProcess TEXT,
    DependencyName TEXT,
    DependencyType TEXT,
    TargetServer TEXT
);
";

        cmd.ExecuteNonQuery();
    }

    public long SaveMetric(MetricSnapshot metric)
    {
        using var conn = new SqliteConnection(_connectionString);

        conn.Open();

        var cmd = conn.CreateCommand();

        cmd.CommandText =
        @"
INSERT INTO Metrics
(
    ServerId,
    Timestamp,
    Cpu,
    Memory,
    TotalMemoryGb,
    UsedMemoryGb,
    FreeMemoryGb
)
VALUES
(
    $server,
    $timestamp,
    $cpu,
    $memory,
    $totalMemoryGb,
    $usedMemoryGb,
    $freeMemoryGb
);

SELECT last_insert_rowid();
";

        cmd.Parameters.AddWithValue("$server", metric.ServerId);

        cmd.Parameters.AddWithValue(
            "$timestamp",
            metric.Timestamp.ToString("O")
        );

        cmd.Parameters.AddWithValue("$cpu", metric.Cpu);

        cmd.Parameters.AddWithValue("$memory", metric.Memory);

        cmd.Parameters.AddWithValue(
            "$totalMemoryGb",
            metric.TotalMemoryGb
        );

        cmd.Parameters.AddWithValue(
            "$usedMemoryGb",
            metric.UsedMemoryGb
        );

        cmd.Parameters.AddWithValue(
            "$freeMemoryGb",
            metric.FreeMemoryGb
        );

        var metricId = (long)cmd.ExecuteScalar()!;

        SaveProcesses(metricId, metric.Processes);

        SaveDependencies(metricId, metric.Dependencies);

        SaveRelations(metric.Relations);

        return metricId;
    }

    private void SaveProcesses(
        long metricId,
        List<ProcessInfo> processes
    )
    {
        using var conn = new SqliteConnection(_connectionString);

        conn.Open();

        foreach (var p in processes)
        {
            var cmd = conn.CreateCommand();

            cmd.CommandText =
            @"
INSERT INTO Processes
(
    MetricId,
    Name,
    Pid,
    Cpu,
    MemoryMb,
    Status
)
VALUES
(
    $metricId,
    $name,
    $pid,
    $cpu,
    $memory,
    $status
)
";

            cmd.Parameters.AddWithValue("$metricId", metricId);

            cmd.Parameters.AddWithValue("$name", p.Name);

            cmd.Parameters.AddWithValue("$pid", p.Pid);

            cmd.Parameters.AddWithValue("$cpu", p.Cpu);

            cmd.Parameters.AddWithValue("$memory", p.MemoryMb);

            cmd.Parameters.AddWithValue("$status", p.Status);

            cmd.ExecuteNonQuery();
        }
    }

    private void SaveDependencies(
        long metricId,
        List<DependencyMetric> dependencies
    )
    {
        using var conn = new SqliteConnection(_connectionString);

        conn.Open();

        foreach (var d in dependencies)
        {
            var cmd = conn.CreateCommand();

            cmd.CommandText =
            @"
INSERT INTO Dependencies
(
    MetricId,
    Name,
    Type,
    LatencyMs,
    Success,
    Error
)
VALUES
(
    $metricId,
    $name,
    $type,
    $latency,
    $success,
    $error
)
";

            cmd.Parameters.AddWithValue("$metricId", metricId);

            cmd.Parameters.AddWithValue("$name", d.Name);

            cmd.Parameters.AddWithValue("$type", d.Type);

            cmd.Parameters.AddWithValue("$latency", d.LatencyMs);

            cmd.Parameters.AddWithValue(
                "$success",
                d.Success ? 1 : 0
            );

            cmd.Parameters.AddWithValue("$error", d.Error);

            cmd.ExecuteNonQuery();
        }
    }

    public void SaveIncidents(List<Incident> incidents)
    {
        using var conn = new SqliteConnection(_connectionString);

        conn.Open();

        foreach (var i in incidents)
        {
            var cmd = conn.CreateCommand();

            cmd.CommandText =
            @"
INSERT INTO Incidents
(
    ServerId,
    Timestamp,
    Type,
    Message,
    RootCause
)
VALUES
(
    $server,
    $timestamp,
    $type,
    $message,
    $rootCause
)
";

            cmd.Parameters.AddWithValue("$server", i.ServerId);

            cmd.Parameters.AddWithValue(
                "$timestamp",
                i.Timestamp.ToString("O")
            );

            cmd.Parameters.AddWithValue("$type", i.Type);

            cmd.Parameters.AddWithValue("$message", i.Message);

            cmd.Parameters.AddWithValue("$rootCause", i.RootCause);

            cmd.ExecuteNonQuery();
        }
    }

    private void SaveRelations(
        List<DependencyRelation> relations
    )
    {
        using var conn = new SqliteConnection(_connectionString);

        conn.Open();

        foreach (var r in relations)
        {
            var cmd = conn.CreateCommand();

            cmd.CommandText =
            @"
INSERT INTO Relations
(
    SourceServer,
    SourceProcess,
    DependencyName,
    DependencyType,
    TargetServer
)
VALUES
(
    $sourceServer,
    $sourceProcess,
    $dependencyName,
    $dependencyType,
    $targetServer
)
";

            cmd.Parameters.AddWithValue(
                "$sourceServer",
                r.SourceServer
            );

            cmd.Parameters.AddWithValue(
                "$sourceProcess",
                r.SourceProcess
            );

            cmd.Parameters.AddWithValue(
                "$dependencyName",
                r.DependencyName
            );

            cmd.Parameters.AddWithValue(
                "$dependencyType",
                r.DependencyType
            );

            cmd.Parameters.AddWithValue(
                "$targetServer",
                r.TargetServer
            );

            cmd.ExecuteNonQuery();
        }
    }
}