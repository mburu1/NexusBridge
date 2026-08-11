using Microsoft.AspNetCore.Authorization;
using NexusBridge.Security.Auditing;
using NexusBridge.Security.Authentication;

namespace NexusBridge.Security.Authorization;

/// <summary>
/// Enforces that the caller's JWT carries the OAuth 2.0 scope required by the requested policy,
/// auditing every denial.
/// </summary>
public class ScopeAuthorizationHandler : AuthorizationHandler<ScopeRequirement>
{
    private readonly ISecurityAuditLogger _auditLogger;

    public ScopeAuthorizationHandler(ISecurityAuditLogger auditLogger)
    {
        _auditLogger = auditLogger;
    }

    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, ScopeRequirement requirement)
    {
        if (JwtTokenValidator.HasScope(context.User, requirement.Scope))
        {
            context.Succeed(requirement);
        }
        else
        {
            _auditLogger.AuthorizationDenied(context.User.Identity?.Name, requirement.Scope);
        }

        return Task.CompletedTask;
    }
}

/// <summary>
/// Authorization requirement carrying the OAuth 2.0 scope a policy demands.
/// </summary>
public class ScopeRequirement : IAuthorizationRequirement
{
    public ScopeRequirement(string scope)
    {
        Scope = scope;
    }

    public string Scope { get; }
}
