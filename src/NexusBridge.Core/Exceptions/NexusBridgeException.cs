namespace NexusBridge.Core.Exceptions;

/// <summary>
/// Base exception type for all NexusBridge domain and application errors.
/// </summary>
public class NexusBridgeException : Exception
{
    public NexusBridgeException(string message) : base(message)
    {
    }
}
