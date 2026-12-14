using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace Silmaril_Client.Helpers;

public class JSONSerialize
{
    // Serialize a generic object using its source-generated TypeInfo
    public static string Serialize<T>(T obj, JsonTypeInfo<T> typeInfo)
    {
        if (obj == null) return string.Empty;
        return JsonSerializer.Serialize(obj, typeInfo);
    }

    // Deserialize a generic object using its source-generated TypeInfo
    public static T? Deserialize<T>(string json, JsonTypeInfo<T> typeInfo)
    {
        if (string.IsNullOrWhiteSpace(json)) return default;
        return JsonSerializer.Deserialize(json, typeInfo);
    }
}