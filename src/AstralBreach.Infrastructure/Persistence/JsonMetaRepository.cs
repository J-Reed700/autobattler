using AstralBreach.Application.Ports;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Infrastructure.Persistence;

/// <summary>
/// JSON file adapter for <see cref="IMetaRepository"/>. Writes a versioned envelope holding the meta profile.
/// </summary>
public sealed class JsonMetaRepository : IMetaRepository
{
    /// <summary>
    /// Bump whenever the envelope or the serialized profile changes shape. Unversioned (version 0) files are
    /// upgraded by <see cref="LegacyMetaProfileUpgrade"/>; any other version is reported as Incompatible.
    /// </summary>
    public const int CurrentSchemaVersion = 1;

    private readonly VersionedSaveFile _file;

    public JsonMetaRepository(string metaFilePath)
    {
        _file = new VersionedSaveFile(metaFilePath, CurrentSchemaVersion);
    }

    public SaveLoadResult<MetaProfile> Load()
    {
        SaveLoadResult<MetaSaveEnvelope> read = _file.Read(LegacyMetaProfileUpgrade.Upgrade);
        if (!read.IsLoaded)
        {
            return read.AsFailure<MetaProfile>();
        }

        try
        {
            return SaveLoadResult.Loaded(RestoreComparers(read.Value.Profile));
        }
        catch (InvalidDataException ex)
        {
            return SaveLoadResult.Unusable<MetaProfile>(SaveLoadStatus.Corrupt, ex.Message);
        }
    }

    public void Save(MetaProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        _file.Write(new MetaSaveEnvelope { SchemaVersion = CurrentSchemaVersion, Profile = profile });
    }

    public void PreserveUnreadableSave() => _file.MoveAside();

    /// <summary>
    /// JSON dictionaries deserialize with the default comparer; restore the comparers <see cref="MetaProfile.Empty"/>
    /// uses so lookups behave the same before and after a reload (cosmetic slots are case-insensitive).
    /// The serializer's null checks stop at members, so null collection elements are rejected here.
    /// </summary>
    /// <exception cref="InvalidDataException">The profile contains a null collection element.</exception>
    private static MetaProfile RestoreComparers(MetaProfile loaded)
    {
        if (loaded.RecentRuns.Any(static entry => entry is null))
        {
            throw new InvalidDataException("Meta profile contains a null run history entry.");
        }

        var equippedByCommander = new Dictionary<string, IReadOnlyDictionary<string, CosmeticDefId>>(StringComparer.Ordinal);
        foreach ((string commanderKey, IReadOnlyDictionary<string, CosmeticDefId>? slotMap) in loaded.SafeEquippedCosmeticsByCommander)
        {
            equippedByCommander[commanderKey] = slotMap is null
                ? throw new InvalidDataException($"Meta profile has null cosmetic slots for '{commanderKey}'.")
                : new Dictionary<string, CosmeticDefId>(slotMap, StringComparer.OrdinalIgnoreCase);
        }

        return loaded with
        {
            HighestDepthByCommander = new Dictionary<string, int>(loaded.HighestDepthByCommander, StringComparer.Ordinal),
            UnlockedCosmeticIds = loaded.SafeUnlockedCosmeticIds,
            EquippedCosmeticsByCommander = equippedByCommander
        };
    }
}
