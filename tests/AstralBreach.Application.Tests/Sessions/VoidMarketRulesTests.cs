using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Infrastructure.Persistence;

namespace AstralBreach.Application.Tests.Sessions;

/// <summary>
/// The Void Market's snapshot carries the run's answers to the market's rules, so the screen asks none of its own:
/// which prices the Salvage covers, whether the deck can lose a card to the purge, and the discount the owned relics
/// give.
/// </summary>
public sealed class VoidMarketRulesTests : IClassFixture<RealContentFixture>
{
    private const ulong Seed = 20261201UL;
    private const int HeldSalvage = 50;

    private readonly RealContentFixture _content;
    private readonly InMemoryRunRepository _repository = new();

    public VoidMarketRulesTests(RealContentFixture content) => _content = content;

    [Fact]
    public void EachPriceSaysWhetherTheSalvageCoversIt()
    {
        ShopSnapshot shop = MarketWith(static m => m with { Resources = m.Resources with { Salvage = HeldSalvage } });

        Assert.Equal([true, true, false], shop.Cards.Select(static offer => offer.Price.IsAffordable));
        Assert.Equal([true, false], shop.Relics.Select(static offer => offer.Price.IsAffordable));
        Assert.Equal([true, false], shop.Items.Select(static offer => offer.Price.IsAffordable));
        Assert.Equal(new ShopPriceSnapshot(HeldSalvage, IsAffordable: true), shop.CardRemoval.Price);
        Assert.Equal(new ShopPriceSnapshot(HeldSalvage + 1, IsAffordable: false), shop.RerollPrice);
    }

    [Theory]
    [InlineData(RunDeck.MinimumSize, false)]
    [InlineData(RunDeck.MinimumSize + 1, true)]
    public void TheDeckCanLoseACardToThePurgeOnlyAboveItsMinimumSize(int deckSize, bool canLoseCard)
    {
        ShopSnapshot shop = MarketWith(m => m with { Deck = m.Deck with { Cards = [.. m.Deck.Cards.Take(deckSize)] } });

        Assert.Equal(canLoseCard, shop.CardRemoval.DeckCanLoseCard);
    }

    [Theory]
    [InlineData(0.0)]
    [InlineData(0.25, "merchants_cipher")]
    [InlineData(0.15, "salvager_manifest")]
    [InlineData(0.4, "merchants_cipher", "salvager_manifest")]
    public void TheDiscountIsWhatTheOwnedRelicsTakeOffTheMarketsPrices(double discount, params string[] relicIds)
    {
        ShopSnapshot shop = MarketWith(m => m with
        {
            Loadout = m.Loadout with { Relics = [.. m.Loadout.Relics, .. relicIds.Select(static id => new RelicDefId(id))] },
        });

        Assert.Equal(discount, shop.Discount);
    }

    // A run resumed in a Void Market whose prices sit either side of the Salvage, with edit applied to the run.
    private ShopSnapshot MarketWith(Func<RunMemento, RunMemento> edit)
    {
        _content.StartRun(_repository, Seed);
        TestHelpers.SaveRunEnteringRoom(_repository, MapNodeType.VoidMarket, (m, _) => edit(m with
        {
            Position = m.Position with
            {
                Phase = RunPhase.VoidMarket,
                Room = m.Position.Room with { Stops = m.Position.Room.Stops with { Shop = Stock(_content.Catalog.Cards.Values.First(static c => !c.IsStarter).Id) } },
            },
        }));
        return _content.Resume(_repository).GetSnapshot().PhaseState.Stops.ActiveShop!;
    }

    private static ShopState Stock(CardDefId card) => new(
        [Card(0, card, HeldSalvage - 1), Card(1, card, HeldSalvage), Card(2, card, HeldSalvage + 1)],
        [
            new ShopRelicOffer(0, new RelicDefId("void_reaper"), HeldSalvage, IsPurchased: false),
            new ShopRelicOffer(1, new RelicDefId("forge_hammer"), HeldSalvage + 1, IsPurchased: false),
        ],
        CardRemovalPrice: HeldSalvage,
        CardRemovalUsed: false,
        [
            new ShopItemOffer(0, new ItemDefId("item_vampiric_fang"), HeldSalvage, IsPurchased: false),
            new ShopItemOffer(1, new ItemDefId("item_vampiric_fang"), HeldSalvage + 1, IsPurchased: false),
        ],
        RerollPrice: HeldSalvage + 1,
        RerollCount: 0);

    private static ShopCardOffer Card(int offerIndex, CardDefId card, int price) =>
        new(offerIndex, card, price, IsPurchased: false, IsExotic: false, UpgradeLevel: 0, PromotionTiers.Base);
}
