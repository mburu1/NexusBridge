using Serilog;
using Serilog.Core;

namespace NexusBridge.Security.Logging;

/// <summary>
/// Creates a Serilog logger that writes NexusBridge.Security diagnostics to this project's own logs/ folder.
/// </summary>
public static class SecurityLoggerFactory
{
    public static Logger Create() =>
        new LoggerConfiguration()
            .Enrich.WithProperty("Project", "NexusBridge.Security")
            .WriteTo.File(
                path: Path.Combine(AppContext.BaseDirectory, "logs", "security-.log"),
                rollingInterval: RollingInterval.Day)
            .CreateLogger();
}
