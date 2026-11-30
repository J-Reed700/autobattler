using System.Text.Json;
using System.Text.Json.Serialization;

namespace AstralBreach.Infrastructure.Persistence;

/// <summary>
/// The single source of JSON settings for every save file, so run and meta saves can't drift apart.
/// </summary>
public static class SaveJsonOptions
{
    /// <summary>
    /// Builds options with strict reading: missing required members and nulls in non-nullable members
    /// are rejected, so a damaged file is reported as corrupt instead of yielding half-initialised state.
    /// </summary>
    public static JsonSerializerOptions Create() => new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
        Converters =
        {
            new JsonStringEnumConverter(JsonNamingPolicy.CamelCase, allowIntegerValues: false),
            new StronglyTypedIdConverterFactory()
        }
    };
}
