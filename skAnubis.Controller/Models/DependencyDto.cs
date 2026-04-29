namespace skAnubis.Controller.Models;

public class DependencyDto
{
    public string Name { get; set; } = "";

    public string Type { get; set; } = "";

    public double LatencyMs { get; set; }

    public bool Success { get; set; }

    public string ServerId { get; set; } = "";
}