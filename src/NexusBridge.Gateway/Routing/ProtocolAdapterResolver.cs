using NexusBridge.Core.Domain.Integrations;
using NexusBridge.Services.Adapters;

namespace NexusBridge.Gateway.Routing;

/// <summary>
/// Resolves the <see cref="IProtocolAdapter"/> that should handle a request originating from a given source protocol.
/// </summary>
public class ProtocolAdapterResolver
{
    private readonly IReadOnlyDictionary<ProtocolType, IProtocolAdapter> _adaptersBySourceProtocol;

    public ProtocolAdapterResolver(IEnumerable<IProtocolAdapter> adapters)
    {
        var registered = adapters.ToList();

        _adaptersBySourceProtocol = new Dictionary<ProtocolType, IProtocolAdapter>
        {
            [ProtocolType.Soap] = registered.OfType<SoapProtocolAdapter>().Single(),
            [ProtocolType.Rest] = registered.OfType<RestProtocolAdapter>().Single()
        };
    }

    public IProtocolAdapter Resolve(ProtocolType sourceProtocol)
    {
        if (!_adaptersBySourceProtocol.TryGetValue(sourceProtocol, out var adapter))
        {
            throw new NotSupportedException($"No protocol adapter is registered for source protocol '{sourceProtocol}'.");
        }

        return adapter;
    }
}
