using System.Text.Json;
using System.Text.Json.Nodes;
using System.Xml.Linq;
using NexusBridge.Core.Exceptions;

namespace NexusBridge.Services.Transformation;

/// <summary>
/// Converts the internal JSON representation into a SOAP XML envelope.
/// </summary>
public class JsonToSoapTransformer
{
    private const string DefaultRootElementName = "Envelope";

    public string Transform(string json)
    {
        JsonNode? node;
        try
        {
            node = JsonNode.Parse(json);
        }
        catch (JsonException ex)
        {
            throw new ProtocolTransformationException($"Invalid JSON payload: {ex.Message}");
        }

        var element = XmlJsonConverter.ToXml(DefaultRootElementName, node);
        return element.ToString(SaveOptions.DisableFormatting);
    }
}
