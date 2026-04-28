namespace skAnubis.Shared.Models;

public class DependencyMetric
{
    public string Name { get; set; } = "";
    public string Type { get; set; } = ""; // API, SQL, PROCESS

    public double LatencyMs { get; set; }
    public bool Success { get; set; }
    public string Error { get; set; } = "";
}