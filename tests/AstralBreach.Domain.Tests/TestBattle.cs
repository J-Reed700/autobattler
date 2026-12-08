using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Battle.Setup;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Statuses;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Tests;

/// <summary>Builds a battle from a <see cref="TestBattleSpec"/>: one grid, deck, bus, rng and set of status handlers.</summary>
internal static class TestBattle
{
    public static BattleAggregate Create(TestBattleSpec spec)
    {
        ArgumentNullException.ThrowIfNull(spec);
        var rng = new DeterministicRng(spec.Seed);
        var bus = new SynchronousDomainEventBus();
        if (spec.Listener is not null)
        {
            bus.RegisterListener(spec.Listener);
        }

        UnitDefinition commander = spec.UnitCatalog[spec.CommanderDefId];
        return new BattleAggregate(
            new BattleServices(new BattlefieldGrid(BattlefieldLayout.Standard7x6), new DeckAggregate(spec.Cards, rng), bus, rng, new EffectExecutor(), StatusHandlers()),
            new BattleSetup(
                spec.Encounter,
                new BattleSector(ActNumber: 1, FloorIndex: 0, BreachDepth: 0, SectorModifier.None),
                new BattleCommander(
                    commander,
                    spec.CommanderStartingHp ?? commander.BaseStats.MaxHp,
                    RunMaxHp: null,
                    spec.CommanderItems ?? []),
                spec.Relics ?? [],
                spec.UnitCatalog,
                spec.AugmentCatalog ?? new Dictionary<AugmentDefId, TriggerDefinition>()));
    }

    private static IReadOnlyList<IStatusEffectHandler> StatusHandlers() =>
    [
        new PlasmaBurnHandler(),
        new RiftBleedHandler(),
        new StasisHandler(),
        new OverloadHandler(),
        new BlightHandler()
    ];
}
