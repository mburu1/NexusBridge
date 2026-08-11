using System.Diagnostics;
using Microsoft.Extensions.Logging;
using NexusBridge.Services.Contracts;
using NexusBridge.Services.Diagnostics;
using NexusBridge.Services.Transformation;

namespace NexusBridge.Services.Adapters;

/// <summary>
/// Adapts REST (JSON) requests for downstream SOAP legacy systems.
/// </summary>
public class RestProtocolAdapter : IProtocolAdapter
{
    private readonly JsonToSoapTransformer _transformer;
    private readonly ITransformationDiagnosticsLogger _diagnostics;
    private readonly ILogger<RestProtocolAdapter> _logger;

    public RestProtocolAdapter(
        JsonToSoapTransformer transformer,
        ITransformationDiagnosticsLogger diagnostics,
        ILogger<RestProtocolAdapter> logger)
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
            var xml = _transformer.Transform(request.Payload);
            _diagnostics.TransformationSucceeded(nameof(RestProtocolAdapter), request.Payload.Length, xml.Length, stopwatch.Elapsed);
            return Task.FromResult(new TransformationResult(true, xml, null));
        }
        catch (Exception ex)
        {
            _diagnostics.TransformationFailed(nameof(RestProtocolAdapter), request.Payload.Length, ex.Message, stopwatch.Elapsed);
            _logger.LogWarning(ex, "JSON-to-SOAP transformation failed");
            return Task.FromResult(new TransformationResult(false, null, ex.Message));
        }
    }
}
