using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Setup;

/// <summary>
/// The content a battle is built from: the encounter it stages, the sector it is fought in, the player's commander
/// and relics, the unit and augment catalogs its rules look ids up in, and the doctrine the encounter names.
/// </summary>
public sealed record BattleSetup(
    EncounterDefinition Encounter,
    BattleSector Sector,
    BattleCommander Commander,
    IReadOnlyList<RelicDefinition> Relics,
    IReadOnlyDictionary<UnitDefId, UnitDefinition> UnitCatalog,
    IReadOnlyDictionary<AugmentDefId, TriggerDefinition> AugmentCatalog,
    DoctrineDefinition? Doctrine = null)
{
    public EncounterDefinition Encounter { get; } = Encounter ?? throw new ArgumentNullException(nameof(Encounter));

    public BattleSector Sector { get; } = Sector ?? throw new ArgumentNullException(nameof(Sector));

    public BattleCommander Commander { get; } = Commander ?? throw new ArgumentNullException(nameof(Commander));

    public IReadOnlyList<RelicDefinition> Relics { get; } = Relics ?? throw new ArgumentNullException(nameof(Relics));

    public IReadOnlyDictionary<UnitDefId, UnitDefinition> UnitCatalog { get; } =
        UnitCatalog ?? throw new ArgumentNullException(nameof(UnitCatalog));

    public IReadOnlyDictionary<AugmentDefId, TriggerDefinition> AugmentCatalog { get; } =
        AugmentCatalog ?? throw new ArgumentNullException(nameof(AugmentCatalog));

    /// <summary>The doctrine the encounter names, null when it names none: the setup holds no other.</summary>
    public DoctrineDefinition? Doctrine { get; } = Doctrine?.Id == Encounter?.DoctrineId
        ? Doctrine
        : throw new ArgumentException(
            $"Doctrine '{Doctrine?.Id}' is not the one encounter '{Encounter?.Id}' names, '{Encounter?.DoctrineId}'.", nameof(Doctrine));

    /// <summary>Whether the encounter is an elite or boss fight, which the sector scales harder.</summary>
    public bool IsEliteOrBossEncounter =>
        Encounter.IsBossEncounter || Encounter.Tier is EncounterTier.Elite or EncounterTier.Boss;
}
