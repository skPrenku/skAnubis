using skAnubis.Shared.Models;

namespace skAnubis.Core.Analysis;

public class RootCauseAnalyzer
{
    public List<Incident> Analyze(MetricSnapshot snapshot)
    {
        var incidents = new List<Incident>();


        //  Rule 1: High CPU
        if (snapshot.Cpu > 80)
        {
            var cause = FindDependencyIssue(snapshot);

            incidents.Add(new Incident
            {
                ServerId = snapshot.ServerId,
                Timestamp = snapshot.Timestamp,
                Type = "CPU",
                Message = $"High CPU usage: {snapshot.Cpu}%",
                RootCause = cause
            });
        }

        //  Rule 2: High Memory
        if (snapshot.Memory > 85)
        {
            incidents.Add(new Incident
            {
                ServerId = snapshot.ServerId,
                Timestamp = snapshot.Timestamp,
                Type = "Memory",
                Message = $"High memory usage: {snapshot.Memory}%",
                RootCause = "Possible memory leak or heavy process"
            });
        }

        //  Rule 3: Dependency failures
        foreach (var dep in snapshot.Dependencies)
        {
            if (!dep.Success || dep.LatencyMs > 1000)
            {
                incidents.Add(new Incident
                {
                    ServerId = snapshot.ServerId,
                    Timestamp = snapshot.Timestamp,
                    Type = dep.Type,
                    Message = $"{dep.Name} issue (Latency={dep.LatencyMs}ms)",
                    RootCause = $"{dep.Type} dependency problem"
                });
            }
        }


        foreach (var p in snapshot.Processes)
        {
            if (p.Status == "Hung")
            {
                incidents.Add(new Incident
                {
                    ServerId = snapshot.ServerId,
                    Timestamp = snapshot.Timestamp,
                    Type = "PROCESS",
                    Message = $"{p.Name} is NOT RESPONDING",
                    RootCause = "Application freeze detected"
                });
            }

            if (p.Cpu > 80)
            {
                incidents.Add(new Incident
                {
                    ServerId = snapshot.ServerId,
                    Timestamp = snapshot.Timestamp,
                    Type = "PROCESS",
                    Message = $"{p.Name} high CPU ({p.Cpu}%)",
                    RootCause = "Process consuming excessive CPU"
                });
            }
        }

        incidents.Add(new Incident
        {
            ServerId = snapshot.ServerId,
            Timestamp = DateTime.UtcNow,
            Type = "TEST",
            Message = "Test incident",
            RootCause = "Testing"
        });

        return incidents;
    }

    private string FindDependencyIssue(MetricSnapshot snapshot)
    {
        var badDep = snapshot.Dependencies
            .FirstOrDefault(d => !d.Success || d.LatencyMs > 500);

        if (badDep != null)
        {
            return $"{badDep.Type} '{badDep.Name}' is slow ({badDep.LatencyMs}ms)";
        }

        return "Unknown (no obvious dependency issue)";
    }
}