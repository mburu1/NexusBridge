using System.Text.Json.Nodes;
using System.Xml.Linq;

namespace NexusBridge.Services.Transformation;

/// <summary>
/// Generic, structure-preserving conversion between an XML element tree and a JSON node tree.
/// Attributes become "@name" properties, element text becomes a "#text" property when the element
/// also carries attributes, and repeated child element names become a JSON array.
/// </summary>
internal static class XmlJsonConverter
{
    public static JsonNode? ToJson(XElement element)
    {
        if (!element.HasElements && !element.HasAttributes)
        {
            return JsonValue.Create(element.Value);
        }

        var obj = new JsonObject();

        foreach (var attribute in element.Attributes())
        {
            obj[$"@{attribute.Name.LocalName}"] = attribute.Value;
        }

        if (!element.HasElements)
        {
            obj["#text"] = element.Value;
            return obj;
        }

        foreach (var group in element.Elements().GroupBy(e => e.Name.LocalName))
        {
            var items = group.Select(ToJson).ToArray();
            obj[group.Key] = items.Length == 1 ? items[0] : new JsonArray(items!);
        }

        return obj;
    }

    public static XElement ToXml(string elementName, JsonNode? node)
    {
        var element = new XElement(elementName);

        switch (node)
        {
            case JsonObject jsonObject:
                foreach (var property in jsonObject)
                {
                    AppendProperty(element, property.Key, property.Value);
                }
                break;

            case JsonValue jsonValue:
                element.Value = jsonValue.ToString();
                break;

            case JsonArray:
                throw new NotSupportedException("A top-level JSON array requires a named wrapper object.");
        }

        return element;
    }

    private static void AppendProperty(XElement parent, string key, JsonNode? value)
    {
        if (key.StartsWith('@'))
        {
            parent.SetAttributeValue(key[1..], value?.ToString());
            return;
        }

        if (key == "#text")
        {
            parent.Add(value?.ToString());
            return;
        }

        if (value is JsonArray array)
        {
            foreach (var item in array)
            {
                parent.Add(ToXml(key, item));
            }
            return;
        }

        parent.Add(ToXml(key, value));
    }
}
