namespace NexusBridge.IntegrationTests.Contracts;

/// <summary>
/// Shape of the JSON the API returns for a registered integration endpoint. A test-local DTO,
/// distinct from the domain's <c>IntegrationEndpoint</c> entity: that type has private setters and
/// no accessible constructor, so System.Text.Json can serialize it (what the API does) but cannot
/// deserialize into it (what a test client needs to do).
/// </summary>
public record IntegrationEndpointResponse(Guid Id, string Name, string Protocol, string Address);
