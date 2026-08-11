using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using NexusBridge.Core.Domain.Integrations;
using NexusBridge.Core.Events;
using NexusBridge.Core.Features.Integrations;
using NexusBridge.IntegrationTests.Contracts;
using NexusBridge.IntegrationTests.Infrastructure;
using NexusBridge.Services.Contracts;

namespace NexusBridge.IntegrationTests.Controllers;

public class IntegrationsControllerTests
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    [Fact]
    public async Task Register_WithValidPayload_ReturnsCreatedWithEndpoint()
    {
        using var factory = new NexusBridgeApiFactory();
        using var client = factory.CreateClient();

        var command = new RegisterIntegrationEndpointCommand("Warehouse API", ProtocolType.Rest, "https://warehouse.example.com/api");

        var response = await client.PostAsJsonAsync("api/integrations", command, JsonOptions);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);

        var body = await response.Content.ReadFromJsonAsync<IntegrationEndpointResponse>(JsonOptions);
        Assert.NotNull(body);
        Assert.NotEqual(Guid.Empty, body!.Id);
        Assert.Equal("Warehouse API", body.Name);
        Assert.Equal("Rest", body.Protocol);
        Assert.Equal("https://warehouse.example.com/api", body.Address);
    }

    [Fact]
    public async Task Register_WithEmptyName_ReturnsBadRequest()
    {
        using var factory = new NexusBridgeApiFactory();
        using var client = factory.CreateClient();

        var command = new RegisterIntegrationEndpointCommand(string.Empty, ProtocolType.Rest, "https://warehouse.example.com/api");

        var response = await client.PostAsJsonAsync("api/integrations", command, JsonOptions);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Register_PublishesIntegrationEndpointRegisteredEvent()
    {
        using var factory = new NexusBridgeApiFactory();
        using var client = factory.CreateClient();

        var command = new RegisterIntegrationEndpointCommand("Billing API", ProtocolType.Soap, "https://billing.example.com/soap");

        var response = await client.PostAsJsonAsync("api/integrations", command, JsonOptions);
        var body = await response.Content.ReadFromJsonAsync<IntegrationEndpointResponse>(JsonOptions);

        var registeredEvent = Assert.Single(factory.EventPublisher.PublishedEvents.OfType<IntegrationEndpointRegisteredEvent>());
        Assert.Equal(body!.Id, registeredEvent.IntegrationId);
        Assert.Equal("Billing API", registeredEvent.Name);
    }

    [Fact]
    public async Task Register_WithoutWriteScope_ReturnsForbidden()
    {
        using var factory = new NexusBridgeApiFactory();
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add(TestAuthHandler.ScopesHeader, "integrations:read");

        var command = new RegisterIntegrationEndpointCommand("Warehouse API", ProtocolType.Rest, "https://warehouse.example.com/api");

        var response = await client.PostAsJsonAsync("api/integrations", command, JsonOptions);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Register_WithoutAuthentication_ReturnsUnauthorized()
    {
        using var factory = new NexusBridgeApiFactory();
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add(TestAuthHandler.ScopesHeader, TestAuthHandler.AnonymousHeaderValue);

        var command = new RegisterIntegrationEndpointCommand("Warehouse API", ProtocolType.Rest, "https://warehouse.example.com/api");

        var response = await client.PostAsJsonAsync("api/integrations", command, JsonOptions);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetById_ForRegisteredEndpoint_ReturnsIt()
    {
        using var factory = new NexusBridgeApiFactory();
        using var client = factory.CreateClient();

        var command = new RegisterIntegrationEndpointCommand("Warehouse API", ProtocolType.Rest, "https://warehouse.example.com/api");
        var registerResponse = await client.PostAsJsonAsync("api/integrations", command, JsonOptions);
        var registered = await registerResponse.Content.ReadFromJsonAsync<IntegrationEndpointResponse>(JsonOptions);

        var response = await client.GetAsync($"api/integrations/{registered!.Id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<IntegrationEndpointResponse>(JsonOptions);
        Assert.Equal(registered.Id, body!.Id);
    }

    [Fact]
    public async Task GetById_ForUnknownId_ReturnsNotFound()
    {
        using var factory = new NexusBridgeApiFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync($"api/integrations/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task List_ReturnsEveryRegisteredEndpoint()
    {
        using var factory = new NexusBridgeApiFactory();
        using var client = factory.CreateClient();

        await client.PostAsJsonAsync("api/integrations", new RegisterIntegrationEndpointCommand("A", ProtocolType.Rest, "https://a.example.com"), JsonOptions);
        await client.PostAsJsonAsync("api/integrations", new RegisterIntegrationEndpointCommand("B", ProtocolType.Soap, "https://b.example.com"), JsonOptions);

        var response = await client.GetAsync("api/integrations");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<List<IntegrationEndpointResponse>>(JsonOptions);
        Assert.NotNull(body);
        Assert.Equal(2, body!.Count);
        Assert.Contains(body, e => e.Name == "A");
        Assert.Contains(body, e => e.Name == "B");
    }

    [Fact]
    public async Task GetSupportedProtocols_ReturnsAllProtocolNames()
    {
        using var factory = new NexusBridgeApiFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("api/integrations/protocols");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var protocols = await response.Content.ReadFromJsonAsync<List<string>>(JsonOptions);
        Assert.Equal(Enum.GetNames<ProtocolType>().OrderBy(n => n), protocols!.OrderBy(n => n));
    }

    [Fact]
    public async Task Transform_SoapToJson_ReturnsTransformedPayload()
    {
        using var factory = new NexusBridgeApiFactory();
        using var client = factory.CreateClient();

        var request = new TransformationRequest(ProtocolType.Soap, ProtocolType.Rest, "<Customer><Name>Alice</Name></Customer>");

        var response = await client.PostAsJsonAsync("api/integrations/transform", request, JsonOptions);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<TransformationResult>(JsonOptions);
        Assert.True(result!.Success);
        Assert.Contains("Alice", result.Payload);
    }

    [Fact]
    public async Task Transform_WithMalformedXml_ReturnsBadRequest()
    {
        using var factory = new NexusBridgeApiFactory();
        using var client = factory.CreateClient();

        var request = new TransformationRequest(ProtocolType.Soap, ProtocolType.Rest, "<Customer><Name>Alice</Name>");

        var response = await client.PostAsJsonAsync("api/integrations/transform", request, JsonOptions);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<TransformationResult>(JsonOptions);
        Assert.False(result!.Success);
        Assert.NotNull(result.Error);
    }
}
