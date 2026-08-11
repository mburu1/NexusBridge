namespace NexusBridge.Infrastructure.Diagnostics;

/// <summary>
/// Records resilience pipeline events — retries and circuit breaker trips — for downstream
/// integration calls, to a dedicated diagnostics trail separate from general application logs.
/// </summary>
public interface IResilienceDiagnosticsLogger
{
    void RetryAttempted(string operationName, int attemptNumber, TimeSpan delay, Exception? exception);
    void CircuitBreakerOpened(string operationName, TimeSpan breakDuration);
}
