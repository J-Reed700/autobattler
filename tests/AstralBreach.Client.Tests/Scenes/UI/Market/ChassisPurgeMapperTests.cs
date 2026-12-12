using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Market;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;
using static AstralBreach.Client.Tests.Scenes.UI.Market.MarketSamples;

namespace AstralBreach.Client.Tests.Scenes.UI.Market;

public sealed class ChassisPurgeMapperTests
{
    private readonly MarketSamples _samples = new(ShippedContent.Catalog);

    [Fact]
    public void WithNoMarketThePurgeIsUnavailable()
    {
        ChassisPurgeModel purge = ChassisPurgeMapper.Map(Inventory(500, Deck(3), []), shop: null);

        Assert.Equal(("Void Market unavailable.", "UNAVAILABLE", false, false), Tray(purge));
    }

    [Fact]
    public void OnceThisMarketsPurgeIsUsedItIsSpent()
    {
        ChassisPurgeModel purge = ChassisPurgeMapper.Map(Inventory(500, Deck(3), []), EmptyShop with { CardRemoval = EmptyShop.CardRemoval with { Used = true } });

        Assert.Equal(("Chassis purge already performed at this Void Market.", "PURGE USED", false, true), Tray(purge));
    }

    /// <summary>Whether the deck can lose a card is the shop's answer; the tray names the minimum the inventory gives.</summary>
    [Fact]
    public void ADeckThatCannotLoseACardCannotBePurged()
    {
        ShopSnapshot shop = EmptyShop with { CardRemoval = EmptyShop.CardRemoval with { DeckCanLoseCard = false } };

        ChassisPurgeModel purge = ChassisPurgeMapper.Map(Inventory(500, Deck(2), []), shop);

        Assert.Equal(("Deck is at minimum size (2 cards). Cannot purge further.", "DECK AT MINIMUM", false, false), Tray(purge));
    }

    /// <summary>Whether the purge is in reach is the shop's answer for its price, whatever the Salvage reads.</summary>
    [Fact]
    public void ADeckThatCanLoseACardIsOfferedThePurgeAtItsPriceInReachAsThePriceSays()
    {
        const string Status = "Permanently purge 1 card from your deck.\nDeck: 3 cards (Min 2).";
        ShopSnapshot outOfReach = EmptyShop with { CardRemoval = EmptyShop.CardRemoval with { Price = OutOfReach(75) } };

        Assert.Equal((Status, "PURGE CARD — 75 ◈", true, false), Tray(ChassisPurgeMapper.Map(Inventory(0, Deck(3), []), EmptyShop)));
        Assert.Equal((Status, "NEED 75 ◈", false, false), Tray(ChassisPurgeMapper.Map(Inventory(500, Deck(3), []), outOfReach)));
    }

    [Fact]
    public void ThePickerListsAnAscendedUnitWithItsStars()
    {
        RunCardSnapshot veteran = _samples.Catalog.DeckCard(7, _samples.Unit).Ascended(PromotionTiers.Veteran);

        PurgeDeckCardModel card = Assert.Single(ChassisPurgeMapper.Map(Inventory(0, [veteran], []), shop: null).Deck);

        Assert.Equal(
            $"{CostedCardNameText.For(veteran)}\n({CardStartingTierText.WithBadge("Unit", PromotionTiers.Veteran)})",
            card.Label);
    }

    [Fact]
    public void ThePickerListsTheWholeDeckWhateverThePurgesCase()
    {
        RunCardSnapshot printed = _samples.Catalog.DeckCard(7, _samples.Unit);
        RunCardSnapshot enchanted = printed with
        {
            Loadout = printed.Loadout with { Enchantment = _samples.Catalog.GetEnchantment(new("ench_bastion")) }
        };

        ChassisPurgeModel purge = ChassisPurgeMapper.Map(Inventory(0, [enchanted, _samples.Catalog.DeckCard(8, _samples.Order)], []), shop: null);

        Assert.Equal(
            [
                new PurgeDeckCardModel(new RunCardId(7), "[3⚡] Astral Railgunner\n(Unit)\n✦ Bastion Plating", _samples.Unit.Description, _samples.Unit.Play.DeployUnitDefId),
                new PurgeDeckCardModel(new RunCardId(8), "[1⚡] Siphon Surge\n(Order)", _samples.Order.Description, null),
            ],
            purge.Deck);
    }

    private static (string Status, string Toggle, bool ToggleEnabled, bool Used) Tray(ChassisPurgeModel purge) =>
        (purge.Status, purge.Toggle, purge.ToggleEnabled, purge.Used);

    private RunCardSnapshot[] Deck(int size) => [.. Enumerable.Range(1, size).Select(id => _samples.Catalog.DeckCard(id, _samples.Banner))];
}
