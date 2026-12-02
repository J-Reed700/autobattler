using System.Text.Json;
using System.Text.Json.Serialization;

namespace AstralBreach.Infrastructure.Catalogs.Effects;

/// <summary>
/// Reads an effect list as it is written, repeated keys included. The content files refuse a repeated key, and
/// the serializer would apply that inside the list too, stopping the whole load at the first repeat. This converter
/// is put only on the effect list properties, whose JSON <see cref="EffectJsonReader"/> reads field by field and
/// reports a repeat as a problem at its field.
/// </summary>
internal sealed class EffectJsonConverter : JsonConverter<JsonElement>
{
    public override JsonElement Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        JsonElement.ParseValue(ref reader);

    public override void Write(Utf8JsonWriter writer, JsonElement value, JsonSerializerOptions options) =>
        value.WriteTo(writer);
}
