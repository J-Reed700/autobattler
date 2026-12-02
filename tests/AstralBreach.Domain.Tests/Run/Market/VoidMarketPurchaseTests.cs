using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run.Market;

/// <summary>Buying cards and relics in a Void Market reached with 400 salvage, and leaving it.</summary>
public sealed class VoidMarketPurchaseTests
{
    private readonly RunAggregate _run = MarketRun.WithSalvage(400);

    public VoidMarketPurchaseTests()
    {
        Assert.Equal(RunPhase.VoidMarket, _run.Phase);
        Assert.NotNull(_run.ActiveShop);
    }

    [Fact]
    public void BuyingACardChargesItsPriceAndAddsItToTheDeck()
    {
        ShopCardOffer cardOffer = _run.ActiveShop!.Cards[0];
        int salvageBefore = _run.Salvage;
        int deckBefore = _run.Deck.Count;

        Assert.Equal(RunOperationError.None, _run.BuyShopCard(cardOffer.OfferIndex));
        Assert.Equal(salvageBefore - cardOffer.Price, _run.Salvage);
        Assert.Equal(deckBefore + 1, _run.Deck.Count);
        Assert.True(_run.ActiveShop.Cards[0].IsPurchased);
    }

    [Fact]
    public void ACardOfferCannotBeBoughtTwice()
    {
        ShopCardOffer cardOffer = _run.ActiveShop!.Cards[0];
        Assert.Equal(RunOperationError.None, _run.BuyShopCard(cardOffer.OfferIndex));

        Assert.Equal(RunOperationError.OfferAlreadyPurchased, _run.BuyShopCard(cardOffer.OfferIndex));
    }

    [Fact]
    public void BuyingARelicChargesItsPriceAndGrantsIt()
    {
        ShopRelicOffer relicOffer = _run.ActiveShop!.Relics[0];
        int salvageBefore = _run.Salvage;

        Assert.Equal(RunOperationError.None, _run.BuyShopRelic(relicOffer.OfferIndex));
        Assert.Equal(salvageBefore - relicOffer.Price, _run.Salvage);
        Assert.Contains(relicOffer.RelicDefId, _run.Relics);
        Assert.True(_run.ActiveShop.Relics[0].IsPurchased);
    }

    [Fact]
    public void ARelicOfferCannotBeBoughtTwice()
    {
        ShopRelicOffer relicOffer = _run.ActiveShop!.Relics[0];
        Assert.Equal(RunOperationError.None, _run.BuyShopRelic(relicOffer.OfferIndex));

        Assert.Equal(RunOperationError.OfferAlreadyPurchased, _run.BuyShopRelic(relicOffer.OfferIndex));
    }

    [Fact]
    public void LeavingTheMarketClosesItAndReturnsToTheMap()
    {
        Assert.Equal(RunOperationError.None, _run.LeaveShop());
        Assert.Null(_run.ActiveShop);
        Assert.Equal(RunPhase.MapNavigation, _run.Phase);
    }
}
