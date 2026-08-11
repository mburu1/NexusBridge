namespace NexusBridge.Security.RateLimiting;

/// <summary>
/// Resolves the rate limit policy that applies to a given client id.
/// </summary>
public interface IClientRateLimitPolicyStore
{
    ClientRateLimitPolicy GetPolicy(string clientId);
}
