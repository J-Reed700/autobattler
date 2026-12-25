using System.Collections.Frozen;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AstralBreach.Infrastructure;

/// <summary>
/// Serializes one enum type strictly by exact ordinal single-token name, using the supplied naming policy
/// (or declared PascalCase names when null). Rejects integers, comma-combined flags, wrong casing, whitespace,
/// and undefined enum values with <see cref="JsonException"/>.
/// </summary>
internal sealed class StrictEnumConverter<TEnum> : JsonConverter<TEnum>
    where TEnum : struct, Enum
{
    private readonly FrozenDictionary<string, TEnum> _byName;
    private readonly FrozenDictionary<TEnum, string> _byValue;

    public StrictEnumConverter(JsonNamingPolicy? namingPolicy)
    {
        var byName = new Dictionary<string, TEnum>(StringComparer.Ordinal);
        var byValue = new Dictionary<TEnum, string>();
        foreach (TEnum value in Enum.GetValues<TEnum>())
        {
            string declared = Enum.GetName(value)
                ?? throw new InvalidOperationException($"Enum {typeof(TEnum).Name} value {value} has no name.");
            string jsonName = namingPolicy is null ? declared : namingPolicy.ConvertName(declared);
            byName.Add(jsonName, value);
            byValue.Add(value, jsonName);
        }

        _byName = byName.ToFrozenDictionary(StringComparer.Ordinal);
        _byValue = byValue.ToFrozenDictionary();
    }

    public override TEnum Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.String)
        {
            throw new JsonException($"Expected a JSON string for {typeof(TEnum).Name}, got {reader.TokenType}.");
        }

        string text = reader.GetString()
            ?? throw new JsonException($"Unexpected null string for {typeof(TEnum).Name}.");
        if (!_byName.TryGetValue(text, out TEnum value))
        {
            throw new JsonException($"'{text}' is not a valid {typeof(TEnum).Name} name.");
        }

        return value;
    }

    public override void Write(Utf8JsonWriter writer, TEnum value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);
        if (!_byValue.TryGetValue(value, out string? name))
        {
            throw new JsonException($"Value {value} is not a defined {typeof(TEnum).Name}.");
        }

        writer.WriteStringValue(name);
    }
}
