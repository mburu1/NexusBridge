namespace NexusBridge.Gateway.Endpoints.Dev;

/// <summary>
/// Request body for the Development-only token issuance endpoint. Both fields are optional: an
/// omitted subject defaults to "dev-user", and omitted scopes default to every scope the API defines.
/// </summary>
public record DevTokenRequest(string? Subject, string[]? Scopes);
