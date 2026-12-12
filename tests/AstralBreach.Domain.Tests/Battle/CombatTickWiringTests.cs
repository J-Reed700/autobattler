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
/// What the combat tick hands the real policies: who the actor is, which units are its allies and enemies, and
/// where its target stands; and what it does with the move a policy decides. Each test runs one tick of a battle and
/// reads where units end up.
/// </summary>
public sealed class CombatTickWiringTests
{
    private static readonly UnitDefId CommanderDef = new("wiring_commander");
    private static readonly UnitDefId EnemyDef = new("wiring_enemy");
    private static readonly UnitDefId AllyDef = new("wiring_ally");
    private static readonly UnitDefId SkirmisherDef = new("wiring_skirmisher");

    private const int EnemyMoveCooldownTicks = 1000;

    [Fact]
    public void ALoneCommanderOutOfRangeStepsTowardItsTarget()
    {
        BattleAggregate battle = ClashPulseBattle(CommanderWith(ability: null), [(6, 2)]);
        HexCoord start = PositionOf(battle, battle.PlayerCommanderId);
        HexCoord enemyPos = PositionOf(battle, EnemyIds(battle)[0]);

        TickOnce(battle);

        HexCoord end = PositionOf(battle, battle.PlayerCommanderId);
        Assert.Equal(1, start.DistanceTo(end));
        Assert.True(end.DistanceTo(enemyPos) < start.DistanceTo(enemyPos));
    }

    [Fact]
    public void ACommanderWithALivingNonBannerAllyHoldsItsHex()
    {
        BattleAggregate battle = ClashPulseBattle(CommanderWith(ability: null), [(6, 2)]);
        Assert.NotNull(battle.TryDeployUnitFromCard(AllyDef, Faction.Player, HexCoord.FromOffset(0, 2), new CardInstanceId(1), DeployedCardLoadouts.Plain));
        HexCoord start = PositionOf(battle, battle.PlayerCommanderId);

        TickOnce(battle);

        Assert.Equal(start, PositionOf(battle, battle.PlayerCommanderId));
    }

    [Fact]
    public void AnAbilityCastLandsOnTheHexOfTheCastersTarget()
    {
        var pullEnemiesToTheTarget = new AbilityDefinition(
            new AbilityDefId("wiring_pull"),
            "Pull",
            "Pulls every enemy one hex toward the target's hex.",
            [TestSteps.PullEnemiesToCenter(damage: 0, distance: 1)]);
        // Both enemies stand beyond the caster's reach, so it targets the further one.
        BattleAggregate battle = ClashPulseBattle(CommanderWith(pullEnemiesToTheTarget), [(6, 3), (4, 3)]);
        List<UnitId> enemies = EnemyIds(battle);
        HexCoord casterPos = PositionOf(battle, battle.PlayerCommanderId);
        HexCoord targetPos = PositionOf(battle, enemies[0]);
        HexCoord bystanderStart = PositionOf(battle, enemies[1]);
        Assert.True(targetPos.DistanceTo(casterPos) > bystanderStart.DistanceTo(casterPos));

        TickOnce(battle);

        HexCoord bystanderEnd = PositionOf(battle, enemies[1]);
        Assert.Equal(targetPos, PositionOf(battle, enemies[0]));
        Assert.True(bystanderEnd.DistanceTo(targetPos) < bystanderStart.DistanceTo(targetPos));
    }

    [Fact]
    public void AUnitAttacksAnEnemyStandingExactlyAtItsRange()
    {
        BattleAggregate battle = ClashPulseBattle(CommanderWith(ability: null), [(3, 3)]);
        RecordingEventListener events = ReadyToAttack(battle);
        HexCoord start = PositionOf(battle, battle.PlayerCommanderId);
        Assert.Equal(3, start.DistanceTo(PositionOf(battle, EnemyIds(battle)[0])));

        TickOnce(battle);

        Assert.Contains(events.Events.OfType<AttackExecutedEvent>(), e => e.AttackerId == battle.PlayerCommanderId);
    }

    [Fact]
    public void AUnitDoesNotAttackAnEnemyOneHexBeyondItsRange()
    {
        BattleAggregate battle = ClashPulseBattle(CommanderWith(ability: null), [(4, 3)]);
        RecordingEventListener events = ReadyToAttack(battle);
        battle.PlayerCommander.StartMoveCooldown(EnemyMoveCooldownTicks);
        Assert.Equal(4, PositionOf(battle, battle.PlayerCommanderId).DistanceTo(PositionOf(battle, EnemyIds(battle)[0])));

        TickOnce(battle);

        Assert.DoesNotContain(events.Events.OfType<AttackExecutedEvent>(), e => e.AttackerId == battle.PlayerCommanderId);
    }

    [Fact]
    public void ASkirmisherWithItsDashReadyThatRetreatsFromAnEnemyBesideItPutsTheDashOnCooldown()
    {
        BattleAggregate battle = ClashPulseBattle(CommanderWith(ability: null), [(2, 1), (6, 1)]);
        Unit skirmisher = DeploySkirmisher(battle, HexCoord.FromOffset(1, 1));
        HexCoord besideIt = PositionOf(battle, EnemyIds(battle)[0]);
        Assert.Equal(1, PositionOf(battle, skirmisher.Id).DistanceTo(besideIt));

        TickOnce(battle);

        Assert.True(PositionOf(battle, skirmisher.Id).DistanceTo(besideIt) > 1);
        Assert.Equal(CombatTickService.SkirmishDashCooldownTicks, skirmisher.SkirmishDashCooldownTicks);
    }

    /// <summary>
    /// A skirmisher whose dash is cooling down cannot retreat from the enemy beside it, and that enemy is in reach, so
    /// it holds its hex to fight rather than walking to the further one; the tick only counts the dash down.
    /// </summary>
    [Fact]
    public void ASkirmisherCoolingDownBesideAnEnemyHoldsToFightItAndKeepsCountingItsDashDown()
    {
        const int DashCooldownTicks = 20;
        BattleAggregate battle = ClashPulseBattle(CommanderWith(ability: null), [(2, 1), (6, 1)]);
        Unit skirmisher = DeploySkirmisher(battle, HexCoord.FromOffset(1, 1));
        skirmisher.StartDashCooldown(DashCooldownTicks);
        HexCoord start = PositionOf(battle, skirmisher.Id);
        Assert.Equal(1, start.DistanceTo(PositionOf(battle, EnemyIds(battle)[0])));
        Assert.True(start.DistanceTo(PositionOf(battle, EnemyIds(battle)[1])) > skirmisher.Stats.Range);

        TickOnce(battle);

        Assert.Equal(start, PositionOf(battle, skirmisher.Id));
        Assert.Equal(DashCooldownTicks - 1, skirmisher.SkirmishDashCooldownTicks);
    }

    /// <summary>A skirmisher whose dash is cooling down steps toward a target out of reach: no retreat, so the tick only counts the dash down.</summary>
    [Fact]
    public void ASkirmisherCoolingDownThatStepsTowardItsTargetKeepsCountingItsDashDown()
    {
        const int DashCooldownTicks = 20;
        BattleAggregate battle = ClashPulseBattle(CommanderWith(ability: null), [(6, 1)]);
        Unit skirmisher = DeploySkirmisher(battle, HexCoord.FromOffset(1, 1));
        skirmisher.StartDashCooldown(DashCooldownTicks);
        HexCoord start = PositionOf(battle, skirmisher.Id);
        Assert.True(start.DistanceTo(PositionOf(battle, EnemyIds(battle)[0])) > skirmisher.Stats.Range);

        TickOnce(battle);

        Assert.Equal(1, start.DistanceTo(PositionOf(battle, skirmisher.Id)));
        Assert.Equal(DashCooldownTicks - 1, skirmisher.SkirmishDashCooldownTicks);
    }

    /// <summary>A ranged skirmisher that targets the furthest enemy, deployed ready to move.</summary>
    private static Unit DeploySkirmisher(BattleAggregate battle, HexCoord at)
    {
        Unit skirmisher = battle.TryDeployUnitFromCard(SkirmisherDef, Faction.Player, at, new CardInstanceId(1), DeployedCardLoadouts.Plain)
            ?? throw new InvalidOperationException($"The skirmisher could not be deployed onto {at}.");
        skirmisher.StartMoveCooldown(0);
        return skirmisher;
    }

    private static RecordingEventListener ReadyToAttack(BattleAggregate battle)
    {
        battle.PlayerCommander.StartAttackCooldown(0.0);
        return RecordingEventListener.AttachTo(battle.EventBus);
    }

    private static UnitDefinition CommanderWith(AbilityDefinition? ability)
    {
        UnitDefinitionBuilder builder = new UnitDefinitionBuilder()
            .Named(CommanderDef, "Commander")
            .OfClass(UnitClass.Commander)
            .Moving(MovementArchetype.Skirmisher)
            .WithRange(3)
            .Targeting(TargetingPriority.Furthest)
            .WithMaxMana(ability is null ? 0 : 100)
            .WithManaRegen(ability is null ? 0.0 : 100000.0);
        if (ability is not null)
        {
            builder.WithAbility(ability);
        }

        return builder.Build();
    }

    /// <summary>A battle in its clash pulse whose enemies cannot move, so only the commander's side acts.</summary>
    private static BattleAggregate ClashPulseBattle(UnitDefinition commander, IReadOnlyList<(int Col, int Row)> enemies)
    {
        var rng = new DeterministicRng(7UL);
        var units = new Dictionary<UnitDefId, UnitDefinition>
        {
            [CommanderDef] = commander,
            [EnemyDef] = new UnitDefinitionBuilder().Named(EnemyDef, "Enemy").WithMaxMana(0).Build(),
            [AllyDef] = new UnitDefinitionBuilder().Named(AllyDef, "Ally").WithMaxMana(0).Build(),
            [SkirmisherDef] = new UnitDefinitionBuilder()
                .Named(SkirmisherDef, "Skirmisher")
                .Moving(MovementArchetype.Skirmisher)
                .WithRange(3)
                .Targeting(TargetingPriority.Furthest)
                .WithMaxMana(0)
                .Build()
        };
        var encounter = new EncounterDefinition(
            new EncounterDefId("enc_wiring"),
            "Wiring Encounter",
            enemies.Select(e => new EnemySpawnSpec(EnemyDef, e.Col, e.Row, StartingTier: PromotionTiers.Base)).ToList(),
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
        battle.PlayerCommander.StartMoveCooldown(0);
        foreach (Unit enemy in battle.GetAliveUnits(Faction.Enemy))
        {
            enemy.StartMoveCooldown(EnemyMoveCooldownTicks);
        }

        return battle;
    }

    private static void TickOnce(BattleAggregate battle) =>
        new CombatTickService(new TargetingPolicyResolver(), new MovementPolicyResolver(new AStarHexPathfinder()), new EffectExecutor())
            .StepTick(battle);

    private static List<UnitId> EnemyIds(BattleAggregate battle) =>
        battle.GetAliveUnits(Faction.Enemy).Select(u => u.Id).OrderBy(id => id).ToList();

    private static HexCoord PositionOf(BattleAggregate battle, UnitId id) => battle.Grid.GetUnitPosition(id)!.Value;
}
