using System.Text.Json;

namespace AstralBreach.Infrastructure;

/// <summary>
/// Parameterless camelCase variant of <see cref="StrictEnumConverterFactory"/> for property-level
/// <see cref="System.Text.Json.Serialization.JsonConverterAttribute"/> usage where a content key is camelCase.
/// </summary>
internal sealed class StrictCamelCaseEnumConverterFactory() : StrictEnumConverterFactory(JsonNamingPolicy.CamelCase);
