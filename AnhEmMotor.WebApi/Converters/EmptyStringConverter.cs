using System.Text.Json;
using System.Text.Json.Serialization;

namespace WebAPI.Converters;

public class EmptyStringConverter : JsonConverter<string>
{
    public override string Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String)
        {
            return reader.GetString() ?? string.Empty;
        }
        if (reader.TokenType == JsonTokenType.Number)
        {
            if (reader.TryGetInt64(out long longValue))
                return longValue.ToString();
            if (reader.TryGetDouble(out double doubleValue))
                return doubleValue.ToString();
        }
        if (reader.TokenType == JsonTokenType.True)
            return "true";
        if (reader.TokenType == JsonTokenType.False)
            return "false";
        if (reader.TokenType == JsonTokenType.Null)
            return string.Empty;
        return string.Empty;
    }

    public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value ?? string.Empty);
    }

    public override void WriteAsPropertyName(Utf8JsonWriter writer, string value, JsonSerializerOptions options)
    {
        writer.WritePropertyName(value ?? string.Empty);
    }

    public override string ReadAsPropertyName(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        return reader.GetString() ?? string.Empty;
    }
}
