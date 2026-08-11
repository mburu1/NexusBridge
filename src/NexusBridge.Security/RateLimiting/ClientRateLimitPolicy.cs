namespace NexusBridge.Security.RateLimiting;

/// <summary>
/// Defines per-client rate limit rules enforced by the Gateway's rate limiting middleware.
/// </summary>
public class ClientRateLimitPolicy
{
    public string ClientId { get; set; } = string.Empty;
    public int PermitLimit { get; set; }
    public TimeSpan Window { get; set; }
}
