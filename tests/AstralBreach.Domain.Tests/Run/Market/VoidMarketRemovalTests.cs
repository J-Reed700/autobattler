using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run.Market;

/// <summary>Removing a card from the deck in a Void Market: its price, its one use per market, and the smallest deck allowed.</summary>
public sealed class VoidMarketRemovalTests
{
    [Fact]
    public void RemovingACardChargesTheRemovalPriceAndUsesTheRemoval()
    {
        RunAggregate run = MarketRun.WithSalvage(400);
        int salvageBefore = run.Salvage;

        Assert.Equal(RunOperationError.None, run.RemoveCardAtShop(run.Deck[0].RunCardId));
        Assert.Equal(salvageBefore - run.ActiveShop!.CardRemovalPrice, run.Salvage);
        Assert.True(run.ActiveShop.CardRemovalUsed);
    }

    [Fact]
    public void OnlyOneCardCanBeRemovedPerMarketEvenWithDeckAndSalvageToSpare()
    {
        // Remove two cards? Second removal in same shop is rejected even if deck > 4 and Salvage enough.
        RunAggregate run = MarketRun.WithSalvage(400);
        Assert.Equal(RunOperationError.None, run.RemoveCardAtShop(run.Deck[0].RunCardId));

        Assert.Equal(RunOperationError.CardRemovalAlreadyUsed, run.RemoveCardAtShop(run.Deck[0].RunCardId));
    }

    [Fact]
    public void ADeckOneCardAboveTheMinimumCanLoseACard()
    {
        // Reached with one card above MinimumDeckSize (4): remove one more card so Deck.Count == MinimumDeckSize.
        RunAggregate aboveMinimum = MarketRun.WithDeckOf(RunDeck.MinimumSize + 1);
        Assert.Equal(5, aboveMinimum.Deck.Count);

        Assert.Equal(RunOperationError.None, aboveMinimum.RemoveCardAtShop(aboveMinimum.Deck[0].RunCardId));
        Assert.Equal(RunDeck.MinimumSize, aboveMinimum.Deck.Count);
    }

    [Fact]
    public void ADeckAtTheMinimumCannotLoseACardEvenWithSalvageForTheRemoval()
    {
        // Reached at MinimumDeckSize with 115 Salvage, enough for a removal: reject removing below MinimumDeckSize (4).
        RunAggregate atMinimum = MarketRun.WithSalvageAndDeckOf(salvage: 115, RunDeck.MinimumSize);
        Assert.NotNull(atMinimum.ActiveShop);

        Assert.Equal(RunOperationError.DeckAtMinimumSize, atMinimum.RemoveCardAtShop(atMinimum.Deck[0].RunCardId));
        Assert.Equal(RunDeck.MinimumSize, atMinimum.Deck.Count);
    }
}
