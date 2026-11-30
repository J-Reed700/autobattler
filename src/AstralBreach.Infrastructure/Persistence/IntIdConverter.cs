using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AstralBreach.Infrastructure.Persistence;

/// <summary>
/// Writes an integer-backed strongly typed ID as a bare JSON number. Created by <see cref="StronglyTypedIdConverterFactory"/>.
/// </summary>
internal sealed class IntIdConverter<T>(ConstructorInfo constructor, PropertyInfo valueProperty) : JsonConverter<T>
    where T : struct
{
    public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.Number || !reader.TryGetInt32(out int value))
        {
            throw new JsonException($"Expected an integer for {typeof(T).Name}.");
        }

        return IdConstruction.Invoke<T>(constructor, value);
    }

    public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);
        writer.WriteNumberValue((int)valueProperty.GetValue(value)!);
    }
}
