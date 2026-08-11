using NexusBridge.Core.Domain.Integrations;

namespace NexusBridge.Services.Contracts;

/// <summary>
/// Input payload for a protocol transformation (SOAP&lt;-&gt;JSON).
/// </summary>
public record TransformationRequest(ProtocolType SourceProtocol, ProtocolType TargetProtocol, string Payload);
