using System.Xml;
using System.Xml.Linq;
using NexusBridge.Core.Exceptions;

namespace NexusBridge.Services.Transformation;

/// <summary>
/// Converts SOAP XML envelopes into the internal JSON representation. Leaf values are always kept as
/// JSON strings rather than inferred numbers/booleans, so a JSON payload transformed back to SOAP via
/// <see cref="JsonToSoapTransformer"/> round-trips byte-for-byte (a naive numeric leading zero, e.g.
/// a postal code of "007", would otherwise be silently corrupted).
/// </summary>
public class SoapToJsonTransformer
{
    public string Transform(string soapXml)
    {
        XDocument document;
        try
        {
            document = XDocument.Parse(soapXml);
        }
        catch (XmlException ex)
        {
            throw new ProtocolTransformationException($"Invalid SOAP XML payload: {ex.Message}");
        }

        if (document.Root is null)
        {
            throw new ProtocolTransformationException("SOAP payload has no root element.");
        }

        var json = XmlJsonConverter.ToJson(document.Root);
        return json?.ToJsonString() ?? "null";
    }
}
