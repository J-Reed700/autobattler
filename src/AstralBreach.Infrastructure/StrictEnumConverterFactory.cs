using System.Text.Json;
using System.Text.Json.Serialization;

namespace AstralBreach.Infrastructure;

/// <summary>
/// Creates <see cref="StrictEnumConverter{TEnum}"/> instances for every enum type using the configured naming policy
/// (or declared PascalCase names when null).
/// </summary>
internal class StrictEnumConverterFactory(JsonNamingPolicy? namingPolicy) : JsonConverterFactory
{
    public override bool CanConvert(Type typeToConvert)
    {
        ArgumentNullException.ThrowIfNull(typeToConvert);
        return typeToConvert.IsEnum;
    }

    public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(typeToConvert);
        if (!typeToConvert.IsEnum)
        {
            throw new NotSupportedException($"{typeToConvert.Name} is not an enum.");
        }

        Type converterType = typeof(StrictEnumConverter<>).MakeGenericType(typeToConvert);
        return (JsonConverter)Activator.CreateInstance(converterType, [namingPolicy])!;
    }
}
