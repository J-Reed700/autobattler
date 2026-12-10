using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Combat.Threat;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;
using AstralBreach.Domain.Tests.Battle;

namespace AstralBreach.Domain.Tests.Combat;

/// <summary>
/// Tests for Bulwark leader-defense non-locking, zero-threat fallthrough, enemy Boss peeling, and fail-loudly leader
/// lookup.
/// </summary>
public sealed class BulwarkLeaderDefenseTests
{
    private static PolicyUnitBuilder NewUnit(int id, Faction faction) => new(id, faction);

    [Fact]
    public void CommanderDefenseSelectionLeavesNoTargetLock()
    {
        UnitDefId bulDefId = new("unit_test_bulwark_nolock");
        BattleAggregate battle = new BattleBuilder()
            .WithUnit(new UnitDefinitionBuilder().Named(bulDefId, "Bulwark").Moving(MovementArchetype.Bulwark).WithRange(1).Build())
            .WithSpawns(new EnemySpawnSpec(BattleBuilder.EnemyId, 2, 2, StartingTier: PromotionTiers.Base))
            .Build();
        Unit bulwark = battle.TryDeployUnitFromCard(bulDefId, Faction.Player, HexCoord.FromOffset(2, 4), new CardInstanceId(1), DeployedCardLoadouts.Plain)!;
        Unit diver = battle.GetAliveUnits(Faction.Enemy).Single();
        battle.DealDamage(diver.Id, battle.PlayerCommander.Id, 15, DamageType.True, DamageOrigin.Ability);

        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        var ticks = new CombatTickService(new TargetingPolicyResolver(), new MovementPolicyResolver(new AStarHexPathfinder()), new EffectExecutor());
        ticks.StepTick(battle);

        Assert.Null(battle.Threat.LockedTargetOf(bulwark.Id));
    }

    [Fact]
    public void UnengagedBulwarkWithZeroLeaderThreatFallsThroughToRoleTarget()
    {
        Unit cmd = NewUnit(1, Faction.Player).OfClass(UnitClass.Commander).Build();
        Unit bulwark = NewUnit(2, Faction.Player).Moving(MovementArchetype.Bulwark).WithRange(1).Build();
        Unit farEnemy = NewUnit(3, Faction.Enemy).Build();

        TargetSelection? picked = new TargetingPolicyResolver().SelectTarget(new TargetingContext(
            new(bulwark, HexCoord.FromOffset(2, 2)),
            [new(farEnemy, HexCoord.FromOffset(6, 2))],
            [new(cmd, HexCoord.FromOffset(0, 2))],
            EmptyThreatTable.Instance));

        Assert.Equal(farEnemy.Id, picked?.Target.Unit.Id);
        Assert.Equal(TargetReason.Role, picked?.Reason);
    }

    [Fact]
    public void EnemyBulwarkPeelsOffPassiveThreatToDefendBossWhileTauntStillOverrides()
    {
        var threat = new ThreatTable();
        Unit boss = NewUnit(1, Faction.Enemy).OfClass(UnitClass.Boss).Build();
        Unit enemyBulwark = NewUnit(2, Faction.Enemy).Moving(MovementArchetype.Bulwark).WithRange(1).Build();
        Unit frontlineVanguard = NewUnit(3, Faction.Player).Moving(MovementArchetype.Vanguard).Build();
        Unit playerBulwark = NewUnit(4, Faction.Player).Moving(MovementArchetype.Bulwark).Build();
        Unit bossAttacker = NewUnit(5, Faction.Player).Build();

        HexCoord bossPos = HexCoord.FromOffset(6, 2);
        HexCoord attackerPos = HexCoord.FromOffset(5, 2);
        HexCoord ebPos = HexCoord.FromOffset(2, 2);
        HexCoord frontPos = HexCoord.FromOffset(1, 2);
        threat.RecordDamage(frontlineVanguard, enemyBulwark, 80);
        threat.RecordDamage(bossAttacker, boss, 20);
        Assert.True(threat.CommanderThreatOf(Faction.Enemy, bossAttacker.Id) > 0.0);

        var resolver = new TargetingPolicyResolver();
        IReadOnlyList<PositionedUnit> allies = [new(boss, bossPos)];
        TargetSelection? peel = resolver.SelectTarget(
            new TargetingContext(new(enemyBulwark, ebPos), [new(frontlineVanguard, frontPos), new(bossAttacker, attackerPos)], allies, threat));
        Assert.Equal(bossAttacker.Id, peel?.Target.Unit.Id);
        Assert.Equal(TargetReason.CommanderDefense, peel?.Reason);

        TargetSelection? taunted = resolver.SelectTarget(
            new TargetingContext(new(enemyBulwark, ebPos), [new(playerBulwark, frontPos), new(bossAttacker, attackerPos)], allies, threat));
        Assert.Equal(playerBulwark.Id, taunted?.Target.Unit.Id);
        Assert.Equal(TargetReason.Taunted, taunted?.Reason);
    }

    [Fact]
    public void EnemyBulwarkInterceptsAroundMultiHexBossPerimeterOnPeelAndUnengagedVipCheck()
    {
        var grid = new BattlefieldGrid(BattlefieldLayout.Leviathan11x8);
        var threat = new ThreatTable();
        Unit boss = MakeLeviathanBoss(1);
        Unit enemyBulwark = NewUnit(2, Faction.Enemy).Moving(MovementArchetype.Bulwark).WithRange(1).Build();
        Unit flanker = NewUnit(3, Faction.Player).Build();

        HexCoord bossPos = HexCoord.FromOffset(8, 3);
        HexCoord bulPos = HexCoord.FromOffset(4, 6);
        HexCoord flankPos = HexCoord.FromOffset(8, 6);
        grid.PlaceUnit(boss.Id, bossPos, UnitFootprint.LeviathanRing);
        grid.PlaceUnit(enemyBulwark.Id, bulPos, UnitFootprint.Single);
        grid.PlaceUnit(flanker.Id, flankPos, UnitFootprint.Single);
        PositionedUnit pBoss = new(boss, bossPos);
        PositionedUnit pFlanker = new(flanker, flankPos);
        Assert.True(pBoss.DistanceTo(pFlanker) <= BulwarkMovementPolicy.VipThreatRadius);
        Assert.True(bulPos.DistanceTo(flankPos) > ThreatTuning.BulwarkTauntRadius);

        var pathfinder = new AStarHexPathfinder();
        var approach = new ApproachTargetMovementPolicy(pathfinder);
        var policy = new BulwarkMovementPolicy(pathfinder, approach);

        // Unengaged VIP intercept around a healthy Boss (no leader threat yet).
        var vipSit = new MovementSituation(new(enemyBulwark, bulPos), pFlanker, [pFlanker], [pBoss], grid, threat);
        MovementDecision vipMove = policy.DecideMove(vipSit);
        Assert.Equal(MovementActionType.Step, vipMove.Action);
        Assert.NotEqual(approach.DecideMove(vipSit).Destination, vipMove.Destination);
        Assert.True(pBoss.DistanceTo(vipMove.Destination!.Value) < pBoss.DistanceTo(bulPos));

        // Active peel when Boss is struck (must use NeighborsOf because LeviathanRing anchor's 6 neighbors are occupied by the Boss).
        threat.RecordDamage(flanker, boss, 25);
        MovementDecision peelMove = policy.DecideMove(vipSit);
        Assert.Equal(MovementActionType.Step, peelMove.Action);
        Assert.Equal(vipMove.Destination, peelMove.Destination);
    }

    [Fact]
    public void DuplicateAlliedLeadersThrowInsteadOfPickingSilently()
    {
        var threat = new ThreatTable();
        Unit bossA = NewUnit(1, Faction.Enemy).OfClass(UnitClass.Boss).Build();
        Unit bossB = NewUnit(2, Faction.Enemy).OfClass(UnitClass.Boss).Build();
        Unit enemyBulwark = NewUnit(3, Faction.Enemy).Moving(MovementArchetype.Bulwark).WithRange(1).Build();
        Unit attacker = NewUnit(4, Faction.Player).Build();
        threat.RecordDamage(attacker, bossA, 20);

        Assert.Throws<InvalidOperationException>(() => new TargetingPolicyResolver().SelectTarget(new TargetingContext(
            new(enemyBulwark, HexCoord.FromOffset(3, 2)),
            [new(attacker, HexCoord.FromOffset(5, 2))],
            [new(bossA, HexCoord.FromOffset(6, 2)), new(bossB, HexCoord.FromOffset(6, 4))],
            threat)));
    }

    private static Unit MakeLeviathanBoss(int id) => new(
        new UnitId(id),
        new UnitDefinition(
            new UnitDefId($"boss_{id}"),
            $"Boss {id}",
            new UnitProfile(UnitClass.Boss, MovementArchetype.Anchor, TargetingPriority.Nearest, [], Footprint: UnitFootprint.LeviathanRing),
            new UnitStats(500, new UnitOffense(20, 10, 1.0, 0.0, 1.5), 0, new UnitMana(100, 0), 0.0, 2, 5),
            Reforming: false,
            new UnitKit(InnateTriggers: [])),
        Faction.Enemy);
}
