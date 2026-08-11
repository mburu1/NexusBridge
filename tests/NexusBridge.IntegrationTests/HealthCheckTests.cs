using System.Net;
using NexusBridge.IntegrationTests.Infrastructure;

namespace NexusBridge.IntegrationTests;

public class HealthCheckTests
{
    [Fact]
    public async Task Health_ReturnsOk()
    {
        using var factory = new NexusBridgeApiFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
