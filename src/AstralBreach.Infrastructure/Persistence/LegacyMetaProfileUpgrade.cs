using System.Text.Json;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Infrastructure.Persistence;

/// <summary>
/// Reads a version 0 meta file: the bare <see cref="MetaProfile"/> that <see cref="JsonMetaRepository"/> wrote
/// before saves were versioned (PascalCase members, no envelope). The upgrade happens in memory; the next save
/// writes the current version.
/// </summary>
internal static class LegacyMetaProfileUpgrade
{
    private static readonly JsonSerializerOptions LegacyOptions = CreateLegacyOptions();

    /// <exception cref="JsonException">The file is not the legacy profile shape.</exception>
    public static MetaSaveEnvelope Upgrade(JsonElement root)
    {
        MetaProfile legacy = root.Deserialize<MetaProfile>(LegacyOptions)
            ?? throw new JsonException("Legacy meta profile is null.");
        return new MetaSaveEnvelope
        {
            SchemaVersion = JsonMetaRepository.CurrentSchemaVersion,
            Profile = FillLegacyGaps(legacy)
        };
    }

    /// <summary>
    /// The old loader accepted null collections, null history entries and null slot maps, dropping the nulls;
    /// accept the same files so no profile the old build could read is lost.
    /// </summary>
    private static MetaProfile FillLegacyGaps(MetaProfile legacy)
    {
        var equipped = new Dictionary<string, IReadOnlyDictionary<string, CosmeticDefId>>(StringComparer.Ordinal);
        foreach ((string commanderKey, IReadOnlyDictionary<string, CosmeticDefId>? slots) in
                 legacy.EquippedCosmeticsByCommander ?? new Dictionary<string, IReadOnlyDictionary<string, CosmeticDefId>>())
        {
            if (slots is not null)
            {
                equipped[commanderKey] = slots;
            }
        }

        return legacy with
        {
            HighestDepthByCommander = legacy.HighestDepthByCommander ?? new Dictionary<string, int>(StringComparer.Ordinal),
            RecentRuns = legacy.RecentRuns?.Where(static entry => entry is not null).ToList() ?? [],
            UnlockedCosmeticIds = legacy.UnlockedCosmeticIds ?? [],
            EquippedCosmeticsByCommander = equipped
        };
    }

    /// <summary>
    /// Matches the old reader (case-insensitive names, nulls tolerated) but keeps required constructor members
    /// strict: the old writer always wrote them, so an unversioned file without them isn't a legacy profile.
    /// </summary>
    private static JsonSerializerOptions CreateLegacyOptions() => new(SaveJsonOptions.Create())
    {
        PropertyNameCaseInsensitive = true,
        RespectNullableAnnotations = false
    };
}
