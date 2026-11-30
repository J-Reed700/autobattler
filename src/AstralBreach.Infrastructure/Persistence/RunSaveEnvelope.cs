using System.Text.Json.Serialization;
using AstralBreach.Domain.Run;

namespace AstralBreach.Infrastructure.Persistence;

/// <summary>
/// Top-level shape of the run save file.
/// </summary>
internal sealed class RunSaveEnvelope
{
    [JsonPropertyName(VersionedSaveFile.SchemaVersionPropertyName)]
    public required int SchemaVersion { get; init; }

    /// <summary>
    /// Still the Domain memento; the planned run-aggregate restructuring replaces it with a DTO and bumps the version.
    /// </summary>
    public required RunMemento Run { get; init; }

    public required ActMapDto Map { get; init; }
}
