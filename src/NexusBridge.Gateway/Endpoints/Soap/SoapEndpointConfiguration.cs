using SoapCore;

namespace NexusBridge.Gateway.Endpoints.Soap;

/// <summary>
/// Registers the SoapCore endpoint that exposes <see cref="IIntegrationSoapService"/> alongside the REST API.
/// </summary>
public static class SoapEndpointConfiguration
{
    public const string EndpointPath = "/soap/integrations";

    public static IServiceCollection AddNexusBridgeSoap(this IServiceCollection services)
    {
        services.AddSoapCore();
        services.AddScoped<IIntegrationSoapService, IntegrationSoapService>();
        return services;
    }

    public static WebApplication UseNexusBridgeSoap(this WebApplication app)
    {
        ((IApplicationBuilder)app).UseSoapEndpoint<IIntegrationSoapService>(
            EndpointPath,
            new SoapEncoderOptions(),
            SoapSerializer.DataContractSerializer);

        return app;
    }
}
