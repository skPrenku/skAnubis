namespace skAnubis.Controller.Models;

public class ProcessDto
{
    public string ServerId { get; set; } = "";
    public long Id { get; set; }

    public long MetricId { get; set; }

    public string Name { get; set; } = "";

    public int Pid { get; set; }

    public double Cpu { get; set; }

    public long MemoryMb { get; set; }

    public string Status { get; set; } = "";
}