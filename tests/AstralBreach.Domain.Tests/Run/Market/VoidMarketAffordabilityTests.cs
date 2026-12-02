using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run.Market;

/// <summary>What a Void Market refuses a run whose salvage is below an offer's price.</summary>
public sealed class VoidMarketAffordabilityTests
{
    [Fact]
    public void ARelicCostingMoreThanTheSalvageCannotBeBought()
    {
        // Relic offer costs 120..180, above the 115 Salvage.
        RunAggregate run = MarketRun.WithSalvageAndDeckOf(salvage: 115, RunDeck.MinimumSize);
        ShopRelicOffer unaffordableRelic = run.ActiveShop!.Relics[0];
        Assert.True(run.Salvage < unaffordableRelic.Price);

        Assert.Equal(RunOperationError.InsufficientSalvage, run.BuyShopRelic(unaffordableRelic.OfferIndex));
    }

    [Fact]
    public void ACardCostingMoreThanTheSalvageCannotBeBought()
    {
        // If Salvage is below a card offer price, BuyShopCard also fails.
        ShopCardOffer cheapest = MarketRun.WithSalvage(400).ActiveShop!.Cards.MinBy(static c => c.Price)!;
        RunAggregate run = MarketRun.WithSalvage(cheapest.Price - 1);

        Assert.Equal(RunOperationError.InsufficientSalvage, run.BuyShopCard(cheapest.OfferIndex));
    }

    [Fact]
    public void ARunWithTenSalvageCannotBuyACard()
    {
        RunAggregate poorRun = MarketRun.WithSalvage(10);
        Assert.NotNull(poorRun.ActiveShop);

        Assert.Equal(RunOperationError.InsufficientSalvage, poorRun.BuyShopCard(poorRun.ActiveShop.Cards[0].OfferIndex));
        Assert.Equal(10, poorRun.Salvage);
    }

    [Fact]
    public void ARunWithTenSalvageCannotBuyARelic()
    {
        RunAggregate poorRun = MarketRun.WithSalvage(10);
        Assert.NotNull(poorRun.ActiveShop);

        Assert.Equal(RunOperationError.InsufficientSalvage, poorRun.BuyShopRelic(poorRun.ActiveShop.Relics[0].OfferIndex));
        Assert.Equal(10, poorRun.Salvage);
    }

    [Fact]
    public void ARunWithTenSalvageCannotRemoveACard()
    {
        RunAggregate poorRun = MarketRun.WithSalvage(10);

        Assert.Equal(RunOperationError.InsufficientSalvage, poorRun.RemoveCardAtShop(poorRun.Deck[0].RunCardId));
        Assert.Equal(10, poorRun.Salvage);
    }
}
