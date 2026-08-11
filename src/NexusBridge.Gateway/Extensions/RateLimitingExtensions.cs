using System.Threading.RateLimiting;
using NexusBridge.Security.Auditing;
using NexusBridge.Security.RateLimiting;

namespace NexusBridge.Gateway.Extensions;

/// <summary>
/// Wires per-client fixed-window rate limiting, resolving each client's policy from
/// <see cref="IClientRateLimitPolicyStore"/> (default policy plus configured per-client overrides)
/// and auditing every rejection.
/// </summary>
public static class RateLimitingExtensions
{
    public static IServiceCollection AddNexusBridgeRateLimiting(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
            {
                var clientKey = ResolveClientKey(context);
                var policyStore = context.RequestServices.GetRequiredService<IClientRateLimitPolicyStore>();
                var policy = policyStore.GetPolicy(clientKey);

                return RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: clientKey,
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = policy.PermitLimit,
                        Window = policy.Window
                    });
            });

            options.OnRejected = (context, cancellationToken) =>
            {
                var clientKey = ResolveClientKey(context.HttpContext);
                context.HttpContext.RequestServices
                    .GetRequiredService<ISecurityAuditLogger>()
                    .RateLimitExceeded(clientKey);
                return ValueTask.CompletedTask;
            };
        });

        return services;
    }

    private static string ResolveClientKey(HttpContext context) =>
        context.User.Identity?.Name
        ?? context.Request.Headers["X-Client-Id"].FirstOrDefault()
        ?? context.Connection.RemoteIpAddress?.ToString()
        ?? "anonymous";
}
