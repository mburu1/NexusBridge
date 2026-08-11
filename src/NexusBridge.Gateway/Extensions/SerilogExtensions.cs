using Serilog;

namespace NexusBridge.Gateway.Extensions;

/// <summary>
/// Wires Serilog as the host's logging provider, writing structured logs to this project's own logs/ folder.
/// </summary>
public static class SerilogExtensions
{
    public static IHostBuilder UseNexusBridgeSerilog(this IHostBuilder hostBuilder)
    {
        return hostBuilder.UseSerilog((context, services, configuration) =>
        {
            configuration
                .ReadFrom.Configuration(context.Configuration)
                .ReadFrom.Services(services)
                .Enrich.FromLogContext()
                .Enrich.WithProperty("Project", "NexusBridge.Gateway")
                .WriteTo.Console()
                .WriteTo.File(
                    path: Path.Combine(AppContext.BaseDirectory, "logs", "gateway-.log"),
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 31);
        });
    }
}
