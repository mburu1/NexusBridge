namespace NexusBridge.Security.RateLimiting;

/// <summary>
/// In-memory <see cref="IClientRateLimitPolicyStore"/> backed by configuration: a default policy plus
/// optional named client overrides.
/// </summary>
public class InMemoryClientRateLimitPolicyStore : IClientRateLimitPolicyStore
{
    private readonly ClientRateLimitPolicy _defaultPolicy;
    private readonly IReadOnlyDictionary<string, ClientRateLimitPolicy> _overrides;

    public InMemoryClientRateLimitPolicyStore(ClientRateLimitPolicy defaultPolicy, IEnumerable<ClientRateLimitPolicy> overrides)
    {
        _defaultPolicy = defaultPolicy;
        _overrides = overrides.ToDictionary(p => p.ClientId, StringComparer.OrdinalIgnoreCase);
    }

    public ClientRateLimitPolicy GetPolicy(string clientId) =>
        _overrides.TryGetValue(clientId, out var policy) ? policy : _defaultPolicy;
}
