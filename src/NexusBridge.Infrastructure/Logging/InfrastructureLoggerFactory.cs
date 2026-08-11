using Serilog;
using Serilog.Core;

namespace NexusBridge.Infrastructure.Logging;

/// <summary>
/// Creates a Serilog logger that writes NexusBridge.Infrastructure diagnostics to this project's own logs/ folder.
/// </summary>
public static class InfrastructureLoggerFactory
{
    public static Logger Create() =>
        new LoggerConfiguration()
            .Enrich.WithProperty("Project", "NexusBridge.Infrastructure")
            .WriteTo.File(
                path: Path.Combine(AppContext.BaseDirectory, "logs", "infrastructure-.log"),
                rollingInterval: RollingInterval.Day)
            .CreateLogger();
}
