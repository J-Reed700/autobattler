using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Infrastructure.Persistence;

/// <summary>
/// Serializes every strongly typed ID in <c>AstralBreach.Domain.Primitives</c> as its plain JSON value.
/// IDs are recognised by shape (a struct named <c>*Id</c> wrapping one <c>int</c> or <c>string</c> as <c>Value</c>)
/// rather than by a hand-written list, so a newly added ID type cannot be forgotten.
/// </summary>
public sealed class StronglyTypedIdConverterFactory : JsonConverterFactory
{
    private const string IdTypeNameSuffix = "Id";
    private const string ValuePropertyName = "Value";

    private static readonly string? IdNamespace = typeof(UnitId).Namespace;

    public override bool CanConvert(Type typeToConvert)
    {
        ArgumentNullException.ThrowIfNull(typeToConvert);
        return TryGetIdShape(typeToConvert, out _, out _);
    }

    public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(typeToConvert);
        if (!TryGetIdShape(typeToConvert, out ConstructorInfo? constructor, out PropertyInfo? valueProperty))
        {
            throw new NotSupportedException($"{typeToConvert.Name} is not a strongly typed ID.");
        }

        Type converterType = valueProperty.PropertyType == typeof(int)
            ? typeof(IntIdConverter<>).MakeGenericType(typeToConvert)
            : typeof(StringIdConverter<>).MakeGenericType(typeToConvert);
        return (JsonConverter)Activator.CreateInstance(converterType, constructor, valueProperty)!;
    }

    private static bool TryGetIdShape(
        Type type,
        [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out ConstructorInfo? constructor,
        [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out PropertyInfo? valueProperty)
    {
        constructor = null;
        valueProperty = null;
        if (!type.IsValueType || type.IsEnum || type.Namespace != IdNamespace ||
            !type.Name.EndsWith(IdTypeNameSuffix, StringComparison.Ordinal))
        {
            return false;
        }

        valueProperty = type.GetProperty(ValuePropertyName, BindingFlags.Public | BindingFlags.Instance);
        if (valueProperty is null || (valueProperty.PropertyType != typeof(int) && valueProperty.PropertyType != typeof(string)))
        {
            return false;
        }

        constructor = type.GetConstructor([valueProperty.PropertyType]);
        return constructor is not null;
    }
}
