namespace NexusBridge.Core.Exceptions;

/// <summary>
/// Thrown when a SOAP&lt;-&gt;REST payload transformation fails.
/// </summary>
public class ProtocolTransformationException : NexusBridgeException
{
    public ProtocolTransformationException(string message) : base(message)
    {
    }
}
