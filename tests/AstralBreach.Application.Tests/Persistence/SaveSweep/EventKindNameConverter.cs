using System.Text.Json;
using System.Text.Json.Serialization;
using AstralBreach.Domain.Content;

namespace AstralBreach.Application.Tests.Persistence.SaveSweep;

/// <summary>Writes a kind of event as its name, so a snapshot that holds content definitions can be compared as text; it is never read back.</summary>
internal sealed class EventKindNameConverter : JsonConverter<DomainEventKind>
{
    public override DomainEventKind Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        throw new NotSupportedException("The comparison only writes snapshots.");

    public override void Write(Utf8JsonWriter writer, DomainEventKind value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.Name);
}
