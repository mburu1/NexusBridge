namespace NexusBridge.Core.Diagnostics;

/// <summary>
/// Records every CQRS command/query dispatch — outcome and duration — to a dedicated diagnostics
/// trail, separate from general application logs.
/// </summary>
public interface ICqrsDiagnosticsLogger
{
    void RequestHandled(string requestName, TimeSpan elapsed);
    void RequestFailed(string requestName, TimeSpan elapsed, Exception exception);
}
