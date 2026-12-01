using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests;

/// <summary>What a test says about its battle. <see cref="TestBattle.Create"/> wires everything else the same way.</summary>
internal sealed record TestBattleSpec
{
    public required IReadOnlyDictionary<UnitDefId, UnitDefinition> UnitCatalog { get; init; }
    public required UnitDefId CommanderDefId { get; init; }
    public required EncounterDefinition Encounter { get; init; }
    public required IEnumerable<CardInstance> Cards { get; init; }
    public IReadOnlyDictionary<AugmentDefId, TriggerDefinition>? AugmentCatalog { get; init; }
    public IReadOnlyList<RelicDefinition>? Relics { get; init; }

    /// <summary>The commander's starting health; the commander's maximum when unset.</summary>
    public int? CommanderStartingHp { get; init; }
    public IReadOnlyList<ItemDefinition>? CommanderItems { get; init; }
    public ulong Seed { get; init; } = 1001UL;

    /// <summary>Registered before the battle is built, so construction-time events are heard too.</summary>
    public IDomainEventListener? Listener { get; init; }
}
