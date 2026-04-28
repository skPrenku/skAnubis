using Microsoft.Data.Sqlite;

namespace skAnubis.Core.Analysis;

public class CorrelationEngine
{
    private readonly string _connectionString;

    public CorrelationEngine(string connectionString)
    {
        _connectionString = connectionString;
    }

    public List<string> AnalyzeRecentCorrelations(int windowSeconds = 30)
    {
        var results = new List<string>();

        using var conn = new SqliteConnection(_connectionString);

        conn.Open();

        var incidents = LoadRecentIncidents(conn, windowSeconds);

        var relations = LoadRelations(conn);

        foreach (var incident in incidents)
        {
            foreach (var relation in relations)
            {
                // Example:
                // Process on ServerA depends on ServerB

                if (
                    incident.ServerId == relation.TargetServer
                )
                {
                    var impacted = incidents
                        .Where(i =>
                            i.ServerId == relation.SourceServer &&
                            i.Timestamp > incident.Timestamp
                        )
                        .ToList();

                    foreach (var impactedIncident in impacted)
                    {
                        results.Add(
                            $"Possible RCA Chain: " +
                            $"{relation.TargetServer} -> " +
                            $"{relation.SourceServer} | " +
                            $"{incident.Type} may have impacted " +
                            $"{impactedIncident.Type}"
                        );
                    }
                }
            }
        }

        return results.Distinct().ToList();
    }

    private List<IncidentRecord> LoadRecentIncidents(
        SqliteConnection conn,
        int seconds
    )
    {
        var list = new List<IncidentRecord>();

        var cutoff = DateTime.UtcNow
            .AddSeconds(-seconds)
            .ToString("O");

        var cmd = conn.CreateCommand();

        cmd.CommandText =
        @"
SELECT ServerId, Timestamp, Type
FROM Incidents
WHERE Timestamp >= $cutoff
";

        cmd.Parameters.AddWithValue("$cutoff", cutoff);

        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            list.Add(new IncidentRecord
            {
                ServerId = reader.GetString(0),
                Timestamp = DateTime.Parse(reader.GetString(1)),
                Type = reader.GetString(2)
            });
        }

        return list;
    }

    private List<RelationRecord> LoadRelations(SqliteConnection conn)
    {
        var list = new List<RelationRecord>();

        var cmd = conn.CreateCommand();

        cmd.CommandText =
        @"
SELECT SourceServer, SourceProcess,
DependencyName, DependencyType, TargetServer
FROM Relations
";

        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            list.Add(new RelationRecord
            {
                SourceServer = reader.GetString(0),
                SourceProcess = reader.GetString(1),
                DependencyName = reader.GetString(2),
                DependencyType = reader.GetString(3),
                TargetServer = reader.GetString(4)
            });
        }

        return list;
    }

    private class IncidentRecord
    {
        public string ServerId { get; set; } = "";

        public DateTime Timestamp { get; set; }

        public string Type { get; set; } = "";
    }

    private class RelationRecord
    {
        public string SourceServer { get; set; } = "";

        public string SourceProcess { get; set; } = "";

        public string DependencyName { get; set; } = "";

        public string DependencyType { get; set; } = "";

        public string TargetServer { get; set; } = "";
    }
}