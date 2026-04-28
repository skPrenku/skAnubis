using Microsoft.Data.Sqlite;
using skAnubis.Collector.Config;

namespace skAnubis.Collector.Storage;

public class RetentionService
{
    private readonly string _connectionString;

    private readonly CollectorConfig _config;

    public RetentionService(string connectionString, CollectorConfig config)
    {
        _connectionString = connectionString;
        _config = config;
    }

    public void Cleanup()
    {
        using var conn = new SqliteConnection(_connectionString);

        conn.Open();

        DeleteOldMetrics(conn);
        DeleteOldProcesses(conn);
        DeleteOldDependencies(conn);
        DeleteOldIncidents(conn);

        Console.WriteLine("Retention cleanup completed");
    }

    private void DeleteOldMetrics(SqliteConnection conn)
    {
        DeleteOlderThan(
            conn,
            "Metrics",
            _config.Retention.MetricsDays
        );
    }

    private void DeleteOldProcesses(SqliteConnection conn)
    {
        DeleteOlderThanMetricLinked(
            conn,
            "Processes",
            _config.Retention.ProcessDays
        );
    }

    private void DeleteOldDependencies(SqliteConnection conn)
    {
        DeleteOlderThanMetricLinked(
            conn,
            "Dependencies",
            _config.Retention.DependencyDays
        );
    }

    private void DeleteOldIncidents(SqliteConnection conn)
    {
        DeleteOlderThan(
            conn,
            "Incidents",
            _config.Retention.IncidentDays
        );
    }

    private void DeleteOlderThan(
        SqliteConnection conn,
        string table,
        int days
    )
    {
        var cutoff = DateTime.UtcNow.AddDays(-days).ToString("O");

        var cmd = conn.CreateCommand();

        cmd.CommandText =
        $@"
DELETE FROM {table}
WHERE Timestamp < $cutoff
";

        cmd.Parameters.AddWithValue("$cutoff", cutoff);

        cmd.ExecuteNonQuery();
    }

    private void DeleteOlderThanMetricLinked(
        SqliteConnection conn,
        string table,
        int days
    )
    {
        var cutoff = DateTime.UtcNow.AddDays(-days).ToString("O");

        var cmd = conn.CreateCommand();

        cmd.CommandText =
        $@"
DELETE FROM {table}
WHERE MetricId IN
(
    SELECT Id
    FROM Metrics
    WHERE Timestamp < $cutoff
)
";

        cmd.Parameters.AddWithValue("$cutoff", cutoff);

        cmd.ExecuteNonQuery();
    }
}