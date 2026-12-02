using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AstralBreach.Infrastructure.Persistence;

/// <summary>
/// Writes a string-backed strongly typed ID as a bare JSON string. Created by <see cref="StronglyTypedIdConverterFactory"/>.
/// </summary>
internal sealed class StringIdConverter<T>(ConstructorInfo constructor, PropertyInfo valueProperty) : JsonConverter<T>
    where T : struct
{
    public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.String)
        {
            throw new JsonException($"Expected a string for {typeof(T).Name}.");
        }

        string value = reader.GetString()
            ?? throw new JsonException($"Unexpected null string for {typeof(T).Name}.");
        return IdConstruction.Invoke<T>(constructor, value);
    }

    public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);
        string text = (string?)valueProperty.GetValue(value)
            ?? throw new JsonException($"{typeof(T).Name} has a null value and cannot be saved.");
        writer.WriteStringValue(text);
    }
}
