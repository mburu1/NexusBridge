using NexusBridge.Core.Logging;

namespace NexusBridge.Core.Diagnostics;

/// <summary>
/// Writes CQRS dispatch diagnostics to this project's own logs/ folder via a dedicated Serilog
/// logger, independent of the host application's general request logging.
/// </summary>
public sealed class CqrsDiagnosticsLogger : ICqrsDiagnosticsLogger, IDisposable
{
    private readonly Serilog.Core.Logger _logger;

    public CqrsDiagnosticsLogger()
    {
        _logger = CoreLoggerFactory.Create();
    }

    public void RequestHandled(string requestName, TimeSpan elapsed) =>
        _logger.Information("{RequestName} handled in {ElapsedMs}ms", requestName, elapsed.TotalMilliseconds);

    public void RequestFailed(string requestName, TimeSpan elapsed, Exception exception) =>
        _logger.Warning(exception, "{RequestName} failed after {ElapsedMs}ms", requestName, elapsed.TotalMilliseconds);

    public void Dispose() => _logger.Dispose();
}
