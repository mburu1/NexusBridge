using System.ServiceModel;

namespace NexusBridge.Gateway.Endpoints.Soap;

/// <summary>
/// SOAP service contract, hosted via SoapCore, that fronts the same protocol transformation
/// pipeline used by the REST API so legacy SOAP clients can reach downstream services.
/// </summary>
[ServiceContract(Namespace = "https://nexusbridge.local/integrations")]
public interface IIntegrationSoapService
{
    [OperationContract]
    Task<TransformationSoapResponse> TransformAsync(TransformationSoapRequest request);
}
