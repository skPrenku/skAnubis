namespace skAnubis.Collector.Config;

public class CollectorConfig
{
    public RetentionConfig Retention { get; set; } = new();
}

public class RetentionConfig
{
    public int MetricsDays { get; set; } = 14;

    public int ProcessDays { get; set; } = 14;

    public int DependencyDays { get; set; } = 14;

    public int IncidentDays { get; set; } = 90;
}