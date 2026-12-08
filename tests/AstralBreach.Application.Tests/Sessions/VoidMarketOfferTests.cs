using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Application.Tests.Persistence;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Tests.Sessions;

/// <summary>The cards and reroll a Void Market opens with, and the record it keeps of what it offered.</summary>
public sealed class VoidMarketOfferTests : IClassFixture<RealContentFixture>, IDisposable
{
    private readonly RealContentFixture _content;
    private readonly RunSaveFile _save = new();
    private readonly RunSession _session;
    private readonly ShopSnapshot _shop;

    public VoidMarketOfferTests(RealContentFixture content)
    {
        try
        {
            _content = content;
            var market = new RunBesideVoidMarket(content, _save, seed: 20261129UL, salvage: 400);
            market.Enter();
            _session = market.Session;
            _shop = _session.GetSnapshot().PhaseState.Stops.ActiveShop!;
        }
        catch
        {
            _save.Dispose();
            throw;
        }
    }

    public void Dispose() => _save.Dispose();

    [Fact]
    public void TheShopOffersSixCards()
    {
        Assert.Equal(6, _shop.Cards.Count);
    }

    [Fact]
    public void TheShopOpensWithAnUnusedRerollAtItsBasePrice()
    {
        Assert.Equal(ShopPricing.RerollBasePrice, _shop.RerollPrice.Amount);
        Assert.Equal(0, _shop.RerollCount);
    }

    [Fact]
    public void TheLastOfferedCardIsExotic()
    {
        Assert.True(_shop.Cards[5].IsExotic);
    }

    [Fact]
    public void TheExoticCardIsNeitherNeutralNorOfTheCommandersFaction()
    {
        CardDefinition exotic = _content.Catalog.GetCard(_shop.Cards[5].Card.CardDefId);

        Assert.NotEqual("vaelis_unused", exotic.FactionTag);
        Assert.False(string.Equals(exotic.FactionTag, _session.GetSnapshot().Commander.Definition.FactionTag, StringComparison.OrdinalIgnoreCase));
        Assert.False(FactionTags.IsNeutral(exotic.FactionTag));
    }

    [Fact]
    public void TheSavedRunRecordsTheSixOffersAsRecentlyOffered()
    {
        Assert.Equal(6, TestHelpers.LoadSavedRun(_save.Repository).Memento.Offers.RecentlyOffered.Length);
    }
}
