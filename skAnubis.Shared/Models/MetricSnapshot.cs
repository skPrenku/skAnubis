namespace skAnubis.Shared.Models;

public class MetricSnapshot
{
    public string ServerId { get; set; } = "";
    public DateTime Timestamp { get; set; }

    public double Cpu { get; set; }
    public double Memory { get; set; }

    public List<ProcessInfo> Processes { get; set; } = new();

    public List<DependencyMetric> Dependencies { get; set; } = new();

    public List<DependencyRelation> Relations { get; set; } = new();

    public double TotalMemoryGb { get; set; }

    public double UsedMemoryGb { get; set; }

    public double FreeMemoryGb { get; set; }
}

public class ProcessInfo
{
    public string Name { get; set; } = "";

    public int Pid { get; set; }

    public double Cpu { get; set; }

    public long MemoryMb { get; set; }

    public bool Responding { get; set; }

    public string Status { get; set; } = "";
}