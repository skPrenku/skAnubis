using skAnubis.Collector.Storage;
using skAnubis.Collector.Pipeline;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<DatabaseService>();

builder.Services.AddHostedService<MetricProcessorService>();

builder.Services.AddControllers();

var app = builder.Build();

app.MapControllers();

app.Run();