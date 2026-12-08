using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Battle.Setup;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>Battles of a test commander against one test enemy, built from hand-made definitions instead of game data.</summary>
internal static class TestBattles
{
    private static readonly UnitDefId CommanderId = new("unit_test_commander");
    private static readonly UnitDefId EnemyId = new("unit_test_enemy");

    /// <summary>
    /// A battle at <paramref name="breachDepth"/> against one enemy of an encounter of <paramref name="tier"/>, with
    /// <paramref name="deck"/> to draw from and the commander at <paramref name="commanderStartingHp"/>.
    /// </summary>
    public static BattleAggregate AgainstOneEnemy(EncounterTier tier, IEnumerable<CardInstance> deck, int breachDepth, int commanderStartingHp = 100)
    {
        var rng = new DeterministicRng(7UL);
        var units = new Dictionary<UnitDefId, UnitDefinition>
        {
            [CommanderId] = Definition(CommanderId, UnitClass.Commander),
            [EnemyId] = Definition(EnemyId, UnitClass.Champion)
        };
        var encounter = new EncounterDefinition(
            new EncounterDefId("enc_test"),
            "Test Encounter",
            [new EnemySpawnSpec(EnemyId, 5, 2, StartingTier: PromotionTiers.Base)],
            BattlefieldLayout.Standard7x6,
            tier);

        return new BattleAggregate(
            new BattleServices(new BattlefieldGrid(BattlefieldLayout.Standard7x6), new DeckAggregate(deck, rng), new SynchronousDomainEventBus(), rng, new EffectExecutor(), []),
            new BattleSetup(
                encounter,
                new BattleSector(ActNumber: 1, FloorIndex: 0, breachDepth, SectorModifier.None),
                new BattleCommander(units[CommanderId], commanderStartingHp, RunMaxHp: null, Items: []),
                Relics: [],
                units,
                new Dictionary<AugmentDefId, TriggerDefinition>()));
    }

    private static UnitDefinition Definition(UnitDefId id, UnitClass unitClass) =>
        new(
            id,
            id.Value,
            new UnitProfile(unitClass, MovementArchetype.Vanguard, TargetingPriority.Nearest, Traits: [], Footprint: UnitFootprint.Single),
            new UnitStats(
                MaxHp: 100,
                Offense: new UnitOffense(Attack: 10, Flux: 10, Haste: 1.0, CritChance: 0.0, CritMultiplier: 1.5),
                Armor: 0,
                Mana: new UnitMana(Max: 100, Regen: 5.0),
                Leech: 0.0,
                Range: 1,
                MoveTicks: 10),
            Reforming: false,
            new UnitKit(InnateTriggers: []));
}
