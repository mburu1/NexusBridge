using System.ComponentModel.DataAnnotations;

namespace NexusBridge.Security.Authentication;

/// <summary>
/// Strongly typed OAuth 2.0 / JWT bearer configuration bound from appsettings.
/// </summary>
public class OAuthOptions
{
    public const string SectionName = "OAuth";

    [Required(AllowEmptyStrings = false)]
    public string Authority { get; set; } = string.Empty;

    [Required(AllowEmptyStrings = false)]
    public string Audience { get; set; } = string.Empty;
}
