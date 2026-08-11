using Scalar.AspNetCore;

namespace NexusBridge.Gateway.Extensions;

/// <summary>
/// Registers the Scalar interactive API reference over the generated OpenAPI document, replacing Swagger UI.
/// </summary>
public static class ScalarExtensions
{
    public static WebApplication UseNexusBridgeScalar(this WebApplication app)
    {
        app.MapOpenApi();

        app.MapScalarApiReference("/scalar", options =>
        {
            options.Title = "NexusBridge Enterprise Integration Hub";
            options.Theme = ScalarTheme.Purple;
        });

        return app;
    }
}
