using NexusBridge.Services.Logging;

namespace NexusBridge.Services.Diagnostics;

/// <summary>
/// Writes transformation diagnostics to this project's own logs/ folder via a dedicated Serilog
/// logger, independent of the host application's general request logging.
/// </summary>
public sealed class TransformationDiagnosticsLogger : ITransformationDiagnosticsLogger, IDisposable
{
    private readonly Serilog.Core.Logger _logger;

    public TransformationDiagnosticsLogger()
    {
        _logger = ServicesLoggerFactory.Create();
    }

    public void TransformationSucceeded(string adapterName, int inputLength, int outputLength, TimeSpan elapsed) =>
        _logger.Information(
            "{Adapter} transformed {InputLength} byte(s) into {OutputLength} byte(s) in {ElapsedMs}ms",
            adapterName, inputLength, outputLength, elapsed.TotalMilliseconds);

    public void TransformationFailed(string adapterName, int inputLength, string error, TimeSpan elapsed) =>
        _logger.Warning(
            "{Adapter} failed to transform {InputLength} byte(s) after {ElapsedMs}ms: {Error}",
            adapterName, inputLength, elapsed.TotalMilliseconds, error);

    public void Dispose() => _logger.Dispose();
}
