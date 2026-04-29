namespace skAnubis.Controller.Models;

public class IncidentDto
{
    public long Id { get; set; }

    public string ServerId { get; set; } = "";

    public string Timestamp { get; set; } = "";

    public string Type { get; set; } = "";

    public string Message { get; set; } = "";

    public string RootCause { get; set; } = "";
}