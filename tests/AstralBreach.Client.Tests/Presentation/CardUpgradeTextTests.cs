using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using static AstralBreach.Client.Tests.Presentation.TestDeckCards;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class CardUpgradeTextTests
{
    [Fact]
    public void TheCostAfterTheUpgradeIsTheUpgradesCost()
    {
        Assert.Equal(new EnergyCostSnapshot(1, false, 0), CardUpgradeText.CostAfter(Costly));
        Assert.Equal(new EnergyCostSnapshot(0, true, 1), CardUpgradeText.CostAfter(XCost));
    }

    [Fact]
    public void WordsTheChangeFromTheCostsNotFromTheCardType()
    {
        Assert.Equal("-1 ⚡", CardUpgradeText.CostChange(Costly));
        Assert.Equal("X+1 ⚡", CardUpgradeText.CostChange(XCost));
    }

    [Fact]
    public void AFreeCardsCostStaysAtZero()
    {
        Assert.Equal("cost stays 0 ⚡", CardUpgradeText.CostChange(Free));
    }

    [Fact]
    public void NamesTheCardAtTheLevelItsUpgradeCarries()
    {
        Assert.Equal("Test Card +1", CardUpgradeText.UpgradedName(Costly));
        Assert.Equal("Test Card +2", CardUpgradeText.UpgradedName(Costly with { Forge = Costly.Forge with { Upgrade = Costly.Forge.Upgrade! with { Level = 2 } } }));
    }

    [Fact]
    public void ACardThatCanTakeNoUpgradeIsACallerBug()
    {
        Assert.Throws<ArgumentException>(() => CardUpgradeText.CostAfter(Upgraded));
        Assert.Throws<ArgumentException>(() => CardUpgradeText.CostChange(Upgraded));
        Assert.Throws<ArgumentException>(() => CardUpgradeText.UpgradedName(Upgraded));
    }

    [Fact]
    public void ListsEachChangeTheDecksUpgradableCardsCouldTakeOnce()
    {
        Assert.Equal("-1 ⚡ or cost stays 0 ⚡ or X+1 ⚡", CardUpgradeText.CostChanges([Costly, Upgraded, Free, Costly, XCost]));
        Assert.Equal("X+1 ⚡", CardUpgradeText.CostChanges([Upgraded, XCost]));
        Assert.Null(CardUpgradeText.CostChanges([Upgraded]));
    }
}
