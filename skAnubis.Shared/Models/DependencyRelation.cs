namespace skAnubis.Shared.Models;

public class DependencyRelation
{
    public string SourceServer { get; set; } = "";

    public string SourceProcess { get; set; } = "";

    public string DependencyName { get; set; } = "";

    public string DependencyType { get; set; } = "";

    public string TargetServer { get; set; } = "";
}