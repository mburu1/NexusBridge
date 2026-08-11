using Serilog;
using Serilog.Core;

namespace NexusBridge.Core.Logging;

/// <summary>
/// Creates a Serilog logger that writes NexusBridge.Core diagnostics to this project's own logs/ folder.
/// </summary>
public static class CoreLoggerFactory
{
    public static Logger Create() =>
        new LoggerConfiguration()
            .Enrich.WithProperty("Project", "NexusBridge.Core")
            .WriteTo.File(
                path: Path.Combine(AppContext.BaseDirectory, "logs", "core-.log"),
                rollingInterval: RollingInterval.Day)
            .CreateLogger();
}
