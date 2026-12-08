using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Application.Tests.Persistence;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Tests.Sessions;

/// <summary>A Void Market's reroll, and the shop and the record of recent offers it leaves, saved and resumed.</summary>
public sealed class VoidMarketRerollResumeTests : IClassFixture<RealContentFixture>, IDisposable
{
    private readonly RealContentFixture _content;
    private readonly RunSaveFile _save = new();
    private readonly List<CardDefId> _firstOfferIds;
    private readonly ShopSnapshot _rerolledShop;
    private readonly IReadOnlyList<CardDefId>? _recentOffersAfterReroll;

    public VoidMarketRerollResumeTests(RealContentFixture content)
    {
        try
        {
            _content = content;
            var market = new RunBesideVoidMarket(content, _save, seed: 20261129UL, salvage: 400);
            market.Enter();
            RunSession session = market.Session;
            _firstOfferIds = [.. session.GetSnapshot().PhaseState.Stops.ActiveShop!.Cards.Select(static c => c.Card.CardDefId)];

            Assert.Equal(RunOperationError.None, session.RerollShop().Error);
            _rerolledShop = session.GetSnapshot().PhaseState.Stops.ActiveShop!;
            _recentOffersAfterReroll = TestHelpers.LoadSavedRun(_save.Repository).Memento.Offers.RecentlyOffered;
        }
        catch
        {
            _save.Dispose();
            throw;
        }
    }

    public void Dispose() => _save.Dispose();

    [Fact]
    public void RerollingKeepsSixCardsOnOffer()
    {
        Assert.Equal(6, _rerolledShop.Cards.Count);
    }

    [Fact]
    public void RerollingCountsTheRerollAndRaisesItsPrice()
    {
        Assert.Equal(1, _rerolledShop.RerollCount);
        Assert.Equal(ShopPricing.RerollBasePrice + ShopPricing.RerollIncrement, _rerolledShop.RerollPrice.Amount);
    }

    [Fact]
    public void RerollingChangesTheCardsOnOffer()
    {
        Assert.NotEqual(_firstOfferIds, _rerolledShop.Cards.Select(static c => c.Card.CardDefId).ToList());
    }

    [Fact]
    public void TheResumedShopKeepsTheRerollCountAndPrice()
    {
        ShopSnapshot resumedShop = Resume().GetSnapshot().PhaseState.Stops.ActiveShop!;

        Assert.Equal(_rerolledShop.RerollCount, resumedShop.RerollCount);
        Assert.Equal(_rerolledShop.RerollPrice.Amount, resumedShop.RerollPrice.Amount);
    }

    [Fact]
    public void TheResumedShopKeepsTheRerolledCards()
    {
        ShopSnapshot resumedShop = Resume().GetSnapshot().PhaseState.Stops.ActiveShop!;

        Assert.Equal(_rerolledShop.Cards, resumedShop.Cards);
    }

    [Fact]
    public void SavingAResumedRunKeepsTheRecentlyOfferedCards()
    {
        Resume().Save();

        Assert.Equal(_recentOffersAfterReroll, TestHelpers.LoadSavedRun(_save.Repository).Memento.Offers.RecentlyOffered);
    }

    private RunSession Resume() => _content.Resume(_save.Reopen());
}
