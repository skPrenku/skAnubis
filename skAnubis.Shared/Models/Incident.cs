namespace skAnubis.Shared.Models;

public class Incident
{
    public string ServerId { get; set; } = "";
    public DateTime Timestamp { get; set; }

    public string Type { get; set; } = "";
    public string Message { get; set; } = "";

    public string RootCause { get; set; } = "";
}