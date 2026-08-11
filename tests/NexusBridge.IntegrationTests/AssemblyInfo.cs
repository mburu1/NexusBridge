using Xunit;

// Each test spins up its own full WebApplicationFactory host (DI container, OpenTelemetry, SoapCore,
// etc.). Letting xUnit run test classes in parallel means many of these heavy hosts start
// concurrently, which has proven flaky in constrained environments (intermittent
// "entry point exited without ever building an IHost" failures). Running sequentially costs wall
// time but keeps results deterministic.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
