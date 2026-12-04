using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Tests.Simulation;

public sealed class UnitBattleTelemetryTests
{
    private static readonly UnitDefId Unit = new("unit");

    [Fact]
    public void EveryStatusTheGameHasStartsAtNoStacksAndTheTotalCountsThemAll()
    {
        var telemetry = new UnitBattleTelemetry(Unit);

        Assert.All(Enum.GetValues<StatusType>(), status => Assert.Equal(0, telemetry.StatusStacks(status)));

        foreach (StatusType status in Enum.GetValues<StatusType>())
        {
            telemetry.AddStatusStacks(status, 2);
        }

        Assert.Equal(2 * Enum.GetValues<StatusType>().Length, telemetry.TotalStatusStacks);
    }

    [Fact]
    public void OverloadStacksCountTowardTheTotal()
    {
        var telemetry = new UnitBattleTelemetry(Unit);

        telemetry.AddStatusStacks(StatusType.Overload, 3);

        Assert.Equal(3, telemetry.StatusStacks(StatusType.Overload));
        Assert.Equal(3, telemetry.TotalStatusStacks);
    }

    [Fact]
    public void AStatusTheGameLacksIsRefused()
    {
        var telemetry = new UnitBattleTelemetry(Unit);

        Assert.Throws<ArgumentOutOfRangeException>(() => telemetry.AddStatusStacks((StatusType)999, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => telemetry.StatusStacks((StatusType)999));
    }

    [Fact]
    public void AddingAnotherUnitsTelemetryAddsEveryTotalAndEveryStatus()
    {
        var total = new UnitBattleTelemetry(Unit);
        var other = new UnitBattleTelemetry(Unit);
        other.AddDeployments(2);
        other.AddDamageDealt(7);
        other.AddStatusStacks(StatusType.Overload, 4);

        total.AddFrom(other);
        total.AddFrom(other);

        Assert.Equal(4, total.Deployments);
        Assert.Equal(14, total.TotalDamageDealt);
        Assert.Equal(8, total.StatusStacks(StatusType.Overload));
    }
}
