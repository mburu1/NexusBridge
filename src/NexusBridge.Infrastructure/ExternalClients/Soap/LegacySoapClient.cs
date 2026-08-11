using System.ServiceModel;
using System.ServiceModel.Channels;
using NexusBridge.Infrastructure.Diagnostics;
using NexusBridge.Infrastructure.Resilience;

namespace NexusBridge.Infrastructure.ExternalClients.Soap;

/// <summary>
/// Calls legacy SOAP systems over HTTP(S) through a WCF-style channel, wrapping every call in the
/// shared retry/circuit-breaker/timeout resilience pipeline.
/// </summary>
public class LegacySoapClient
{
    private readonly IResilienceDiagnosticsLogger _diagnostics;

    public LegacySoapClient(IResilienceDiagnosticsLogger diagnostics)
    {
        _diagnostics = diagnostics;
    }

    /// <summary>
    /// Opens a channel to <paramref name="endpointAddress"/> and invokes <paramref name="operation"/>
    /// against it, retrying transient failures and tripping a circuit breaker on sustained failure.
    /// </summary>
    public async Task<TResult> InvokeAsync<TChannel, TResult>(
        string endpointAddress,
        Func<TChannel, Task<TResult>> operation,
        CancellationToken cancellationToken)
        where TChannel : class
    {
        var channel = CreateChannel<TChannel>(endpointAddress);
        var pipeline = ResiliencePolicies.CreateDownstreamCallPipeline(typeof(TChannel).Name, _diagnostics);

        try
        {
            return await pipeline.ExecuteAsync(async _ => await operation(channel), cancellationToken);
        }
        finally
        {
            if (channel is ICommunicationObject communicationObject)
            {
                communicationObject.Close();
            }
        }
    }

    private static TChannel CreateChannel<TChannel>(string endpointAddress) where TChannel : class
    {
        var isHttps = endpointAddress.StartsWith("https://", StringComparison.OrdinalIgnoreCase);
        var binding = new BasicHttpBinding(isHttps ? BasicHttpSecurityMode.Transport : BasicHttpSecurityMode.None);
        var factory = new ChannelFactory<TChannel>(binding, new EndpointAddress(endpointAddress));
        return factory.CreateChannel();
    }
}
