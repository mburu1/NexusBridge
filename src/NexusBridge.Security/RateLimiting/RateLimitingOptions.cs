namespace NexusBridge.Security.RateLimiting;

/// <summary>
/// Strongly typed rate limiting configuration: a default policy plus optional per-client overrides.
/// </summary>
public class RateLimitingOptions
{
    public const string SectionName = "RateLimiting";

    public int PermitLimit { get; set; } = 100;
    public int WindowSeconds { get; set; } = 60;
    public List<ClientRateLimitPolicy> ClientOverrides { get; set; } = [];
}
