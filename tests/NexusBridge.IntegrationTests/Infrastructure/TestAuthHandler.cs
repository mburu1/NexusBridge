using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace NexusBridge.IntegrationTests.Infrastructure;

/// <summary>
/// Test-only authentication handler standing in for JWT bearer validation. Reads the
/// "X-Test-Scopes" request header (space-delimited OAuth scopes) to control which scopes the
/// simulated caller carries; a request with no header gets every scope the API defines. Sending
/// <see cref="AnonymousHeaderValue"/> simulates a caller with no credentials at all, so tests can
/// exercise the 401/403 paths without a real identity provider.
/// </summary>
public class TestAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public const string SchemeName = "Test";
    public const string ScopesHeader = "X-Test-Scopes";
    public const string AllScopes = "integrations:read integrations:write";
    public const string AnonymousHeaderValue = "__anonymous__";

    public TestAuthHandler(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
        : base(options, logger, encoder)
    {
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var scopesHeader = Request.Headers.TryGetValue(ScopesHeader, out var values)
            ? values.ToString()
            : AllScopes;

        if (scopesHeader == AnonymousHeaderValue)
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        var claims = new List<Claim> { new(ClaimTypes.Name, "test-client") };
        claims.AddRange(scopesHeader
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(scope => new Claim("scope", scope)));

        var identity = new ClaimsIdentity(claims, SchemeName);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, SchemeName);

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}
