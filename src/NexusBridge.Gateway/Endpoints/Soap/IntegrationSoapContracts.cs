using System.Runtime.Serialization;

namespace NexusBridge.Gateway.Endpoints.Soap;

/// <summary>
/// SOAP request envelope for a protocol transformation.
/// </summary>
[DataContract(Namespace = "https://nexusbridge.local/integrations")]
public class TransformationSoapRequest
{
    [DataMember]
    public string Payload { get; set; } = string.Empty;
}

/// <summary>
/// SOAP response envelope for a protocol transformation.
/// </summary>
[DataContract(Namespace = "https://nexusbridge.local/integrations")]
public class TransformationSoapResponse
{
    [DataMember]
    public bool Success { get; set; }

    [DataMember]
    public string? Payload { get; set; }

    [DataMember]
    public string? Error { get; set; }
}
