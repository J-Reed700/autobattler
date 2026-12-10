using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Combat.Threat;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Tests.Combat;

/// <summary>
/// Mutant-killing tests for allied passive-threat immunity and Bulwark Commander-defense peeling.
/// </summary>
public sealed class UnitAiRevisitTests
{
    private static PolicyUnitBuilder NewUnit(int id, Faction faction) => new(id, faction);

    [Fact]
    public void PlayerUnitsIgnorePassiveDamageSupportAndStatusThreatWhileEnemiesAccrueAllThree()
    {
        var threat = new ThreatTable();
        Unit playerFront = NewUnit(1, Faction.Player).Moving(MovementArchetype.Vanguard).Targeting(TargetingPriority.Nearest).WithRange(1).Build();
        Unit nearEnemy = NewUnit(2, Faction.Enemy).Build();
        Unit farBoss = NewUnit(3, Faction.Enemy).OfClass(UnitClass.Boss).Moving(MovementArchetype.Bulwark).WithRange(4).Build();

        HexCoord frontPos = HexCoord.FromOffset(2, 2);
        HexCoord nearPos = HexCoord.FromOffset(3, 2);
        HexCoord bossPos = HexCoord.FromOffset(6, 2);
        IReadOnlyList<PositionedUnit> enemies = [new(nearEnemy, nearPos), new(farBoss, bossPos)];

        threat.RecordDamage(farBoss, playerFront, 120);
        threat.RecordSupport(farBoss, nearPos, 80, [new(playerFront, frontPos)]);
        threat.RecordStatus(farBoss, playerFront, 5);

        Assert.Equal(0.0, threat.ThreatOf(playerFront.Id, farBoss.Id));
        var resolver = new TargetingPolicyResolver();
        TargetSelection? picked = resolver.SelectTarget(new TargetingContext(new(playerFront, frontPos), enemies, [], threat));
        Assert.Equal(nearEnemy.Id, picked?.Target.Unit.Id);
        Assert.Equal(TargetReason.Role, picked?.Reason);

        // Enemies still accrue passive damage, support, and status threat against player units.
        threat.RecordDamage(playerFront, nearEnemy, 10);
        double afterDamage = threat.ThreatOf(nearEnemy.Id, playerFront.Id);
        Assert.True(afterDamage > 0.0);

        threat.RecordSupport(playerFront, frontPos, 10, [new(nearEnemy, nearPos)]);
        double afterSupport = threat.ThreatOf(nearEnemy.Id, playerFront.Id);
        Assert.True(afterSupport > afterDamage);

        threat.RecordStatus(playerFront, nearEnemy, 2);
        Assert.True(threat.ThreatOf(nearEnemy.Id, playerFront.Id) > afterSupport);
    }

    [Fact]
    public void TauntedBulwarkBesideCommanderAttackerMovesTowardTaunterInsteadOfStranding()
    {
        var grid = new BattlefieldGrid(BattlefieldLayout.Standard7x6);
        var threat = new ThreatTable();
        Unit cmd = NewUnit(1, Faction.Player).OfClass(UnitClass.Commander).Build();
        Unit bulwark = NewUnit(2, Faction.Player).Moving(MovementArchetype.Bulwark).WithRange(1).Build();
        Unit diver = NewUnit(3, Faction.Enemy).Build();
        Unit enemyBulwark = NewUnit(4, Faction.Enemy).Moving(MovementArchetype.Bulwark).Build();

        HexCoord cmdPos = HexCoord.FromOffset(0, 2);
        HexCoord diverPos = HexCoord.FromOffset(1, 2);
        HexCoord bulPos = HexCoord.FromOffset(2, 2);
        HexCoord ebPos = HexCoord.FromOffset(4, 2);
        grid.TryPlace(cmd.Id, cmdPos, UnitFootprint.Single);
        grid.TryPlace(diver.Id, diverPos, UnitFootprint.Single);
        grid.TryPlace(bulwark.Id, bulPos, UnitFootprint.Single);
        grid.TryPlace(enemyBulwark.Id, ebPos, UnitFootprint.Single);
        threat.RecordDamage(diver, cmd, 18);

        IReadOnlyList<PositionedUnit> enemies = [new(diver, diverPos), new(enemyBulwark, ebPos)];
        IReadOnlyList<PositionedUnit> allies = [new(cmd, cmdPos)];
        TargetSelection selected = new TargetingPolicyResolver().SelectTarget(
            new TargetingContext(new(bulwark, bulPos), enemies, allies, threat))!.Value;
        Assert.Equal(enemyBulwark.Id, selected.Target.Unit.Id);
        Assert.Equal(TargetReason.Taunted, selected.Reason);

        var pathfinder = new AStarHexPathfinder();
        MovementDecision move = new BulwarkMovementPolicy(pathfinder, new ApproachTargetMovementPolicy(pathfinder)).DecideMove(
            new MovementSituation(new(bulwark, bulPos), selected.Target, enemies, allies, grid, threat));
        Assert.Equal(MovementActionType.Step, move.Action);
        Assert.True(move.Destination!.Value.DistanceTo(ebPos) < bulPos.DistanceTo(ebPos));
    }

    [Fact]
    public void FreeBulwarkTargetingDistantShooterStillInterceptsEnemyBesideCommander()
    {
        var grid = new BattlefieldGrid(BattlefieldLayout.Standard7x6);
        var threat = new ThreatTable();
        Unit cmd = NewUnit(1, Faction.Player).OfClass(UnitClass.Commander).Build();
        Unit bulwark = NewUnit(2, Faction.Player).Moving(MovementArchetype.Bulwark).WithRange(1).Build();
        Unit closer = NewUnit(3, Faction.Enemy).Build();
        Unit sniper = NewUnit(4, Faction.Enemy).WithRange(6).Build();

        HexCoord cmdPos = HexCoord.FromOffset(0, 2);
        HexCoord closerPos = HexCoord.FromOffset(2, 2);
        HexCoord bulPos = HexCoord.FromOffset(4, 5);
        HexCoord sniperPos = HexCoord.FromOffset(6, 2);
        grid.TryPlace(cmd.Id, cmdPos, UnitFootprint.Single);
        grid.TryPlace(closer.Id, closerPos, UnitFootprint.Single);
        grid.TryPlace(bulwark.Id, bulPos, UnitFootprint.Single);
        grid.TryPlace(sniper.Id, sniperPos, UnitFootprint.Single);
        threat.RecordDamage(sniper, cmd, 25);

        IReadOnlyList<PositionedUnit> enemies = [new(closer, closerPos), new(sniper, sniperPos)];
        IReadOnlyList<PositionedUnit> allies = [new(cmd, cmdPos)];
        TargetSelection selected = new TargetingPolicyResolver().SelectTarget(
            new TargetingContext(new(bulwark, bulPos), enemies, allies, threat))!.Value;
        Assert.Equal(sniper.Id, selected.Target.Unit.Id);

        var pathfinder = new AStarHexPathfinder();
        MovementDecision move = new BulwarkMovementPolicy(pathfinder, new ApproachTargetMovementPolicy(pathfinder)).DecideMove(
            new MovementSituation(new(bulwark, bulPos), selected.Target, enemies, allies, grid, threat));
        Assert.Equal(MovementActionType.Step, move.Action);
        Assert.True(move.Destination!.Value.DistanceTo(cmdPos) < bulPos.DistanceTo(cmdPos));
    }

    [Fact]
    public void BulwarkPeelsAtExactVipThreatRadiusBoundaryAndHoldsFrontlineOneHexBeyond()
    {
        var threat = new ThreatTable();
        Unit cmd = NewUnit(1, Faction.Player).OfClass(UnitClass.Commander).Build();
        Unit bulwark = NewUnit(2, Faction.Player).Moving(MovementArchetype.Bulwark).WithRange(1).Build();
        Unit frontlineFoe = NewUnit(3, Faction.Enemy).Build();
        Unit attacker = NewUnit(4, Faction.Enemy).Build();

        HexCoord cmdPos = HexCoord.FromOffset(0, 2);
        HexCoord bulPos = HexCoord.FromOffset(5, 2);
        HexCoord foePos = HexCoord.FromOffset(6, 2);
        HexCoord atBoundary = HexCoord.FromOffset(2, 2);
        HexCoord beyondBoundary = HexCoord.FromOffset(3, 2);
        Assert.Equal(BulwarkMovementPolicy.VipThreatRadius, cmdPos.DistanceTo(atBoundary));
        Assert.Equal(BulwarkMovementPolicy.VipThreatRadius + 1, cmdPos.DistanceTo(beyondBoundary));

        threat.RecordDamage(attacker, cmd, 15);
        var resolver = new TargetingPolicyResolver();
        IReadOnlyList<PositionedUnit> allies = [new(cmd, cmdPos)];

        TargetSelection? atExact = resolver.SelectTarget(
            new TargetingContext(new(bulwark, bulPos), [new(frontlineFoe, foePos), new(attacker, atBoundary)], allies, threat));
        Assert.Equal(attacker.Id, atExact?.Target.Unit.Id);
        Assert.Equal(TargetReason.CommanderDefense, atExact?.Reason);

        TargetSelection? justOutside = resolver.SelectTarget(
            new TargetingContext(new(bulwark, bulPos), [new(frontlineFoe, foePos), new(attacker, beyondBoundary)], allies, threat));
        Assert.Equal(frontlineFoe.Id, justOutside?.Target.Unit.Id);
        Assert.Equal(TargetReason.Role, justOutside?.Reason);
    }

    [Fact]
    public void BulwarkCommanderDefenseRanksHigherThreatAndCloserToCommanderFirst()
    {
        Unit cmd = NewUnit(1, Faction.Player).OfClass(UnitClass.Commander).Build();
        Unit bulwark = NewUnit(2, Faction.Player).Moving(MovementArchetype.Bulwark).WithRange(1).Build();
        Unit lowId = NewUnit(3, Faction.Enemy).Build();
        Unit highId = NewUnit(4, Faction.Enemy).Build();
        HexCoord cmdPos = HexCoord.FromOffset(0, 2);
        HexCoord bulPos = HexCoord.FromOffset(5, 2);
        IReadOnlyList<PositionedUnit> allies = [new(cmd, cmdPos)];
        var resolver = new TargetingPolicyResolver();

        var byThreat = new ThreatTable();
        byThreat.RecordDamage(lowId, cmd, 10);
        byThreat.RecordDamage(highId, cmd, 25);
        IReadOnlyList<PositionedUnit> threatPair = [new(lowId, HexCoord.FromOffset(1, 2)), new(highId, HexCoord.FromOffset(0, 0))];
        Assert.Equal(highId.Id, resolver.SelectTarget(new TargetingContext(new(bulwark, bulPos), threatPair, allies, byThreat))?.Target.Unit.Id);

        var tied = new ThreatTable();
        tied.RecordDamage(lowId, cmd, 20);
        tied.RecordDamage(highId, cmd, 20);
        HexCoord cmdDist2NearBul = HexCoord.FromOffset(2, 2);
        HexCoord cmdDist1FarBul = HexCoord.FromOffset(0, 1);
        Assert.Equal(2, cmdPos.DistanceTo(cmdDist2NearBul));
        Assert.Equal(1, cmdPos.DistanceTo(cmdDist1FarBul));
        Assert.True(bulPos.DistanceTo(cmdDist2NearBul) < bulPos.DistanceTo(cmdDist1FarBul));
        Assert.Equal(highId.Id, resolver.SelectTarget(
            new TargetingContext(new(bulwark, bulPos), [new(lowId, cmdDist2NearBul), new(highId, cmdDist1FarBul)], allies, tied))?.Target.Unit.Id);
    }

    [Fact]
    public void BulwarkCommanderDefenseBreaksTiesByActorDistanceThenUnitId()
    {
        Unit cmd = NewUnit(1, Faction.Player).OfClass(UnitClass.Commander).Build();
        Unit bulwark = NewUnit(2, Faction.Player).Moving(MovementArchetype.Bulwark).WithRange(1).Build();
        Unit lowId = NewUnit(3, Faction.Enemy).Build();
        Unit highId = NewUnit(4, Faction.Enemy).Build();
        HexCoord cmdPos = HexCoord.FromOffset(0, 2);
        HexCoord bulPos = HexCoord.FromOffset(5, 2);
        IReadOnlyList<PositionedUnit> allies = [new(cmd, cmdPos)];
        var resolver = new TargetingPolicyResolver();
        var tied = new ThreatTable();
        tied.RecordDamage(lowId, cmd, 20);
        tied.RecordDamage(highId, cmd, 20);

        HexCoord farFromBul = HexCoord.FromOffset(0, 0);
        HexCoord nearToBul = HexCoord.FromOffset(2, 2);
        Assert.Equal(2, cmdPos.DistanceTo(farFromBul));
        Assert.Equal(2, cmdPos.DistanceTo(nearToBul));
        Assert.True(bulPos.DistanceTo(nearToBul) < bulPos.DistanceTo(farFromBul));
        Assert.Equal(highId.Id, resolver.SelectTarget(
            new TargetingContext(new(bulwark, bulPos), [new(lowId, farFromBul), new(highId, nearToBul)], allies, tied))?.Target.Unit.Id);

        HexCoord symA = HexCoord.FromOffset(1, 1);
        HexCoord symB = HexCoord.FromOffset(1, 3);
        Assert.Equal(cmdPos.DistanceTo(symA), cmdPos.DistanceTo(symB));
        Assert.Equal(bulPos.DistanceTo(symA), bulPos.DistanceTo(symB));
        Assert.Equal(lowId.Id, resolver.SelectTarget(
            new TargetingContext(new(bulwark, bulPos), [new(highId, symA), new(lowId, symB)], allies, tied))?.Target.Unit.Id);
    }

    [Fact]
    public void BulwarkClosePeelTakesInterceptHexDistinctFromDirectApproach()
    {
        var grid = new BattlefieldGrid(BattlefieldLayout.Standard7x6);
        var threat = new ThreatTable();
        Unit cmd = NewUnit(1, Faction.Player).OfClass(UnitClass.Commander).Build();
        Unit bulwark = NewUnit(2, Faction.Player).Moving(MovementArchetype.Bulwark).WithRange(1).Build();
        Unit frontlineFoe = NewUnit(3, Faction.Enemy).Build();
        Unit diver = NewUnit(4, Faction.Enemy).Build();

        HexCoord cmdPos = HexCoord.FromOffset(0, 2);
        HexCoord diverPos = HexCoord.FromOffset(1, 4);
        HexCoord bulPos = HexCoord.FromOffset(5, 4);
        HexCoord foePos = HexCoord.FromOffset(6, 4);
        Assert.Equal(BulwarkMovementPolicy.VipThreatRadius, cmdPos.DistanceTo(diverPos));
        Assert.True(bulPos.DistanceTo(diverPos) > ThreatTuning.BulwarkTauntRadius);
        grid.TryPlace(cmd.Id, cmdPos, UnitFootprint.Single);
        grid.TryPlace(diver.Id, diverPos, UnitFootprint.Single);
        grid.TryPlace(bulwark.Id, bulPos, UnitFootprint.Single);
        grid.TryPlace(frontlineFoe.Id, foePos, UnitFootprint.Single);
        threat.RecordDamage(diver, cmd, 18);

        var pathfinder = new AStarHexPathfinder();
        var approach = new ApproachTargetMovementPolicy(pathfinder);
        var peelSit = new MovementSituation(
            new(bulwark, bulPos),
            new(diver, diverPos),
            [new(frontlineFoe, foePos), new(diver, diverPos)],
            [new(cmd, cmdPos)],
            grid,
            threat);

        MovementDecision peelMove = new BulwarkMovementPolicy(pathfinder, approach).DecideMove(peelSit);
        Assert.Equal(MovementActionType.Step, peelMove.Action);
        Assert.NotEqual(approach.DecideMove(peelSit).Destination, peelMove.Destination);
        Assert.True(peelMove.Destination!.Value.DistanceTo(cmdPos) < bulPos.DistanceTo(cmdPos));
    }

    [Fact]
    public void BulwarkClosePeelRequiresCommanderThreatBeforeTakingInterceptHex()
    {
        var grid = new BattlefieldGrid(BattlefieldLayout.Standard7x6);
        Unit cmd = NewUnit(1, Faction.Player).OfClass(UnitClass.Commander).Build();
        Unit bulwark = NewUnit(2, Faction.Player).Moving(MovementArchetype.Bulwark).WithRange(1).Build();
        Unit frontlineFoe = NewUnit(3, Faction.Enemy).Build();
        Unit diver = NewUnit(4, Faction.Enemy).Build();

        HexCoord cmdPos = HexCoord.FromOffset(0, 2);
        HexCoord diverPos = HexCoord.FromOffset(1, 4);
        HexCoord bulPos = HexCoord.FromOffset(5, 4);
        HexCoord foePos = HexCoord.FromOffset(6, 4);
        grid.TryPlace(cmd.Id, cmdPos, UnitFootprint.Single);
        grid.TryPlace(diver.Id, diverPos, UnitFootprint.Single);
        grid.TryPlace(bulwark.Id, bulPos, UnitFootprint.Single);
        grid.TryPlace(frontlineFoe.Id, foePos, UnitFootprint.Single);

        var pathfinder = new AStarHexPathfinder();
        var approach = new ApproachTargetMovementPolicy(pathfinder);
        var noThreatSit = new MovementSituation(
            new(bulwark, bulPos),
            new(diver, diverPos),
            [new(frontlineFoe, foePos), new(diver, diverPos)],
            [new(cmd, cmdPos)],
            grid,
            EmptyThreatTable.Instance);

        MovementDecision move = new BulwarkMovementPolicy(pathfinder, approach).DecideMove(noThreatSit);
        Assert.Equal(approach.DecideMove(noThreatSit), move);
    }

    [Fact]
    public void BulwarkClosePeelStaysToAttackWhenAlreadyInRangeOfAttacker()
    {
        var grid = new BattlefieldGrid(BattlefieldLayout.Standard7x6);
        var threat = new ThreatTable();
        Unit cmd = NewUnit(1, Faction.Player).OfClass(UnitClass.Commander).Build();
        Unit rangedBulwark = NewUnit(2, Faction.Player).Moving(MovementArchetype.Bulwark).WithRange(3).Build();
        Unit diver = NewUnit(3, Faction.Enemy).Build();

        HexCoord cmdPos = HexCoord.FromOffset(0, 2);
        HexCoord diverPos = HexCoord.FromOffset(1, 4);
        HexCoord bulPos = HexCoord.FromOffset(4, 4);
        Assert.Equal(3, bulPos.DistanceTo(diverPos));
        Assert.True(bulPos.DistanceTo(diverPos) > ThreatTuning.BulwarkTauntRadius);
        grid.TryPlace(cmd.Id, cmdPos, UnitFootprint.Single);
        grid.TryPlace(diver.Id, diverPos, UnitFootprint.Single);
        grid.TryPlace(rangedBulwark.Id, bulPos, UnitFootprint.Single);
        threat.RecordDamage(diver, cmd, 18);

        var pathfinder = new AStarHexPathfinder();
        MovementDecision holdAndFire = new BulwarkMovementPolicy(pathfinder, new ApproachTargetMovementPolicy(pathfinder)).DecideMove(
            new MovementSituation(new(rangedBulwark, bulPos), new(diver, diverPos), [new(diver, diverPos)], [new(cmd, cmdPos)], grid, threat));
        Assert.Equal(MovementActionType.Stay, holdAndFire.Action);
    }

    [Fact]
    public void BulwarkIgnoresDistantAttackerWhileEngagedButTargetsAndAdvancesWhenFree()
    {
        var grid = new BattlefieldGrid(BattlefieldLayout.Standard7x6);
        var threat = new ThreatTable();
        Unit cmd = NewUnit(1, Faction.Player).OfClass(UnitClass.Commander).Build();
        Unit bulwark = NewUnit(2, Faction.Player).Moving(MovementArchetype.Bulwark).WithRange(1).Build();
        Unit adjacentFoe = NewUnit(3, Faction.Enemy).Build();
        Unit midBystander = NewUnit(4, Faction.Enemy).Build();
        Unit distantAttacker = NewUnit(5, Faction.Enemy).WithRange(5).Build();

        HexCoord cmdPos = HexCoord.FromOffset(0, 2);
        HexCoord bulPos = HexCoord.FromOffset(2, 2);
        HexCoord adjPos = HexCoord.FromOffset(3, 2);
        HexCoord midPos = HexCoord.FromOffset(4, 2);
        HexCoord sniperPos = HexCoord.FromOffset(6, 2);
        grid.TryPlace(cmd.Id, cmdPos, UnitFootprint.Single);
        grid.TryPlace(bulwark.Id, bulPos, UnitFootprint.Single);
        grid.TryPlace(adjacentFoe.Id, adjPos, UnitFootprint.Single);
        grid.TryPlace(midBystander.Id, midPos, UnitFootprint.Single);
        grid.TryPlace(distantAttacker.Id, sniperPos, UnitFootprint.Single);
        threat.RecordDamage(distantAttacker, cmd, 25);

        var resolver = new TargetingPolicyResolver();
        var pathfinder = new AStarHexPathfinder();
        var movePolicy = new BulwarkMovementPolicy(pathfinder, new ApproachTargetMovementPolicy(pathfinder));
        IReadOnlyList<PositionedUnit> allies = [new(cmd, cmdPos)];

        // Engaged with adjacentFoe: stay on adjacentFoe instead of chasing the distant attacker.
        Assert.Equal(adjacentFoe.Id, resolver.SelectTarget(
            new TargetingContext(new(bulwark, bulPos), [new(adjacentFoe, adjPos), new(distantAttacker, sniperPos)], allies, threat))?.Target.Unit.Id);

        // Unengaged with no VIP threatened: target the distant attacker over a closer non-attacker and advance toward it.
        grid.Remove(adjacentFoe.Id);
        IReadOnlyList<PositionedUnit> freeEnemies = [new(midBystander, midPos), new(distantAttacker, sniperPos)];
        TargetSelection? whenFree = resolver.SelectTarget(new TargetingContext(new(bulwark, bulPos), freeEnemies, allies, threat));
        Assert.Equal(distantAttacker.Id, whenFree?.Target.Unit.Id);
        Assert.Equal(TargetReason.CommanderDefense, whenFree?.Reason);

        MovementDecision advance = movePolicy.DecideMove(
            new MovementSituation(new(bulwark, bulPos), whenFree!.Value.Target, freeEnemies, allies, grid, threat));
        Assert.Equal(MovementActionType.Step, advance.Action);
        Assert.True(advance.Destination!.Value.DistanceTo(sniperPos) < bulPos.DistanceTo(sniperPos));
    }

    [Fact]
    public void NonBulwarkAlliesDoNotPeelOnCommanderThreatAndCommanderThreatDecaysFasterAndForgets()
    {
        var threat = new ThreatTable();
        Unit cmd = NewUnit(1, Faction.Player).OfClass(UnitClass.Commander).Build();
        Unit vanguard = NewUnit(2, Faction.Player).Moving(MovementArchetype.Vanguard).WithRange(1).Build();
        Unit adjacentFoe = NewUnit(3, Faction.Enemy).Build();
        Unit diver = NewUnit(4, Faction.Enemy).Build();

        threat.RecordDamage(diver, cmd, 20);
        threat.RecordDamage(vanguard, diver, 20);
        TargetSelection? picked = new TargetingPolicyResolver().SelectTarget(new TargetingContext(
            new(vanguard, HexCoord.FromOffset(3, 2)),
            [new(adjacentFoe, HexCoord.FromOffset(4, 2)), new(diver, HexCoord.FromOffset(1, 2))],
            [new(cmd, HexCoord.FromOffset(0, 2))],
            threat));
        Assert.Equal(adjacentFoe.Id, picked?.Target.Unit.Id);

        double initialCmd = threat.CommanderThreatOf(Faction.Player, diver.Id);
        double initialAggro = threat.ThreatOf(diver.Id, vanguard.Id);
        threat.DecayTick();
        double decayedCmd = threat.CommanderThreatOf(Faction.Player, diver.Id);
        double decayedAggro = threat.ThreatOf(diver.Id, vanguard.Id);
        Assert.Equal(initialCmd * ThreatTuning.CommanderThreatRetentionPerTick, decayedCmd, 9);
        Assert.True(decayedCmd / initialCmd < decayedAggro / initialAggro);

        threat.Forget(diver.Id);
        Assert.Equal(0.0, threat.CommanderThreatOf(Faction.Player, diver.Id));
        Assert.Empty(threat.OrderedCommanderThreats());
    }
}
