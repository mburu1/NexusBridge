namespace NexusBridge.Security.Authentication;

/// <summary>
/// Issues self-signed JWTs for local testing — Development only, see <see cref="DevTokenOptions"/>.
/// </summary>
public interface IDevTokenService
{
    string IssueToken(string subject, IEnumerable<string> scopes);
}
