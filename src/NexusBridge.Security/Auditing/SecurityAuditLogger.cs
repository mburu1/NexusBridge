using NexusBridge.Security.Logging;

namespace NexusBridge.Security.Auditing;

/// <summary>
/// Writes security audit events to this project's own logs/ folder via a dedicated Serilog logger,
/// independent of the host application's general request logging.
/// </summary>
public sealed class SecurityAuditLogger : ISecurityAuditLogger, IDisposable
{
    private readonly Serilog.Core.Logger _logger;

    public SecurityAuditLogger()
    {
        _logger = SecurityLoggerFactory.Create();
    }

    public void AuthorizationDenied(string? subject, string scope) =>
        _logger.Warning("Authorization denied for {Subject} - missing scope {Scope}", subject ?? "anonymous", scope);

    public void AuthenticationFailed(string reason) =>
        _logger.Warning("Authentication failed: {Reason}", reason);

    public void RateLimitExceeded(string clientId) =>
        _logger.Warning("Rate limit exceeded for client {ClientId}", clientId);

    public void Dispose() => _logger.Dispose();
}
