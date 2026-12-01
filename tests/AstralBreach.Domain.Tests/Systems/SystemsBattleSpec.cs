using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Systems;

/// <summary>What a Systems test changes about its battle; everything left unset takes the shared default.</summary>
internal sealed record SystemsBattleSpec
{
    public IEnumerable<CardInstance>? Cards { get; init; }
    public EncounterDefinition? Encounter { get; init; }
    public IReadOnlyDictionary<UnitDefId, UnitDefinition>? UnitCatalog { get; init; }
    public IReadOnlyDictionary<AugmentDefId, TriggerDefinition>? AugmentCatalog { get; init; }
    public IReadOnlyList<RelicDefinition>? Relics { get; init; }
    public int? CommanderStartingHp { get; init; }
    public IReadOnlyList<ItemDefinition>? CommanderItems { get; init; }
    public ulong Seed { get; init; } = 1001UL;
}
