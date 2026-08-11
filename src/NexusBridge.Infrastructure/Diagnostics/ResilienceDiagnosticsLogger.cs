using NexusBridge.Infrastructure.Logging;

namespace NexusBridge.Infrastructure.Diagnostics;

/// <summary>
/// Writes resilience diagnostics to this project's own logs/ folder via a dedicated Serilog logger,
/// independent of the host application's general request logging.
/// </summary>
public sealed class ResilienceDiagnosticsLogger : IResilienceDiagnosticsLogger, IDisposable
{
    private readonly Serilog.Core.Logger _logger;

    public ResilienceDiagnosticsLogger()
    {
        _logger = InfrastructureLoggerFactory.Create();
    }

    public void RetryAttempted(string operationName, int attemptNumber, TimeSpan delay, Exception? exception) =>
        _logger.Warning(exception, "{Operation}: retry {AttemptNumber} after {Delay}", operationName, attemptNumber, delay);

    public void CircuitBreakerOpened(string operationName, TimeSpan breakDuration) =>
        _logger.Error("{Operation}: circuit breaker opened for {BreakDuration}", operationName, breakDuration);

    public void Dispose() => _logger.Dispose();
}
