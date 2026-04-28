using skAnubis.Agent.Config;

namespace skAnubis.Agent.Logging;

public class LoggerService
{
    private readonly AgentConfig _config;
    private string _logFilePath = "";

    public LoggerService(AgentConfig config)
    {
        _config = config;

        if (!_config.Logging.Enabled)
            return;

        Directory.CreateDirectory(_config.Logging.Directory);

        _logFilePath = Path.Combine(
            _config.Logging.Directory,
            $"log_{DateTime.UtcNow:yyyyMMdd}.txt"
        );
    }

    public void Log(string message)
    {
        if (!_config.Logging.Enabled)
            return;

        RotateIfNeeded();

        File.AppendAllText(_logFilePath,
            $"[{DateTime.UtcNow}] {message}{Environment.NewLine}");
    }

    private void RotateIfNeeded()
    {
        if (!File.Exists(_logFilePath))
            return;

        var sizeMb = new FileInfo(_logFilePath).Length / (1024 * 1024);

        if (sizeMb > _config.Logging.MaxFileSizeMB)
        {
            _logFilePath = Path.Combine(
                _config.Logging.Directory,
                $"log_{DateTime.UtcNow:yyyyMMdd_HHmmss}.txt"
            );
        }

        CleanupOldLogs();
    }

    private void CleanupOldLogs()
    {
        var files = Directory.GetFiles(_config.Logging.Directory);

        foreach (var file in files)
        {
            var age = DateTime.UtcNow - File.GetCreationTimeUtc(file);

            if (age.TotalDays > _config.Logging.RetentionDays)
            {
                File.Delete(file);
            }
        }
    }
}