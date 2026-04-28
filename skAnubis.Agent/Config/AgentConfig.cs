namespace skAnubis.Agent.Config;

public class AgentConfig
{
    public CollectorConfig Collector { get; set; } = new();
    public AgentSettings Agent { get; set; } = new();
    public LoggingConfig Logging { get; set; } = new();

    public RelationConfig Relations { get; set; } = new();
    public DependencyConfig Dependencies { get; set; } = new();
}

public class CollectorConfig
{
    public string Url { get; set; } = "";
}

public class AgentSettings
{
    public int IntervalMs { get; set; } = 2000;
    public bool Verbose { get; set; } = false;
}

public class LoggingConfig
{
    public bool Enabled { get; set; } = true;
    public string Directory { get; set; } = "logs";
    public int MaxFileSizeMB { get; set; } = 5;
    public int RetentionDays { get; set; } = 3;
}

// ==========================
// NEW (Dependencies)
// ==========================

public class DependencyConfig
{
    public List<ApiDependency> Apis { get; set; } = new();
    public List<SqlDependencyConfig> Sql { get; set; } = new();
    public List<ProcessWatch> Processes { get; set; } = new();
}

public class ApiDependency
{
    public string Name { get; set; } = "";
    public string Url { get; set; } = "";
    public int TimeoutMs { get; set; } = 2000;
}

public class SqlDependencyConfig
{
    public string Name { get; set; } = "";
    public string ConnectionString { get; set; } = "";
    public string Query { get; set; } = "SELECT 1";
}

public class ProcessWatch
{
    public string Name { get; set; } = "";
}

// LOG DB Cleanup
public class RelationConfig
{
    public List<DependencyRelationConfig> Mappings { get; set; } = new();
}

public class DependencyRelationConfig
{
    public string Process { get; set; } = "";

    public string Dependency { get; set; } = "";

    public string DependencyType { get; set; } = "";

    public string TargetServer { get; set; } = "";
}