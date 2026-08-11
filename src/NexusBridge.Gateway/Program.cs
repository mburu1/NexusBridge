using System.Text.Json.Serialization;
using NexusBridge.Gateway.Endpoints.Dev;
using NexusBridge.Gateway.Endpoints.Soap;
using NexusBridge.Gateway.Extensions;
using NexusBridge.Gateway.Middleware;
using NexusBridge.Gateway.Routing;
using NexusBridge.Infrastructure.DependencyInjection;
using NexusBridge.Security.Authentication;
using NexusBridge.Services.DependencyInjection;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    Log.Information("Starting NexusBridge.Gateway");

    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseNexusBridgeSerilog();

    builder.Services
        .AddControllers()
        .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

    builder.Services.AddOpenApi(options => options.AddDocumentTransformer<BearerSecuritySchemeTransformer>());

    builder.Services.AddNexusBridgeMediatR();
    builder.Services.AddNexusBridgeOpenTelemetry(builder.Configuration);
    builder.Services.AddNexusBridgeSecurity(builder.Configuration, builder.Environment);
    builder.Services.AddNexusBridgeRateLimiting();
    builder.Services.AddNexusBridgeSoap();

    builder.Services.AddNexusBridgeInfrastructure(builder.Configuration);
    builder.Services.AddNexusBridgeServices();
    builder.Services.AddSingleton<ProtocolAdapterResolver>();

    builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
    builder.Services.AddProblemDetails();

    builder.Services.AddHealthChecks();

    var app = builder.Build();

    app.UseExceptionHandler();
    app.UseNexusBridgeCorrelationId();
    app.UseSerilogRequestLogging();

    if (app.Configuration.GetValue("EnableApiDocs", app.Environment.IsDevelopment()))
    {
        app.UseNexusBridgeScalar();
    }

    app.UseHttpsRedirection();

    app.UseRateLimiter();

    app.UseAuthentication();
    app.UseAuthorization();

    app.MapControllers();
    app.MapHealthChecks("/health");
    app.UseNexusBridgeSoap();

    if (app.Environment.IsDevelopment())
    {
        app.MapPost("/dev/token", (DevTokenRequest? request, IDevTokenService tokenService) =>
        {
            var scopes = request?.Scopes is { Length: > 0 }
                ? request.Scopes
                : [SecurityExtensions.Policies.IntegrationsRead, SecurityExtensions.Policies.IntegrationsWrite];

            var token = tokenService.IssueToken(request?.Subject ?? "dev-user", scopes);
            return Results.Ok(new { access_token = token, token_type = "Bearer" });
        })
        .WithTags("Development")
        .WithSummary("Issues a self-signed JWT for local testing. Development environment only.");
    }

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "NexusBridge.Gateway terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}

// Exposes the top-level statement's generated Program class to WebApplicationFactory<Program> in tests.
public partial class Program;
