using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace skAnubis.Controller.Models;

public class AgentOverviewDto : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler?
        PropertyChanged;

    private void Notify(
        [CallerMemberName] string? name = null)
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(name));
    }

    private string _serverId = "";

    public string ServerId
    {
        get => _serverId;
        set
        {
            _serverId = value;
            Notify();
        }
    }

    private double _cpu;

    public double Cpu
    {
        get => _cpu;
        set
        {
            _cpu = value;
            Notify();
        }
    }

    private double _memory;

    public double Memory
    {
        get => _memory;
        set
        {
            _memory = value;
            Notify();
        }
    }

    private double _totalMemoryGb;

    public double TotalMemoryGb
    {
        get => _totalMemoryGb;
        set
        {
            _totalMemoryGb = value;
            Notify();
        }
    }

    private double _usedMemoryGb;

    public double UsedMemoryGb
    {
        get => _usedMemoryGb;
        set
        {
            _usedMemoryGb = value;
            Notify();
        }
    }

    private double _freeMemoryGb;

    public double FreeMemoryGb
    {
        get => _freeMemoryGb;
        set
        {
            _freeMemoryGb = value;
            Notify();
        }
    }

    private string _timestamp = "";

    public string Timestamp
    {
        get => _timestamp;
        set
        {
            _timestamp = value;
            Notify();
        }
    }

    private ObservableCollection<ProcessDto>
        _processes = new();

    public ObservableCollection<ProcessDto>
        Processes
    {
        get => _processes;
        set
        {
            _processes = value;
            Notify();
        }
    }

    private DateTime _firstSeen;

    public DateTime FirstSeen
    {
        get => _firstSeen;
        set
        {
            _firstSeen = value;
            Notify();
        }
    }

    private DateTime _lastSeen;

    public DateTime LastSeen
    {
        get => _lastSeen;
        set
        {
            _lastSeen = value;
            Notify();
        }
    }

    private bool _isOnline;

    public bool IsOnline
    {
        get => _isOnline;
        set
        {
            _isOnline = value;
            Notify();
        }
    }

    private bool _isStale;

    public bool IsStale
    {
        get => _isStale;
        set
        {
            _isStale = value;
            Notify();
        }
    }

    private string _uptimeText = "";

    public string UptimeText
    {
        get => _uptimeText;
        set
        {
            _uptimeText = value;
            Notify();
        }
    }
}