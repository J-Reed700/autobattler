using System.Text.Json.Serialization;
using AstralBreach.Infrastructure.Persistence.RunSaves;

namespace AstralBreach.Infrastructure.Persistence;

/// <summary>
/// Top-level shape of the run save file.
/// </summary>
internal sealed class RunSaveEnvelope
{
    [JsonPropertyName(VersionedSaveFile.SchemaVersionPropertyName)]
    public required int SchemaVersion { get; init; }

    public required RunDto Run { get; init; }

    public required ActMapDto Map { get; init; }
}
