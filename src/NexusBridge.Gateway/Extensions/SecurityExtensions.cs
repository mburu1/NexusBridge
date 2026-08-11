using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using NexusBridge.Security.Auditing;
using NexusBridge.Security.Authentication;
using NexusBridge.Security.Authorization;
using NexusBridge.Security.DependencyInjection;

namespace NexusBridge.Gateway.Extensions;

/// <summary>
/// Wires OAuth 2.0 / JWT bearer authentication and the scope-based authorization policies the API enforces.
/// </summary>
public static class SecurityExtensions
{
    /// <summary>
    /// Names of the authorization policies exposed to controllers.
    /// </summary>
    public static class Policies
    {
        public const string IntegrationsRead = "integrations:read";
        public const string IntegrationsWrite = "integrations:write";
    }

    public static IServiceCollection AddNexusBridgeSecurity(this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        // Registers OAuthOptions (validated at startup), the ScopeAuthorizationHandler + audit logger,
        // and the per-client rate limit policy store.
        services.AddNexusBridgeSecurityServices(configuration);

        var authenticationBuilder = services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme);

        if (environment.IsDevelopment())
        {
            // No real OAuth 2.0 authority to validate against locally: mint and validate JWTs with a
            // shared symmetric key instead, via the /dev/token endpoint (see Program.cs). Never used
            // outside Development — every other environment validates against the real Authority below.
            services
                .AddOptions<DevTokenOptions>()
                .Bind(configuration.GetSection(DevTokenOptions.SectionName))
                .ValidateDataAnnotations()
                .ValidateOnStart();
            services.AddSingleton<IDevTokenService, DevTokenService>();

            authenticationBuilder.AddJwtBearer(options =>
            {
                var devTokenOptions = configuration.GetSection(DevTokenOptions.SectionName).Get<DevTokenOptions>() ?? new DevTokenOptions();
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = devTokenOptions.Issuer,
                    ValidateAudience = true,
                    ValidAudience = devTokenOptions.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(devTokenOptions.SigningKey)),
                    ValidateLifetime = true
                };
                options.Events = AuditingEvents();
            });
        }
        else
        {
            authenticationBuilder.AddJwtBearer(options =>
            {
                var oauthOptions = configuration.GetSection(OAuthOptions.SectionName).Get<OAuthOptions>() ?? new OAuthOptions();
                options.Authority = oauthOptions.Authority;
                options.Audience = oauthOptions.Audience;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true
                };
                options.Events = AuditingEvents();
            });
        }

        services.AddAuthorization(options =>
        {
            options.AddPolicy(Policies.IntegrationsRead, policy =>
                policy.Requirements.Add(new ScopeRequirement(Policies.IntegrationsRead)));

            options.AddPolicy(Policies.IntegrationsWrite, policy =>
                policy.Requirements.Add(new ScopeRequirement(Policies.IntegrationsWrite)));
        });

        return services;
    }

    private static JwtBearerEvents AuditingEvents() => new()
    {
        OnAuthenticationFailed = context =>
        {
            context.HttpContext.RequestServices
                .GetRequiredService<ISecurityAuditLogger>()
                .AuthenticationFailed(context.Exception.Message);
            return Task.CompletedTask;
        }
    };
}
