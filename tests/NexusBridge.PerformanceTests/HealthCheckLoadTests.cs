using NBomber.CSharp;
using NexusBridge.PerformanceTests.Infrastructure;

namespace NexusBridge.PerformanceTests;

/// <summary>
/// NBomber load scenario for the Gateway's unauthenticated <c>/health</c> endpoint. Runs against an
/// in-process TestServer, so it needs no live deployment and gives a deterministic pass/fail signal
/// for CI — not representative real-network latency numbers. For that, and for load-testing
/// authenticated/business endpoints against a running environment, use the k6 scripts under k6/.
/// </summary>
public class HealthCheckLoadTests
{
    [Fact]
    public void Health_SustainsLoadWithoutErrors()
    {
        using var factory = new PerformanceTestApiFactory();
        using var client = factory.CreateClient();

        var scenario = Scenario.Create("health_check", async _ =>
        {
            var response = await client.GetAsync("/health");
            return response.IsSuccessStatusCode ? Response.Ok() : Response.Fail();
        })
        .WithoutWarmUp()
        .WithLoadSimulations(Simulation.Inject(rate: 20, interval: TimeSpan.FromSeconds(1), during: TimeSpan.FromSeconds(5)));

        var stats = NBomberRunner
            .RegisterScenarios(scenario)
            .WithoutReports()
            .Run();

        var scenarioStats = stats.ScenarioStats.Single(s => s.ScenarioName == "health_check");

        Assert.True(scenarioStats.AllRequestCount > 0, "Expected the scenario to have made at least one request.");
        Assert.Equal(0, scenarioStats.AllFailCount);
    }
}
