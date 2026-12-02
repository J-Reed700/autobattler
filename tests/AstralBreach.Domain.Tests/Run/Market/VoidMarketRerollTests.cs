using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run.Market;

/// <summary>
/// Rerolling a Void Market reached with 500 salvage, after its first relic is bought and its card removal used: what the
/// reroll charges, what it refreshes and what it keeps.
/// </summary>
public sealed class VoidMarketRerollTests
{
    private readonly RunAggregate _run = MarketRun.WithSalvage(500);
    private readonly ShopState _initialShop;
    private readonly ShopRelicOffer _boughtRelic;
    private readonly RelicDefId _unpurchasedRelicBefore;
    private readonly int _salvageBeforeReroll;
    private readonly int _stepBeforeReroll;

    public VoidMarketRerollTests()
    {
        _initialShop = _run.ActiveShop!;

        // Purchase relic slot 0 and use Card Removal before rerolling.
        _boughtRelic = _initialShop.Relics[0];
        Assert.Equal(RunOperationError.None, _run.BuyShopRelic(_boughtRelic.OfferIndex));
        Assert.Equal(RunOperationError.None, _run.RemoveCardAtShop(_run.Deck[0].RunCardId));
        _salvageBeforeReroll = _run.Salvage;
        _stepBeforeReroll = _run.StepCounter;
        _unpurchasedRelicBefore = _run.ActiveShop!.Relics[1].RelicDefId;
    }

    [Fact]
    public void ANewMarketRerollsAtTheBasePrice()
    {
        Assert.Equal(ShopPricing.RerollBasePrice, _initialShop.RerollPrice);
        Assert.Equal(0, _initialShop.RerollCount);
    }

    [Fact]
    public void RerollingChargesThePriceItWasShownAtAndCountsAStep()
    {
        Reroll();

        Assert.Equal(_salvageBeforeReroll - _initialShop.RerollPrice, _run.Salvage);
        Assert.True(_run.StepCounter > _stepBeforeReroll);
    }

    [Fact]
    public void RerollingEscalatesThePriceByTheIncrement()
    {
        ShopState rerolled = Reroll();

        Assert.Equal(1, rerolled.RerollCount);
        Assert.Equal(ShopPricing.RerollBasePrice + ShopPricing.RerollIncrement, rerolled.RerollPrice);
    }

    [Fact]
    public void ASecondRerollEscalatesThePriceAgain()
    {
        // Second reroll escalates price again.
        Reroll();
        Assert.Equal(RunOperationError.None, _run.RerollShop());

        Assert.Equal(2, _run.ActiveShop!.RerollCount);
        Assert.Equal(ShopPricing.RerollBasePrice + (2 * ShopPricing.RerollIncrement), _run.ActiveShop.RerollPrice);
    }

    [Fact]
    public void RerollingKeepsTheCardRemovalUsedAtItsPrice()
    {
        ShopState rerolled = Reroll();

        Assert.True(rerolled.CardRemovalUsed);
        Assert.Equal(_initialShop.CardRemovalPrice, rerolled.CardRemovalPrice);
    }

    [Fact]
    public void RerollingKeepsAPurchasedRelicSlotPurchased()
    {
        ShopState rerolled = Reroll();

        Assert.True(rerolled.Relics[0].IsPurchased);
        Assert.Equal(_boughtRelic.RelicDefId, rerolled.Relics[0].RelicDefId);
    }

    [Fact]
    public void RerollingRefreshesAnUnpurchasedRelicSlotWhenOtherUnownedRelicsExist()
    {
        ShopState rerolled = Reroll();

        Assert.False(rerolled.Relics[1].IsPurchased);
        Assert.NotEqual(_unpurchasedRelicBefore, rerolled.Relics[1].RelicDefId);
    }

    [Fact]
    public void RerollingKeepsSixCardOffers()
    {
        ShopState rerolled = Reroll();

        Assert.Equal(6, rerolled.Cards.Count);
    }

    [Fact]
    public void ARunWithoutTheSalvageCannotReroll()
    {
        // Rerolling is rejected if Salvage is insufficient.
        RunAggregate brokeRun = MarketRun.WithSalvage(10);

        Assert.Equal(RunOperationError.InsufficientSalvage, brokeRun.RerollShop());
    }

    private ShopState Reroll()
    {
        Assert.Equal(RunOperationError.None, _run.RerollShop());
        return _run.ActiveShop!;
    }
}
