using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace NexusBridge.Gateway.Extensions;

/// <summary>
/// Adds an HTTP Bearer (JWT) security scheme to the generated OpenAPI document so Scalar renders an
/// "Authorize" control. <c>[Authorize]</c> attributes alone don't surface in the OpenAPI spec — this
/// is the piece that was missing.
/// </summary>
public class BearerSecuritySchemeTransformer : IOpenApiDocumentTransformer
{
    private const string SchemeId = "Bearer";

    public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
    {
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();

        document.Components.SecuritySchemes[SchemeId] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            Description = "Paste a JWT bearer token. In Development, get one from POST /dev/token."
        };

        document.Security ??= [];
        document.Security.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference(SchemeId, document)] = []
        });

        return Task.CompletedTask;
    }
}
