namespace NexusBridge.Services.Diagnostics;

/// <summary>
/// Records protocol transformation attempts — success or failure, size, and duration — to a
/// dedicated diagnostics trail, separate from general application logs.
/// </summary>
public interface ITransformationDiagnosticsLogger
{
    void TransformationSucceeded(string adapterName, int inputLength, int outputLength, TimeSpan elapsed);
    void TransformationFailed(string adapterName, int inputLength, string error, TimeSpan elapsed);
}
