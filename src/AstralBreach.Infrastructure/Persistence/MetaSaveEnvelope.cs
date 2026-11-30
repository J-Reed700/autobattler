using System.Text.Json.Serialization;
using AstralBreach.Domain.Meta;

namespace AstralBreach.Infrastructure.Persistence;

/// <summary>
/// Top-level shape of the meta-progression save file.
/// </summary>
internal sealed class MetaSaveEnvelope
{
    [JsonPropertyName(VersionedSaveFile.SchemaVersionPropertyName)]
    public required int SchemaVersion { get; init; }

    public required MetaProfile Profile { get; init; }
}
