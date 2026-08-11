using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using NexusBridge.Security.Auditing;
using NexusBridge.Security.Authentication;
using NexusBridge.Security.Authorization;
using NexusBridge.Security.RateLimiting;

namespace NexusBridge.Security.DependencyInjection;

/// <summary>
/// Registers everything the Security project provides: OAuth options (validated at startup), the
/// scope authorization handler, the security audit logger, and the per-client rate limit policy store.
/// </summary>
public static class SecurityServiceCollectionExtensions
{
    public static IServiceCollection AddNexusBridgeSecurityServices(this IServiceCollection services, IConfiguration configuration)
    {
        services
            .AddOptions<OAuthOptions>()
            .Bind(configuration.GetSection(OAuthOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton<ISecurityAuditLogger, SecurityAuditLogger>();
        services.AddSingleton<IAuthorizationHandler, ScopeAuthorizationHandler>();

        services.Configure<RateLimitingOptions>(configuration.GetSection(RateLimitingOptions.SectionName));
        services.AddSingleton<IClientRateLimitPolicyStore>(sp =>
        {
            var options = sp.GetRequiredService<IOptions<RateLimitingOptions>>().Value;
            var defaultPolicy = new ClientRateLimitPolicy
            {
                ClientId = "*",
                PermitLimit = options.PermitLimit,
                Window = TimeSpan.FromSeconds(options.WindowSeconds)
            };

            return new InMemoryClientRateLimitPolicyStore(defaultPolicy, options.ClientOverrides);
        });

        return services;
    }
}
