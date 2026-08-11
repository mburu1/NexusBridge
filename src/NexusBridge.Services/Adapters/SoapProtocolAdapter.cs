using System.Diagnostics;
using Microsoft.Extensions.Logging;
using NexusBridge.Services.Contracts;
using NexusBridge.Services.Diagnostics;
using NexusBridge.Services.Transformation;

namespace NexusBridge.Services.Adapters;

/// <summary>
/// Adapts SOAP (XML) requests for downstream REST/GraphQL microservices.
/// </summary>
public class SoapProtocolAdapter : IProtocolAdapter
{
    private readonly SoapToJsonTransformer _transformer;
    private readonly ITransformationDiagnosticsLogger _diagnostics;
    private readonly ILogger<SoapProtocolAdapter> _logger;

    public SoapProtocolAdapter(
        SoapToJsonTransformer transformer,
        ITransformationDiagnosticsLogger diagnostics,
        ILogger<SoapProtocolAdapter> logger)
    {
        _transformer = transformer;
        _diagnostics = diagnostics;
        _logger = logger;
    }

    public Task<TransformationResult> TransformAsync(TransformationRequest request, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            var json = _transformer.Transform(request.Payload);
            _diagnostics.TransformationSucceeded(nameof(SoapProtocolAdapter), request.Payload.Length, json.Length, stopwatch.Elapsed);
            return Task.FromResult(new TransformationResult(true, json, null));
        }
        catch (Exception ex)
        {
            _diagnostics.TransformationFailed(nameof(SoapProtocolAdapter), request.Payload.Length, ex.Message, stopwatch.Elapsed);
            _logger.LogWarning(ex, "SOAP-to-JSON transformation failed");
            return Task.FromResult(new TransformationResult(false, null, ex.Message));
        }
    }
}
