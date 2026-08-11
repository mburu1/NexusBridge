using System.Security.Claims;

namespace NexusBridge.Security.Authentication;

/// <summary>
/// Extracts OAuth 2.0 scopes from a validated <see cref="ClaimsPrincipal"/>, supporting both the
/// single space-delimited "scope" claim and providers that issue one "scope" claim per value.
/// </summary>
public static class JwtTokenValidator
{
    private const string ScopeClaimType = "scope";

    public static IReadOnlyCollection<string> GetScopes(ClaimsPrincipal principal)
    {
        var scopes = new HashSet<string>(StringComparer.Ordinal);

        foreach (var claim in principal.FindAll(ScopeClaimType))
        {
            foreach (var scope in claim.Value.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                scopes.Add(scope);
            }
        }

        return scopes;
    }

    public static bool HasScope(ClaimsPrincipal principal, string scope) =>
        GetScopes(principal).Contains(scope);
}
