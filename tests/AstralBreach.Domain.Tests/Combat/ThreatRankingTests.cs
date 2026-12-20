using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Threat;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Combat;

/// <summary>
/// Unit tests for <see cref="ThreatRanking"/> and <see cref="ThreatTable"/> state management.
/// </summary>
public sealed class ThreatRankingTests
{
    [Fact]
    public void SelectTopSkipsZeroAndNegativeThreatAndReturnsNullWhenNoneIsPositive()
    {
        (string Label, double Threat, int Key)[] nonePositive =
        [
            ("zero", 0.0, 1),
            ("negative", -5.0, 0)
        ];
        Assert.Null(ThreatRanking.SelectTop(nonePositive, static c => c.Threat, static c => c.Key));

        (string Label, double Threat, int Key)[] mixed =
        [
            ("zero", 0.0, 0),
            ("positive", 2.0, 5),
            ("negative", -1.0, 1)
        ];
        Assert.Equal("positive", ThreatRanking.SelectTop(mixed, static c => c.Threat, static c => c.Key)?.Item.Label);
    }

    [Fact]
    public void SelectTopPrefersHigherThreatAndBreaksEpsilonTiesByAscendingKey()
    {
        double baseThreat = 10.0;
        double withinEps = baseThreat + (ThreatTuning.ThreatTieEpsilon * 0.5);
        double aboveEps = baseThreat + (ThreatTuning.ThreatTieEpsilon * 2.0);

        (string Label, double Threat, int Key)[] tied =
        [
            ("highKeySlightlyHigher", withinEps, 2),
            ("lowKey", baseThreat, 1)
        ];
        Assert.Equal("lowKey", ThreatRanking.SelectTop(tied, static c => c.Threat, static c => c.Key)?.Item.Label);

        (string Label, double Threat, int Key)[] clearWinner =
        [
            ("lowKey", baseThreat, 1),
            ("clearHigher", aboveEps, 9)
        ];
        Assert.Equal("clearHigher", ThreatRanking.SelectTop(clearWinner, static c => c.Threat, static c => c.Key)?.Item.Label);
    }

    [Fact]
    public void HighestThreatOpponentOfReturnsNullWhenNoLivingCandidateHasPositiveThreat()
    {
        var threat = new ThreatTable();
        Unit boss = new PolicyUnitBuilder(1, Faction.Enemy).OfClass(UnitClass.Boss).Build();
        Unit playerA = new PolicyUnitBuilder(2, Faction.Player).Build();
        Unit playerB = new PolicyUnitBuilder(3, Faction.Player).Build();

        Assert.Null(threat.HighestThreatOpponentOf(boss.Id, [playerA, playerB]));
    }

    [Fact]
    public void ClearActorRemovesOnlyThatActorsLockAndThreatEntries()
    {
        var threat = new ThreatTable();
        Unit enemyA = new PolicyUnitBuilder(1, Faction.Enemy).Build();
        Unit enemyB = new PolicyUnitBuilder(2, Faction.Enemy).Build();
        Unit player1 = new PolicyUnitBuilder(10, Faction.Player).Build();
        Unit player2 = new PolicyUnitBuilder(11, Faction.Player).Build();

        threat.RecordDamage(player1, enemyA, 15);
        threat.RecordDamage(player2, enemyA, 25);
        threat.RecordDamage(player1, enemyB, 30);
        threat.LockTarget(enemyA.Id, player1.Id);
        threat.LockTarget(enemyB.Id, player1.Id);
        threat.LockTarget(player1.Id, enemyA.Id);

        threat.ClearActor(enemyA.Id);

        Assert.Null(threat.LockedTargetOf(enemyA.Id));
        Assert.Equal(0.0, threat.ThreatOf(enemyA.Id, player1.Id));
        Assert.Equal(0.0, threat.ThreatOf(enemyA.Id, player2.Id));
        Assert.Equal(player1.Id, threat.LockedTargetOf(enemyB.Id));
        Assert.Equal(enemyA.Id, threat.LockedTargetOf(player1.Id));
        Assert.True(threat.ThreatOf(enemyB.Id, player1.Id) > 0.0);
        Assert.Single(threat.OrderedEntries());
        Assert.Equal(enemyB.Id, threat.OrderedEntries()[0].ActorId);
    }

    [Fact]
    public void ForgetRemovesOtherActorsLocksPointingToUnitAndItsThreatEntries()
    {
        var threat = new ThreatTable();
        Unit forgotten = new PolicyUnitBuilder(10, Faction.Player).Build();
        Unit survivor = new PolicyUnitBuilder(11, Faction.Player).Build();
        Unit enemyA = new PolicyUnitBuilder(1, Faction.Enemy).Build();
        Unit enemyB = new PolicyUnitBuilder(2, Faction.Enemy).Build();
        Unit enemyC = new PolicyUnitBuilder(3, Faction.Enemy).Build();

        threat.RecordDamage(forgotten, enemyA, 20);
        threat.RecordDamage(forgotten, enemyB, 10);
        threat.RecordDamage(survivor, enemyC, 30);
        threat.LockTarget(enemyA.Id, forgotten.Id);
        threat.LockTarget(enemyB.Id, forgotten.Id);
        threat.LockTarget(enemyC.Id, survivor.Id);
        threat.LockTarget(forgotten.Id, enemyA.Id);

        threat.Forget(forgotten.Id);

        Assert.Null(threat.LockedTargetOf(forgotten.Id));
        Assert.Null(threat.LockedTargetOf(enemyA.Id));
        Assert.Null(threat.LockedTargetOf(enemyB.Id));
        Assert.Equal(survivor.Id, threat.LockedTargetOf(enemyC.Id));
        Assert.Equal(0.0, threat.ThreatOf(enemyA.Id, forgotten.Id));
        Assert.Equal(0.0, threat.ThreatOf(enemyB.Id, forgotten.Id));
        Assert.True(threat.ThreatOf(enemyC.Id, survivor.Id) > 0.0);
        Assert.Equal([(enemyC.Id, survivor.Id)], threat.OrderedLocks());
    }

    [Fact]
    public void ForgetRemovesActorThreatAndCommanderAttackerThreatWhilePreservingOthers()
    {
        var threat = new ThreatTable();
        Unit commander = new PolicyUnitBuilder(1, Faction.Player).OfClass(UnitClass.Commander).Build();
        Unit player = new PolicyUnitBuilder(2, Faction.Player).Build();
        Unit forgottenEnemy = new PolicyUnitBuilder(20, Faction.Enemy).Build();
        Unit survivingEnemy = new PolicyUnitBuilder(21, Faction.Enemy).Build();

        threat.RecordDamage(forgottenEnemy, commander, 25);
        threat.RecordDamage(survivingEnemy, commander, 15);
        threat.RecordDamage(player, forgottenEnemy, 40);
        threat.RecordDamage(player, survivingEnemy, 35);
        threat.LockTarget(commander.Id, forgottenEnemy.Id);

        threat.Forget(forgottenEnemy.Id);

        Assert.Equal(0.0, threat.CommanderThreatOf(Faction.Player, forgottenEnemy.Id));
        Assert.True(threat.CommanderThreatOf(Faction.Player, survivingEnemy.Id) > 0.0);
        Assert.Equal(0.0, threat.ThreatOf(forgottenEnemy.Id, player.Id));
        Assert.True(threat.ThreatOf(survivingEnemy.Id, player.Id) > 0.0);
        Assert.Null(threat.LockedTargetOf(commander.Id));
        Assert.Single(threat.OrderedCommanderThreats());
        Assert.Equal(survivingEnemy.Id, threat.OrderedCommanderThreats()[0].AttackerId);
    }

    [Fact]
    public void RepeatedForgetClearActorAndDecayCyclesStayCleanAndDeterministic()
    {
        ThreatTable first = RunRepeatedLifecycleCycles();
        ThreatTable second = RunRepeatedLifecycleCycles();

        Assert.Equal(first.OrderedEntries(), second.OrderedEntries());
        Assert.Equal(first.OrderedLocks(), second.OrderedLocks());
        Assert.Equal(first.OrderedCommanderThreats(), second.OrderedCommanderThreats());
        Assert.NotEmpty(first.OrderedEntries());
        Assert.NotEmpty(first.OrderedLocks());
        Assert.NotEmpty(first.OrderedCommanderThreats());
    }

    private static ThreatTable RunRepeatedLifecycleCycles()
    {
        var threat = new ThreatTable();
        Unit commander = new PolicyUnitBuilder(1, Faction.Player).OfClass(UnitClass.Commander).Build();
        Unit playerA = new PolicyUnitBuilder(2, Faction.Player).Build();
        Unit playerB = new PolicyUnitBuilder(3, Faction.Player).Build();
        Unit enemyA = new PolicyUnitBuilder(10, Faction.Enemy).Build();
        Unit enemyB = new PolicyUnitBuilder(11, Faction.Enemy).Build();
        Unit enemyC = new PolicyUnitBuilder(12, Faction.Enemy).Build();

        for (int cycle = 0; cycle < 5; cycle++)
        {
            threat.RecordDamage(playerA, enemyA, 20 + cycle);
            threat.RecordDamage(playerB, enemyB, 15 + cycle);
            threat.RecordDamage(enemyA, commander, 12 + cycle);
            threat.RecordDamage(enemyB, commander, 8 + cycle);
            threat.LockTarget(enemyA.Id, playerA.Id);
            threat.LockTarget(enemyB.Id, playerA.Id);
            threat.LockTarget(enemyC.Id, playerB.Id);

            threat.ClearActor(enemyA.Id);
            threat.DecayTick();
            threat.Forget(playerA.Id);
            threat.Forget(enemyA.Id);

            // Re-seed previously forgotten units and verify an unrelated Forget does not drop them.
            threat.RecordDamage(playerA, enemyA, 30);
            threat.RecordDamage(enemyA, commander, 10);
            threat.LockTarget(enemyA.Id, playerA.Id);
            threat.Forget(enemyC.Id);
            Assert.True(threat.ThreatOf(enemyA.Id, playerA.Id) > 0.0);
            Assert.True(threat.CommanderThreatOf(Faction.Player, enemyA.Id) > 0.0);
            Assert.Equal(playerA.Id, threat.LockedTargetOf(enemyA.Id));
            threat.DecayTick();
        }

        return threat;
    }
}
