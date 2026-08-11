using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace NexusBridge.Security.Authentication;

/// <summary>
/// Mints JWTs signed with <see cref="DevTokenOptions.SigningKey"/>, validated by the matching
/// symmetric-key <c>TokenValidationParameters</c> the Gateway configures only in Development
/// (see Gateway's <c>SecurityExtensions</c>). Lets local testing get a working bearer token without
/// standing up a real OAuth 2.0 authority.
/// </summary>
public class DevTokenService : IDevTokenService
{
    private readonly DevTokenOptions _options;

    public DevTokenService(IOptions<DevTokenOptions> options)
    {
        _options = options.Value;
    }

    public string IssueToken(string subject, IEnumerable<string> scopes)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, subject),
            new(ClaimTypes.Name, subject)
        };
        claims.AddRange(scopes.Select(scope => new Claim("scope", scope)));

        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SigningKey));
        var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_options.LifetimeMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
