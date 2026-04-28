using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Primitives;

namespace skAnubis.Agent.Config;

public class ConfigLoader
{
    private IConfigurationRoot _config;

    public AgentConfig Current { get; private set; } = new();

    public ConfigLoader()
    {
        _config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        Load();

        ChangeToken.OnChange(() => _config.GetReloadToken(), () =>
        {
            Console.WriteLine("Config reloaded");
            Load();
        });
    }

    private void Load()
    {
        var cfg = new AgentConfig();
        _config.Bind(cfg);
        Current = cfg;
    }
}