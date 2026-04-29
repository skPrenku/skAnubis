namespace skAnubis.Controller.Models;

public class AgentOverviewDto
{
    public string ServerId { get; set; } = "";

    public double Cpu { get; set; }

    public double Memory { get; set; }

    public string Timestamp { get; set; } = "";

    public bool IsOnline { get; set; }

    public List<ProcessDto> Processes { get; set; } = new();

    public string UptimeText { get; set; } = "";
}