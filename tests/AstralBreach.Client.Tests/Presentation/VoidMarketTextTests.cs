using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class VoidMarketTextTests
{
    [Fact]
    public void TheRestockShowsItsPriceOrThatThereIsNoMarket()
    {
        Assert.Equal("RESTOCK — 25 ◈", VoidMarketText.Restock(25));
        Assert.Equal("RESTOCK — N/A", VoidMarketText.RestockUnavailable);
    }

    [Fact]
    public void AnOffersCostIsItsEnergy()
    {
        Assert.Equal("2 ⚡", VoidMarketText.OfferCost(new EnergyCostSnapshot(2, IsXCost: false, XBonus: 0)));
        Assert.Equal("X+1 ⚡", VoidMarketText.OfferCost(new EnergyCostSnapshot(0, IsXCost: true, XBonus: 1)));
    }

    [Fact]
    public void AnOffersPriceReadsSoldOnceItIsBought()
    {
        Assert.Equal("40 ◈", VoidMarketText.OfferPrice(40, sold: false));
        Assert.Equal("SOLD", VoidMarketText.OfferPrice(40, sold: true));
    }

    [Fact]
    public void AnOffersButtonSaysWhetherItCanBeBought()
    {
        Assert.Equal("ACQUIRE", VoidMarketText.BuyButton(sold: false, affordable: true));
        Assert.Equal("LOCKED", VoidMarketText.BuyButton(sold: false, affordable: false));
        Assert.Equal("SOLD", VoidMarketText.BuyButton(sold: true, affordable: false));
    }

    [Fact]
    public void TheDiscountBadgeAndItsTooltipNameTheDiscountAsAWholePercentage()
    {
        Assert.Equal("DISCOUNT -25%", VoidMarketText.DiscountBadge(0.25));
        Assert.Equal("DISCOUNT -40%", VoidMarketText.DiscountBadge(0.25 + 0.15));
        Assert.Equal("Your relics take 25% off all Void Market and Chassis Purge prices.", VoidMarketText.DiscountTooltip(0.25));
        Assert.Equal("Your relics take 13% off all Void Market and Chassis Purge prices.", VoidMarketText.DiscountTooltip(0.125));
    }
}
