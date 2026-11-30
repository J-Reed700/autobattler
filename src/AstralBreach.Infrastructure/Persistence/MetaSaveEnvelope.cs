using System.Text.Json.Serialization;
using AstralBreach.Infrastructure.Persistence.MetaSaves;

namespace AstralBreach.Infrastructure.Persistence;

/// <summary>
/// Top-level shape of the meta-progression save file.
/// </summary>
internal sealed class MetaSaveEnvelope
{
    [JsonPropertyName(VersionedSaveFile.SchemaVersionPropertyName)]
    public required int SchemaVersion { get; init; }

    public required MetaProfileDto Profile { get; init; }
}
