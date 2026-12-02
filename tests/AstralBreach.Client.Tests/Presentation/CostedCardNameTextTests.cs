using AstralBreach.Client.Presentation;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class CostedCardNameTextTests
{
    [Fact]
    public void PutsTheCostBeforeTheName()
    {
        Assert.Equal("[2⚡] Test Card", CostedCardNameText.For(TestDeckCards.Costly));
    }

    [Fact]
    public void WritesAnXCostAsX()
    {
        Assert.Equal("[X⚡] Test Card", CostedCardNameText.For(TestDeckCards.XCost));
    }

    [Fact]
    public void TitlesAnUpgradedCardWithItsLevel()
    {
        Assert.Equal("[1⚡] Test Card +1", CostedCardNameText.For(TestDeckCards.Upgraded));
    }
}
