using System.Diagnostics;
using System.Runtime.Versioning;
using skAnubis.Shared.Models;
using System.Management;


namespace skAnubis.Agent.Services;

[SupportedOSPlatform("windows")]
public class MetricCollector
{
    private readonly PerformanceCounter _cpuCounter;
    private readonly PerformanceCounter _ramCounter;

    private readonly Dictionary<int, TimeSpan> _lastCpuTimes = new();
    private readonly Dictionary<int, DateTime> _lastCheckTimes = new();

    public MetricCollector()
    {
        _cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
        _ramCounter = new PerformanceCounter("Memory", "% Committed Bytes In Use");

        _cpuCounter.NextValue();
        _ramCounter.NextValue();
    }

    public double GetCpuUsage()
    {
        return Math.Round(_cpuCounter.NextValue(), 2);
    }

    public double GetMemoryUsage()
    {
        return Math.Round(_ramCounter.NextValue(), 2);
    }

    public List<ProcessInfo> GetTopProcesses(int count = 5)
    {
        var processes = Process.GetProcesses();

        var list = new List<ProcessInfo>();

        foreach (var process in processes)
        {
            try
            {
                var cpu = CalculateProcessCpu(process);

                var responding = true;

                try
                {
                    responding = process.Responding;
                }
                catch
                {
                }

                var status = "Healthy";

                if (!responding)
                    status = "Hung";

                if (cpu > 80)
                    status = "HighCPU";

                list.Add(new ProcessInfo
                {
                    Name = process.ProcessName,
                    Pid = process.Id,
                    Cpu = cpu,
                    MemoryMb = process.WorkingSet64 / (1024 * 1024),
                    Responding = responding,
                    Status = status
                });
            }
            catch
            {
            }
        }

        return list
            .OrderByDescending(p => p.Cpu)
            .Take(count)
            .ToList();
    }

    public double GetTotalMemoryGb()
    {
        using var searcher =
            new ManagementObjectSearcher(
                "SELECT TotalVisibleMemorySize FROM Win32_OperatingSystem"
            );

        foreach (var obj in searcher.Get())
        {
            var totalKb =
                Convert.ToDouble(obj["TotalVisibleMemorySize"]);

            return Math.Round(totalKb / 1024 / 1024, 2);
        }

        return 0;
    }

    public double GetAvailableMemoryGb()
    {
        using var searcher =
            new ManagementObjectSearcher(
                "SELECT FreePhysicalMemory FROM Win32_OperatingSystem"
            );

        foreach (var obj in searcher.Get())
        {
            var freeKb =
                Convert.ToDouble(obj["FreePhysicalMemory"]);

            return Math.Round(freeKb / 1024 / 1024, 2);
        }

        return 0;
    }

    public double GetUsedMemoryGb()
    {
        return Math.Round(
            GetTotalMemoryGb() - GetAvailableMemoryGb(),
            2
        );
    }

    private double CalculateProcessCpu(Process process)
    {
        var now = DateTime.UtcNow;

        if (!_lastCpuTimes.ContainsKey(process.Id))
        {
            _lastCpuTimes[process.Id] = process.TotalProcessorTime;
            _lastCheckTimes[process.Id] = now;

            return 0;
        }

        var prevCpu = _lastCpuTimes[process.Id];
        var prevTime = _lastCheckTimes[process.Id];

        var cpuUsedMs = (process.TotalProcessorTime - prevCpu).TotalMilliseconds;
        var totalMsPassed = (now - prevTime).TotalMilliseconds;

        _lastCpuTimes[process.Id] = process.TotalProcessorTime;
        _lastCheckTimes[process.Id] = now;

        if (totalMsPassed <= 0)
            return 0;

        var cpu = cpuUsedMs / (Environment.ProcessorCount * totalMsPassed) * 100;

        return Math.Round(cpu, 2);
    }
}