using NexusBridge.Core.Domain.Integrations;
using NexusBridge.Gateway.Routing;
using NexusBridge.Services.Contracts;

namespace NexusBridge.Gateway.Endpoints.Soap;

/// <summary>
/// SOAP-facing implementation that delegates to the shared protocol adapter pipeline.
/// </summary>
public class IntegrationSoapService : IIntegrationSoapService
{
    private readonly ProtocolAdapterResolver _adapterResolver;
    private readonly ILogger<IntegrationSoapService> _logger;

    public IntegrationSoapService(ProtocolAdapterResolver adapterResolver, ILogger<IntegrationSoapService> logger)
    {
        _adapterResolver = adapterResolver;
        _logger = logger;
    }

    public async Task<TransformationSoapResponse> TransformAsync(TransformationSoapRequest request)
    {
        _logger.LogInformation("Received SOAP transformation request");

        var adapter = _adapterResolver.Resolve(ProtocolType.Soap);
        var result = await adapter.TransformAsync(
            new TransformationRequest(ProtocolType.Soap, ProtocolType.Rest, request.Payload),
            CancellationToken.None);

        return new TransformationSoapResponse
        {
            Success = result.Success,
            Payload = result.Payload,
            Error = result.Error
        };
    }
}
