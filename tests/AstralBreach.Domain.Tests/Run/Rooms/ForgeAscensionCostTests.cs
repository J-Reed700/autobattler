using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run.Rooms;

/// <summary>What a Forge Ascension's price asks of the run's resources, at the edge of each figure.</summary>
public sealed class ForgeAscensionCostTests
{
    private const int Salvage = 100;
    private const int HullHp = 20;
    private const int MaxHp = 7;
    private static readonly ForgeAscensionCost Cost = new(Salvage, HullHp, MaxHp);

    [Fact]
    public void SalvageThatJustCoversTheCostPaysIt()
    {
        Assert.Equal(RunOperationError.None, Cost.Shortfall(Resources(salvage: Salvage)));
        Assert.True(Cost.CanAfford(Resources(salvage: Salvage)));
    }

    [Fact]
    public void SalvageOneShortFailsTheCost()
    {
        Assert.Equal(RunOperationError.InsufficientSalvage, Cost.Shortfall(Resources(salvage: Salvage - 1)));
        Assert.False(Cost.CanAfford(Resources(salvage: Salvage - 1)));
    }

    [Fact]
    public void ACommanderLeftWithOneHullHpSurvivesTheTithe()
    {
        Assert.Equal(RunOperationError.None, Cost.Shortfall(Resources(currentHp: HullHp + 1)));
    }

    [Fact]
    public void ACommanderLeftWithNoHullHpDoesNotSurviveTheTithe()
    {
        Assert.Equal(RunOperationError.InsufficientHullHp, Cost.Shortfall(Resources(currentHp: HullHp)));
        Assert.Equal(RunOperationError.InsufficientHullHp, Cost.Shortfall(Resources(currentHp: HullHp - 1)));
    }

    [Fact]
    public void MaxHpMayDropToTheLowestMaxHpButNotBelow()
    {
        Assert.Equal(RunOperationError.None, Cost.Shortfall(Resources(maxHp: RunResources.MinimumMaxHp + MaxHp)));
        Assert.Equal(RunOperationError.InsufficientHullHp, Cost.Shortfall(Resources(maxHp: RunResources.MinimumMaxHp + MaxHp - 1)));
    }

    [Fact]
    public void ACostThatTakesNoHealthNeverChecksTheHull()
    {
        var salvageOnly = new ForgeAscensionCost(Salvage, HullHp: 0, MaxHp: 0);

        Assert.Equal(RunOperationError.None, salvageOnly.Shortfall(new RunResources(CurrentHp: 1, MaxHp: 1, Salvage)));
    }

    [Fact]
    public void ALackOfSalvageIsReportedBeforeALackOfHull()
    {
        Assert.Equal(RunOperationError.InsufficientSalvage, Cost.Shortfall(Resources(salvage: 0, currentHp: 1)));
    }

    [Fact]
    public void PayingLeavesWhatTheCostDoesNotTake()
    {
        RunResources paid = Cost.Paid(new RunResources(CurrentHp: 60, MaxHp: 80, Salvage: 130));

        Assert.Equal(new RunResources(CurrentHp: 40, MaxHp: 73, Salvage: 30), paid);
    }

    [Fact]
    public void PayingNeverLeavesMoreHullThanTheLoweredMaxHp()
    {
        RunResources paid = Cost.Paid(new RunResources(CurrentHp: 80, MaxHp: 80, Salvage: Salvage));

        Assert.Equal(new RunResources(CurrentHp: 60, MaxHp: 73, Salvage: 0), paid);

        var maxOnly = new ForgeAscensionCost(Salvage: 0, HullHp: 0, MaxHp: 7);
        Assert.Equal(73, maxOnly.Paid(new RunResources(CurrentHp: 80, MaxHp: 80, Salvage: 0)).CurrentHp);
    }

    private static RunResources Resources(int salvage = 500, int currentHp = 90, int maxHp = 100) => new(currentHp, maxHp, salvage);
}
