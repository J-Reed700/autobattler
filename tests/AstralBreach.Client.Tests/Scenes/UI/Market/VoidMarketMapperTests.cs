using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Market;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;
using static AstralBreach.Client.Tests.Scenes.UI.Market.MarketSamples;

namespace AstralBreach.Client.Tests.Scenes.UI.Market;

public sealed class VoidMarketMapperTests
{
    private readonly MarketSamples _samples = new(ShippedContent.Catalog);

    /// <summary>The badge follows the discount the shop says the run's relics give, not which relics are held.</summary>
    [Fact]
    public void TheHeaderShowsTheSalvageAndTheDiscountBadgeOnlyWhileTheMarketIsDiscounted()
    {
        var discounted = new MarketDiscountModel("DISCOUNT -25%", "Your relics take 25% off all Void Market and Chassis Purge prices.");

        Assert.Equal(new VoidMarketHeaderModel(null, Readout), Map(Inventory(80, [], [_samples.Cipher]), EmptyShop).Header);
        Assert.Equal(new VoidMarketHeaderModel(discounted, Readout), Map(Inventory(80, [], []), EmptyShop with { Discount = 0.25 }).Header);
        Assert.Equal(new VoidMarketHeaderModel(null, Readout), Map(Inventory(80, [], [_samples.Cipher]), shop: null).Header);
    }

    /// <summary>
    /// The badge names no relic, only the discount the shop says the held relics give together: the Merchant's Cipher's
    /// 25%, the Salvager's Ledger's 15%, both relics' 40%, and the 50% cap, which no content reaches, so its discount is
    /// made up.
    /// </summary>
    [Theory]
    [InlineData(0.25, "DISCOUNT -25%", "Your relics take 25% off all Void Market and Chassis Purge prices.", "merchants_cipher")]
    [InlineData(0.15, "DISCOUNT -15%", "Your relics take 15% off all Void Market and Chassis Purge prices.", "salvager_manifest")]
    [InlineData(0.4, "DISCOUNT -40%", "Your relics take 40% off all Void Market and Chassis Purge prices.", "merchants_cipher", "salvager_manifest")]
    [InlineData(0.5, "DISCOUNT -50%", "Your relics take 50% off all Void Market and Chassis Purge prices.", "merchants_cipher", "salvager_manifest")]
    public void TheDiscountBadgeShowsTheHeldRelicsDiscountTogether(double discount, string badge, string tooltip, params string[] relicIds)
    {
        RunInventorySnapshot inventory = Inventory(80, [], [.. relicIds.Select(id => _samples.Catalog.GetRelic(new RelicDefId(id)))]);

        Assert.Equal(new MarketDiscountModel(badge, tooltip), Map(inventory, EmptyShop with { Discount = discount }).Header.Discount);
    }

    /// <summary>Whether the restock is in reach is the shop's answer, whatever the Salvage reads.</summary>
    [Fact]
    public void TheRestockIsPricedAndInReachOnlyWhenTheShopSaysSo()
    {
        Assert.Equal(new MarketRestockModel("RESTOCK — 25 ◈", true), Map(Inventory(0, [], []), EmptyShop).Restock);
        Assert.Equal(new MarketRestockModel("RESTOCK — 25 ◈", false), Map(Inventory(500, [], []), EmptyShop with { RerollPrice = OutOfReach(25) }).Restock);
    }

    [Fact]
    public void WithNoMarketTheRestockIsUnavailableAndNothingIsOffered()
    {
        VoidMarketModel market = Map(Inventory(500, [], []), shop: null);

        Assert.Equal(new MarketRestockModel("RESTOCK — N/A", false), market.Restock);
        Assert.Empty(market.Cards);
        Assert.Empty(market.Gear);
        Assert.Empty(market.Relics);
    }

    [Fact]
    public void EachKindOfOfferKeepsTheShopsOrder()
    {
        ShopSnapshot shop = EmptyShop with
        {
            Cards = [CardOffer(1, _samples.Unit, InReach(60)), CardOffer(0, _samples.Banner, InReach(40))],
            Items = [new(1, _samples.Fang.Id, InReach(50), false), new(0, _samples.Fang.Id, InReach(50), false)],
            Relics = [new(1, _samples.Reaper.Id, InReach(90), false), new(0, _samples.Cipher.Id, InReach(90), false)],
        };

        VoidMarketModel market = Map(Inventory(80, [], []), shop);

        Assert.Equal([1, 0], market.Cards.Select(static offer => offer.OfferIndex));
        Assert.Equal([1, 0], market.Gear.Select(static offer => offer.OfferIndex));
        Assert.Equal([1, 0], market.Relics.Select(static offer => offer.OfferIndex));
    }

    private VoidMarketModel Map(RunInventorySnapshot inventory, ShopSnapshot? shop) => VoidMarketMapper.Map(_samples.Commander, inventory, shop, _samples.Catalog);

    private static HullSalvageModel Readout => HullSalvageMapper.For(62, 88, 80);
}
