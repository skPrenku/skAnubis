namespace skAnubis.Controller.Models;

public class MetricDto
{
    public long Id { get; set; }

    public string ServerId { get; set; } = "";

    public string Timestamp { get; set; } = "";

    public double Cpu { get; set; }

    public double Memory { get; set; }

    public double TotalMemoryGb { get; set; }

    public double UsedMemoryGb { get; set; }

    public double FreeMemoryGb { get; set; }
}