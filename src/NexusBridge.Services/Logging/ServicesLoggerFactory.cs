using Serilog;
using Serilog.Core;

namespace NexusBridge.Services.Logging;

/// <summary>
/// Creates a Serilog logger that writes NexusBridge.Services diagnostics to this project's own logs/ folder.
/// </summary>
public static class ServicesLoggerFactory
{
    public static Logger Create() =>
        new LoggerConfiguration()
            .Enrich.WithProperty("Project", "NexusBridge.Services")
            .WriteTo.File(
                path: Path.Combine(AppContext.BaseDirectory, "logs", "services-.log"),
                rollingInterval: RollingInterval.Day)
            .CreateLogger();
}
