using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Battle.Setup;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;
using AstralBreach.Domain.Tests.Combat;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>
/// A unit whose target stands beyond its reach, and that does not move this tick, strikes the nearest enemy it can
/// reach instead of standing idle.
/// </summary>
public sealed class AttackFallbackTests
{
    private static readonly UnitDefId CommanderDef = new("fallback_commander");
    private static readonly UnitDefId HunterDef = new("fallback_hunter");
    private static readonly UnitDefId GuardDef = new("fallback_guard");

    private const int HunterReach = 3;
    private const int HeldInPlaceTicks = 1000;

    /// <summary>
    /// The hunter hunts the commander, five hexes away and beyond its reach; of the two guards it can reach it strikes
    /// the one two hexes away, not the one at three.
    /// </summary>
    [Fact]
    public void AHunterHeldInPlaceStrikesTheNearestEnemyInReachWhileItsTargetIsBeyondIt()
    {
        BattleAggregate battle = ClashPulseBattle(hunterAt: (4, 1));
        Unit farGuard = DeployGuard(battle, HexCoord.FromOffset(1, 1));
        Unit nearGuard = DeployGuard(battle, HexCoord.FromOffset(2, 1));
        Unit hunter = battle.GetAliveUnits(Faction.Enemy).Single();
        foreach (Unit unit in battle.GetAliveUnits())
        {
            unit.StartMoveCooldown(HeldInPlaceTicks);
        }

        hunter.StartAttackCooldown(0.0);
        HexCoord hunterPos = PositionOf(battle, hunter.Id);
        Assert.Equal(5, hunterPos.DistanceTo(PositionOf(battle, battle.PlayerCommanderId)));
        Assert.Equal(HunterReach, hunterPos.DistanceTo(PositionOf(battle, farGuard.Id)));
        Assert.Equal(2, hunterPos.DistanceTo(PositionOf(battle, nearGuard.Id)));
        RecordingEventListener events = RecordingEventListener.AttachTo(battle.EventBus);

        new CombatTickService(new TargetingPolicyResolver(), new MovementPolicyResolver(new AStarHexPathfinder()), new EffectExecutor())
            .StepTick(battle);

        AttackExecutedEvent attack = Assert.Single(events.Events.OfType<AttackExecutedEvent>(), e => e.AttackerId == hunter.Id);
        Assert.Equal(nearGuard.Id, attack.TargetId);
    }

    private static Unit DeployGuard(BattleAggregate battle, HexCoord at) =>
        battle.TryDeployUnitFromCard(GuardDef, Faction.Player, at, new CardInstanceId(1), DeployedCardLoadouts.Plain)
        ?? throw new InvalidOperationException($"The guard could not be deployed onto {at}.");

    /// <summary>A battle in its clash pulse with one enemy, a Commander Hunter, that casts nothing.</summary>
    private static BattleAggregate ClashPulseBattle((int Col, int Row) hunterAt)
    {
        var rng = new DeterministicRng(7UL);
        UnitDefinition commander = new UnitDefinitionBuilder().Named(CommanderDef, "Commander").OfClass(UnitClass.Commander).WithMaxMana(0).Build();
        var units = new Dictionary<UnitDefId, UnitDefinition>
        {
            [CommanderDef] = commander,
            [HunterDef] = new UnitDefinitionBuilder()
                .Named(HunterDef, "Hunter")
                .Targeting(TargetingPriority.CommanderHunter)
                .WithRange(HunterReach)
                .WithMaxMana(0)
                .Build(),
            [GuardDef] = new UnitDefinitionBuilder().Named(GuardDef, "Guard").WithMaxMana(0).Build()
        };
        var encounter = new EncounterDefinition(
            new EncounterDefId("enc_fallback"),
            "Fallback Encounter",
            [new EnemySpawnSpec(HunterDef, hunterAt.Col, hunterAt.Row, StartingTier: PromotionTiers.Base)],
            BattlefieldLayout.Standard7x6,
            EncounterTier.Skirmish);
        var battle = new BattleAggregate(
            new BattleServices(new BattlefieldGrid(BattlefieldLayout.Standard7x6), new DeckAggregate([], rng), new SynchronousDomainEventBus(), rng, new EffectExecutor(), []),
            new BattleSetup(
                encounter,
                new BattleSector(ActNumber: 1, FloorIndex: 0, BreachDepth: 0, SectorModifier.None),
                new BattleCommander(commander, StartingHp: 100, RunMaxHp: null, Items: []),
                Relics: [],
                units,
                new Dictionary<AugmentDefId, TriggerDefinition>()));

        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        return battle;
    }

    private static HexCoord PositionOf(BattleAggregate battle, UnitId id) => battle.Grid.GetUnitPosition(id)!.Value;
}
