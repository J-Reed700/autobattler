using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Battle.Movement;
using AstralBreach.Domain.Battle.Setup;
using AstralBreach.Domain.Combat;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Abilities.Execution;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Content.Effects.Amounts;
using AstralBreach.Domain.Content.Effects.Targeting;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Tests.Combat;

public sealed class MultiHexCombatTests
{
    private static readonly UnitDefId CommanderDefId = new("test_cmd");
    private static readonly UnitDefId StrikerDefId = new("test_striker");
    private static readonly UnitDefId BossDefId = new("test_colossal_boss");

    [Fact]
    public void MeleeAttackerHitsColossalBossFromAnySurroundingHexOn9x7Board()
    {
        HexCoord bossAnchor = HexCoord.FromOffset(6, 3);
        BattleAggregate battle = BuildColossalBattle(bossAnchor);
        Unit boss = battle.GetAliveUnits(Faction.Enemy).Single();
        HexCoord farSurround = battle.Grid.NeighborsOf(boss.Id).OrderByDescending(h => h.DistanceTo(bossAnchor)).First();
        Assert.True(farSurround.DistanceTo(bossAnchor) >= 2);

        Unit striker = DeployPlayerUnit(battle, StrikerDefId, farSurround);
        int hpBefore = boss.CurrentHp;

        var ticks = new CombatTickService(new TargetingPolicyResolver(), new MovementPolicyResolver(new AStarHexPathfinder()), new EffectExecutor());
        battle.BeginClashPulse(20);
        for (int i = 0; i < 15; i++)
        {
            ticks.StepTick(battle);
        }

        Assert.Equal(farSurround, battle.Grid.GetUnitPosition(striker.Id));
        Assert.True(boss.CurrentHp < hpBefore);
    }

    [Fact]
    public void AoeSelectorsHitColossalBossAtMostOncePerEffect()
    {
        HexCoord bossAnchor = HexCoord.FromOffset(6, 3);
        BattleAggregate battle = BuildColossalBattle(bossAnchor);
        Unit boss = battle.GetAliveUnits(Faction.Enemy).Single();
        // Hex touching two footprint hexes of the boss: (0,1) relative to anchor touches both (0,0) and (1,0).
        HexCoord dualTouchHex = bossAnchor.Add(new(0, 1));
        Unit caster = DeployPlayerUnit(battle, StrikerDefId, dualTouchHex);
        var executor = new EffectExecutor();
        var ctx = new EffectContext(battle, caster, Faction.Player, boss, bossAnchor.Add(new(1, -1)), dualTouchHex, 0);

        RunDamageStep(executor, ctx, new WithinRadiusSelector(TargetSide.Enemies, new HexPoint([HexAnchor.TargetHex], null), Radius: 3), 25);
        Assert.Equal(boss.Stats.MaxHp - 25, boss.CurrentHp);

        RunDamageStep(executor, ctx, new AdjacentSelector(TargetSide.Enemies, new HexPoint([HexAnchor.SourceHex], null)), 25);
        Assert.Equal(boss.Stats.MaxHp - 50, boss.CurrentHp);

        // Line from west of anchor across (0,0) and (1,0) hits boss once.
        HexCoord westStart = bossAnchor.Add(new(-1, 0));
        var lineCtx = new EffectContext(battle, caster, Faction.Player, boss, bossAnchor.Add(new(2, 0)), westStart, 0);
        Assert.True(battle.TryBlinkUnit(caster.Id, westStart));
        RunDamageStep(executor, lineCtx, new HexLineSelector(TargetSide.Enemies, Reach: 4), 25);
        Assert.Equal(boss.Stats.MaxHp - 75, boss.CurrentHp);

        // FactionNeighbours deduplicates when two neighbor hexes belong to the same Colossal unit.
        Assert.Single(FactionNeighbours.Living(battle.Grid, battle.GetUnit, dualTouchHex, Faction.Enemy));
    }

    [Fact]
    public void DetonateBlightSplashHitsColossalBossOnlyOnce()
    {
        HexCoord bossAnchor = HexCoord.FromOffset(6, 3);
        BattleAggregate battle = BuildColossalBattle(bossAnchor);
        Unit boss = battle.GetAliveUnits(Faction.Enemy).Single();
        Unit fodder = battle.TrySummonUnitNear(StrikerDefId, Faction.Enemy, bossAnchor.Add(new(-1, 0)))!;
        battle.ApplyStatus(battle.PlayerCommanderId, fodder.Id, StatusType.Blight, 4);

        var executor = new EffectExecutor();
        var step = new TargetedStep(
            new PrimaryTargetSelector(),
            [new DetonateBlightAction(DamagePerStack: 10, DamageType.True, SplashRadius: 3)],
            []);
        var ctx = new EffectContext(battle, battle.PlayerCommander, Faction.Player, fodder, battle.Grid.GetUnitPosition(fodder.Id), null, 0);
        executor.Execute([step], ctx);

        // Splash is half of 40 = 20, applied once (not 4x = 80).
        Assert.Equal(boss.Stats.MaxHp - 20, boss.CurrentHp);
    }

    [Fact]
    public void ColossalBossIsImmuneToKnockbackPullSwapBlinkDashAndNormalMovement()
    {
        HexCoord bossAnchor = HexCoord.FromOffset(6, 3);
        BattleAggregate battle = BuildColossalBattle(bossAnchor);
        Unit boss = battle.GetAliveUnits(Faction.Enemy).Single();
        Unit ally = battle.TrySummonUnitNear(StrikerDefId, Faction.Enemy, HexCoord.FromOffset(5, 5))!;
        int hpBefore = boss.CurrentHp;

        battle.KnockbackUnit(battle.PlayerCommanderId, boss.Id, HexCoord.FromOffset(4, 3), distance: 3, collisionDamage: 50);
        Assert.Equal(bossAnchor, battle.Grid.GetUnitPosition(boss.Id));
        Assert.Equal(hpBefore, boss.CurrentHp);

        Assert.False(battle.TryPullUnitToward(boss.Id, HexCoord.FromOffset(2, 3), distance: 2));
        Assert.False(battle.TrySwapUnits(boss.Id, ally.Id));
        Assert.False(battle.TryMoveUnit(boss.Id, HexCoord.FromOffset(5, 3)));
        Assert.False(battle.TryBlinkUnit(boss.Id, HexCoord.FromOffset(5, 3)));
        Assert.False(battle.TryDashUnitToward(boss.Id, HexCoord.FromOffset(2, 3), maxSteps: 2));
        Assert.Equal(bossAnchor, DashPath.Landing(bossAnchor, UnitFootprint.ColossalDiamond, HexCoord.FromOffset(2, 3), 2, battle.Grid.IsInBounds, battle.Grid.IsOccupied));
        Assert.Equal(bossAnchor, battle.Grid.GetUnitPosition(boss.Id));

        var mover = new MovementPolicyResolver(new AStarHexPathfinder());
        var situation = new MovementSituation(
            new PositionedUnit(boss, bossAnchor),
            new PositionedUnit(battle.PlayerCommander, battle.Grid.GetUnitPosition(battle.PlayerCommanderId)!.Value),
            [new PositionedUnit(battle.PlayerCommander, battle.Grid.GetUnitPosition(battle.PlayerCommanderId)!.Value)],
            [],
            battle.Grid);
        Assert.Equal(MovementDecision.Stay, mover.DecideMove(situation));
    }

    [Fact]
    public void HexLineSelectorTargetingAlliesNeverHitsMultiHexCasterThroughOwnSecondaryHex()
    {
        // ColossalDiamond at (5,3) also occupies (6,3) (axial offset (+1, 0)).
        HexCoord bossAnchor = HexCoord.FromOffset(5, 3);
        BattleAggregate battle = BuildColossalBattle(bossAnchor);
        Unit boss = battle.GetAliveUnits(Faction.Enemy).Single();
        HexCoord secondaryHex = bossAnchor.Add(new(1, 0));
        HexCoord allyHex = secondaryHex.Add(new(1, 0));
        Assert.Equal(boss.Id, battle.Grid.GetOccupant(secondaryHex));

        Unit ally = battle.TrySummonUnitNear(StrikerDefId, Faction.Enemy, allyHex)!;
        Assert.Equal(allyHex, battle.Grid.GetUnitPosition(ally.Id));

        int bossHpBefore = boss.CurrentHp;
        int allyHpBefore = ally.CurrentHp;

        var executor = new EffectExecutor();
        var ctx = new EffectContext(battle, boss, Faction.Enemy, ally, allyHex, bossAnchor, 0);
        RunDamageStep(executor, ctx, new HexLineSelector(TargetSide.Allies, Reach: 3), 25);

        Assert.Equal(bossHpBefore, boss.CurrentHp);
        Assert.Equal(allyHpBefore - 25, ally.CurrentHp);
    }

    private static void RunDamageStep(EffectExecutor executor, EffectContext ctx, TargetSelector selector, int damage)
    {
        var step = new TargetedStep(selector, [new DamageAction(DamageType.True, new FlatAmount(damage))], []);
        executor.Execute([step], ctx);
    }

    private static Unit DeployPlayerUnit(BattleAggregate battle, UnitDefId defId, HexCoord pos) =>
        battle.TryDeployUnitFromCard(defId, Faction.Player, pos, new CardInstanceId(99), DeployedCardLoadout.Plain)
        ?? throw new InvalidOperationException($"Failed to deploy test unit at {pos}.");

    private static BattleAggregate BuildColossalBattle(HexCoord bossAnchor)
    {
        UnitDefinition cmd = MakeUnit(CommanderDefId, UnitClass.Commander, MovementArchetype.Vanguard, range: 1, maxHp: 300);
        UnitDefinition striker = MakeUnit(StrikerDefId, UnitClass.Champion, MovementArchetype.Vanguard, range: 1, maxHp: 200);
        UnitDefinition boss = MakeUnit(BossDefId, UnitClass.Boss, MovementArchetype.Vanguard, range: 1, maxHp: 500, UnitFootprint.ColossalDiamond);
        (int col, int row) = bossAnchor.ToOffset();
        var encounter = new EncounterDefinition(
            new EncounterDefId("enc_colossal_test"),
            "Colossal Arena",
            [new EnemySpawnSpec(BossDefId, col, row)],
            EncounterTier.Boss,
            ActNumber: 1,
            DoctrineId: null,
            BoardLayout: BattlefieldLayout.Colossal9x7);
        var rng = new DeterministicRng(7);
        return new BattleAggregate(
            new BattleServices(new BattlefieldGrid(encounter.BoardLayout), new DeckAggregate([], rng), new SynchronousDomainEventBus(), rng, new EffectExecutor(), []),
            new BattleSetup(
                encounter,
                new BattleSector(1, 0, 0, SectorModifier.None),
                new BattleCommander(cmd, 300, 300, []),
                [],
                new Dictionary<UnitDefId, UnitDefinition> { [cmd.Id] = cmd, [striker.Id] = striker, [boss.Id] = boss },
                new Dictionary<AugmentDefId, TriggerDefinition>()));
    }

    private static UnitDefinition MakeUnit(
        UnitDefId id,
        UnitClass unitClass,
        MovementArchetype movement,
        int range,
        int maxHp,
        UnitFootprint footprint = UnitFootprint.Single) =>
        new(
            id,
            id.Value,
            new UnitProfile(unitClass, movement, TargetingPriority.Nearest, [], Footprint: footprint),
            new UnitStats(maxHp, new UnitOffense(20, 10, 1.0, 0.0, 1.5), 0, new UnitMana(100, 0), 0.0, range, 5),
            Reforming: false,
            new UnitKit(InnateTriggers: []));
}
