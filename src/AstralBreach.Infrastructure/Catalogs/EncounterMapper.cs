using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Infrastructure.Catalogs;

/// <summary>
/// Maps encounters.json to the catalog's encounters. The doctrine an encounter names, and the spawn it marks as the
/// doctrine's bearer, are the content validator's to check.
/// </summary>
internal static class EncounterMapper
{
    private const string Section = nameof(IContentDefinitions.Encounters);

    // In place of a spawn stated as null, so the spawns after it keep their indexes; the problem holds it back.
    private static readonly EnemySpawnSpec UnloadedSpawn = new(new UnitDefId(EntryFields.UnloadedName), Col: 0, Row: 0, StartingTier: PromotionTiers.Base, SpawnPulse: 0);

    public static Dictionary<EncounterDefId, EncounterDefinition> Map(ContentLoad load) =>
        load.Entries<EncounterDto>(Section)
            .Select(entry => ToDefinition(entry.Entry, entry.Fields))
            .ToDictionary(encounter => encounter.Id);

    private static EncounterDefinition ToDefinition(EncounterDto encounter, EntryFields fields) => new(
        Id: new EncounterDefId(encounter.Id),
        Name: fields.StatedText(nameof(encounter.Name), encounter.Name),
        Spawns: fields.StatedObjects(nameof(encounter.Spawns), encounter.Spawns, Spawn, UnloadedSpawn),
        Tier: fields.Stated(nameof(encounter.Tier), encounter.Tier),
        ActNumber: fields.Stated(nameof(encounter.ActNumber), encounter.ActNumber),
        DoctrineId: fields.OptionalId(nameof(encounter.DoctrineId), encounter.DoctrineId, id => new DoctrineDefId(id)),
        BoardLayout: encounter.BoardLayout ?? BattlefieldLayout.Standard7x6);

    private static EnemySpawnSpec Spawn(EnemySpawnDto spawn, EntryFields fields) => new(
        UnitDefId: fields.Id(nameof(spawn.UnitDefId), spawn.UnitDefId, id => new UnitDefId(id)),
        Col: fields.Stated(nameof(spawn.Col), spawn.Col),
        Row: fields.Stated(nameof(spawn.Row), spawn.Row),
        SpawnPulse: fields.Stated(nameof(spawn.SpawnPulse), spawn.SpawnPulse),
        IsDoctrineBearer: spawn.IsDoctrineBearer,
        StartingTier: spawn.StartingTier ?? PromotionTiers.Base);

    private sealed class EncounterDto : ContentEntry
    {
        public string? Name { get; init; }
        public List<EnemySpawnDto?>? Spawns { get; init; }
        public EncounterTier? Tier { get; init; }
        public int? ActNumber { get; init; }
        public string? DoctrineId { get; init; }
        public BattlefieldLayout? BoardLayout { get; init; }
    }

    private sealed class EnemySpawnDto : KeyCheckedObject
    {
        public string? UnitDefId { get; init; }
        public int? Col { get; init; }
        public int? Row { get; init; }
        public int? SpawnPulse { get; init; }
        public bool IsDoctrineBearer { get; init; }
        public int? StartingTier { get; init; }
    }
}
