namespace NexusBridge.Services.Contracts;

/// <summary>
/// Output payload produced by a protocol transformation.
/// </summary>
public record TransformationResult(bool Success, string? Payload, string? Error);
