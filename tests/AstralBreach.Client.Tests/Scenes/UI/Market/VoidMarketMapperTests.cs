using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.Market;
using static AstralBreach.Client.Tests.Scenes.UI.Market.MarketSamples;

namespace AstralBreach.Client.Tests.Scenes.UI.Market;

public sealed class VoidMarketMapperTests
{
    private readonly MarketSamples _samples = new(TestContent.LoadCatalog());

    [Fact]
    public void TheHeaderShowsTheSalvageAndTheCipherBadgeOnlyWhileTheCipherIsHeld()
    {
        Assert.Equal(new VoidMarketHeaderModel(false, "80 ◈"), Map(Inventory(80, [], [_samples.Reaper]), EmptyShop).Header);
        Assert.Equal(new VoidMarketHeaderModel(true, "80 ◈"), Map(Inventory(80, [], [_samples.Reaper, _samples.Cipher]), EmptyShop).Header);
    }

    [Fact]
    public void TheRestockIsPricedAndInReachOnlyWithItsPrice()
    {
        Assert.Equal(new MarketRestockModel("RESTOCK — 25 ◈", true), Map(Inventory(25, [], []), EmptyShop).Restock);
        Assert.Equal(new MarketRestockModel("RESTOCK — 25 ◈", false), Map(Inventory(24, [], []), EmptyShop).Restock);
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
            Cards = [CardOffer(1, _samples.Unit, 60), CardOffer(0, _samples.Banner, 40)],
            Items = [new(1, _samples.Fang.Id, 50, false), new(0, _samples.Fang.Id, 50, false)],
            Relics = [new(1, _samples.Reaper.Id, 90, false), new(0, _samples.Cipher.Id, 90, false)],
        };

        VoidMarketModel market = Map(Inventory(80, [], []), shop);

        Assert.Equal([1, 0], market.Cards.Select(static offer => offer.OfferIndex));
        Assert.Equal([1, 0], market.Gear.Select(static offer => offer.OfferIndex));
        Assert.Equal([1, 0], market.Relics.Select(static offer => offer.OfferIndex));
    }

    private VoidMarketModel Map(RunInventorySnapshot inventory, ShopSnapshot? shop) => VoidMarketMapper.Map(inventory, shop, _samples.Catalog);
}
