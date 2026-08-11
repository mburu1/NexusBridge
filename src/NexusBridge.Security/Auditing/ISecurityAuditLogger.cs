namespace NexusBridge.Security.Auditing;

/// <summary>
/// Records security-relevant events — denied authorization, failed authentication, rate limit
/// violations — to a dedicated audit trail, separate from general application request logs.
/// </summary>
public interface ISecurityAuditLogger
{
    void AuthorizationDenied(string? subject, string scope);
    void AuthenticationFailed(string reason);
    void RateLimitExceeded(string clientId);
}
