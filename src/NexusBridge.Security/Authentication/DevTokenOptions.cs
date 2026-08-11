using System.ComponentModel.DataAnnotations;

namespace NexusBridge.Security.Authentication;

/// <summary>
/// Configuration for the Development-only self-signed token issuer. Never used outside
/// <see cref="Microsoft.Extensions.Hosting.IHostEnvironment.IsDevelopment"/> — production and every
/// other environment validate JWTs against the real <see cref="OAuthOptions.Authority"/> instead.
/// </summary>
public class DevTokenOptions
{
    public const string SectionName = "DevToken";

    [Required(AllowEmptyStrings = false, ErrorMessage = "DevToken:SigningKey must be set to use the /dev/token endpoint.")]
    [MinLength(32, ErrorMessage = "DevToken:SigningKey must be at least 32 characters for HMAC-SHA256.")]
    public string SigningKey { get; set; } = string.Empty;

    public string Issuer { get; set; } = "https://dev.nexusbridge.local";
    public string Audience { get; set; } = "nexusbridge-gateway";
    public int LifetimeMinutes { get; set; } = 60;
}
