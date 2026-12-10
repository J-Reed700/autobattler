using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Combat;

public sealed class UnitCooldownTests
{
    private static Unit NewUnit() => new(new UnitId(1), new UnitDefinitionBuilder().Build(), Faction.Player);

    [Fact]
    public void EveryCooldownDropsByOneATickAndStopsAtZero()
    {
        Unit unit = NewUnit();
        unit.StartAttackCooldown(2.5);
        unit.StartMoveCooldown(2);
        unit.StartDashCooldown(1);
        unit.StartBlinkRecovery(1);

        unit.CountCooldownsDown();

        Assert.Equal(1.5, unit.AttackCooldownTicks, precision: 9);
        Assert.Equal(1, unit.MoveCooldownTicks);
        Assert.Equal(0, unit.SkirmishDashCooldownTicks);
        Assert.Equal(0, unit.BlinkRecoveryTicks);

        unit.CountCooldownsDown();
        unit.CountCooldownsDown();

        Assert.Equal(0.0, unit.AttackCooldownTicks);
        Assert.Equal(0, unit.MoveCooldownTicks);
        Assert.Equal(0, unit.SkirmishDashCooldownTicks);
        Assert.Equal(0, unit.BlinkRecoveryTicks);
    }

    [Fact]
    public void ARunningCooldownIsReplacedByTheOneStarted()
    {
        Unit unit = NewUnit();
        unit.StartMoveCooldown(9);

        unit.StartMoveCooldown(4);

        Assert.Equal(4, unit.MoveCooldownTicks);
    }

    [Fact]
    public void ACooldownCannotStartWithNegativeTicks()
    {
        Unit unit = NewUnit();

        Assert.Throws<ArgumentOutOfRangeException>(() => unit.StartAttackCooldown(-0.5));
        Assert.Throws<ArgumentOutOfRangeException>(() => unit.StartMoveCooldown(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => unit.StartDashCooldown(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => unit.StartBlinkRecovery(-1));
    }

    [Fact]
    public void TheOpeningStaggerStartsOnlyTheTimersThatAreIdle()
    {
        Unit idle = NewUnit();
        Unit busy = NewUnit();
        busy.StartMoveCooldown(20);
        busy.StartAttackCooldown(15.0);

        idle.StaggerOpeningCooldowns(moveTicks: 7, attackTicks: 5.0);
        busy.StaggerOpeningCooldowns(moveTicks: 7, attackTicks: 5.0);

        Assert.Equal(7, idle.MoveCooldownTicks);
        Assert.Equal(5.0, idle.AttackCooldownTicks);
        Assert.Equal(20, busy.MoveCooldownTicks);
        Assert.Equal(15.0, busy.AttackCooldownTicks);
    }
}
