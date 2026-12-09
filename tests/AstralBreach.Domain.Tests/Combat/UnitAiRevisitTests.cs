using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Combat.Threat;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Combat;

/// <summary>
/// Mutant-killing tests for allied passive-threat immunity.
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
        TargetSelection? picked = resolver.SelectTarget(new TargetingContext(new(playerFront, frontPos), enemies, threat));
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
}
