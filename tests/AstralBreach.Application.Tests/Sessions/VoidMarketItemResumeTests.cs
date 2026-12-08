using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Application.Tests.Persistence;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.Sessions;

/// <summary>
/// Items bought at a Void Market and equipped onto the commander and a unit card, saved and resumed: the stash, the
/// commander's items, the card's items and the shop come back as they were.
/// </summary>
public sealed class VoidMarketItemResumeTests : IClassFixture<RealContentFixture>, IDisposable
{
    private readonly RunSaveFile _save = new();
    private readonly ItemDefId _starterItem;
    private readonly RunCardId _unitCardId;
    private readonly int _salvageBeforeBuying;
    private readonly ShopItemOfferSnapshot _firstOffer;
    private readonly ShopItemOfferSnapshot _secondOffer;
    private readonly RunSnapshot _afterFirstPurchase;
    private readonly RunSnapshot _saved;
    private readonly RunSnapshot _resumed;

    public VoidMarketItemResumeTests(RealContentFixture content)
    {
        try
        {
            // Ample salvage, so any offer in the shop can be bought.
            var market = new RunBesideVoidMarket(content, _save, seed: 777888UL, salvage: 500);
            RunSession session = market.Session;

            _starterItem = Assert.Single(session.GetSnapshot().Inventory.ItemStash);
            _unitCardId = session.GetSnapshot().Inventory.Deck.First(c => c.Definition.Play.CardType == CardType.Unit).RunCardId;
            Assert.Equal(RunOperationError.None, session.EquipItemOnCard(_unitCardId, _starterItem).Error);

            market.Enter();
            Assert.Equal(RunPhase.VoidMarket, session.GetSnapshot().Phase);
            ShopSnapshot shop = session.GetSnapshot().PhaseState.Stops.ActiveShop!;
            Assert.NotEmpty(shop.Items);

            _firstOffer = shop.Items[0];
            _salvageBeforeBuying = session.GetSnapshot().Inventory.Salvage;
            Assert.Equal(RunOperationError.None, session.BuyShopItem(_firstOffer.OfferIndex).Error);
            _afterFirstPurchase = session.GetSnapshot();

            // The second purchase stays in the stash, so the stash, the commander and a card all hold an item.
            _secondOffer = shop.Items[1];
            Assert.Equal(RunOperationError.None, session.BuyShopItem(_secondOffer.OfferIndex).Error);
            Assert.Equal(RunOperationError.None, session.EquipItemOnCommander(_firstOffer.ItemDefId).Error);
            _saved = session.GetSnapshot();

            _resumed = content.Resume(_save.Reopen()).GetSnapshot();
        }
        catch
        {
            _save.Dispose();
            throw;
        }
    }

    public void Dispose() => _save.Dispose();

    [Fact]
    public void BuyingAnItemCostsItsPrice()
    {
        Assert.Equal(_salvageBeforeBuying - _firstOffer.Price.Amount, _afterFirstPurchase.Inventory.Salvage);
    }

    [Fact]
    public void ABoughtItemGoesToTheStash()
    {
        Assert.Contains(_firstOffer.ItemDefId, _afterFirstPurchase.Inventory.ItemStash);
    }

    [Fact]
    public void TheStashKeepsOnlyTheBoughtItemThatWasNotEquipped()
    {
        Assert.Single(_saved.Inventory.ItemStash);
        Assert.Equal(_secondOffer.ItemDefId, _saved.Inventory.ItemStash[0]);
    }

    [Fact]
    public void TheCommanderWearsTheItemEquippedFromTheStash()
    {
        Assert.Equal([_firstOffer.ItemDefId], _saved.Commander.EquippedItemIds);
    }

    [Fact]
    public void TheUnitCardKeepsTheStarterItemEquippedBeforeTheMarket()
    {
        Assert.Equal([_starterItem], _saved.Inventory.Deck.First(c => c.RunCardId == _unitCardId).Loadout.Gear.EquippedItemIds);
    }

    [Fact]
    public void TheResumedRunIsTheSavedRun()
    {
        RunSnapshotAssertions.AssertEquivalent(_saved, _resumed);
    }

    [Fact]
    public void TheResumedShopStillShowsEveryItemPurchased()
    {
        Assert.NotNull(_resumed.PhaseState.Stops.ActiveShop);
        Assert.All(_resumed.PhaseState.Stops.ActiveShop.Items, o => Assert.True(o.IsPurchased));
    }
}
