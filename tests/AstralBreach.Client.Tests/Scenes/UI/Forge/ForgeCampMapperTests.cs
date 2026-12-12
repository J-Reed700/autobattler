using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Forge;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Scenes.UI.Forge;

public sealed class ForgeCampMapperTests
{
    private readonly ForgeDecks _decks = new(ShippedContent.Catalog);

    [Fact]
    public void TheHeaderReadsTheHullAndTheSalvage()
    {
        ForgeCampModel forge = _decks.Forge(hull: 30, salvage: 145, deck: []);

        Assert.Equal(HullSalvageMapper.For(30, 88, 145), forge.Header);
    }

    [Fact]
    public void TheRestIsWordedFromTheCommandersForgeRest()
    {
        ForgeCampModel forge = _decks.Forge(deck: []);

        Assert.Equal(
            new ForgeRestModel(ForgeCampText.RestTooltip(ForgeDecks.Rest), ForgeCampText.RestDetail(_decks.Commander(62))),
            forge.Rest);
    }

    [Fact]
    public void OnlyTheCardsThatCanStillTakeAnUpgradeAreTiledInDeckOrder()
    {
        ForgeCampModel forge = _decks.Forge(
            [_decks.Catalog.Upgradable(7, _decks.Unit), _decks.Catalog.Upgraded(3, _decks.Order), _decks.Catalog.Upgradable(5, _decks.Banner)]);

        Assert.Equal([new RunCardId(7), new RunCardId(5)], forge.UpgradeTiles.Select(static tile => tile.Card.RunCardId));
    }

    [Fact]
    public void AnUpgradeTileShowsWhatTheUpgradeMakesOfTheCard()
    {
        RunCardSnapshot relay = _decks.Catalog.Upgradable(5, _decks.Banner);

        ForgeUpgradeTileModel tile = Assert.Single(_decks.Forge([relay]).UpgradeTiles);

        Assert.Equal((new EnergyCostSnapshot(1, false, 0), new EnergyCostSnapshot(0, false, 0)), (tile.CostNow, tile.CostAfter));
        Assert.Equal("Mana Relay +1", tile.UpgradedName);
        Assert.Equal(CardRarity.Common, tile.Rarity);
        Assert.Equal("COMMON", tile.RarityBadge);
        Assert.Equal("Ready: Upgrade [Mana Relay] (-1 ⚡).", tile.ReadySummary);
    }

    [Fact]
    public void AStarterCardsUpgradeTileShowsNoRarityBadge()
    {
        ForgeUpgradeTileModel tile = Assert.Single(_decks.Forge([_decks.Catalog.Upgradable(7, _decks.Unit)]).UpgradeTiles);

        Assert.Equal(CardRarity.Starter, tile.Rarity);
        Assert.Null(tile.RarityBadge);
    }

    [Fact]
    public void ADeckCardShowsItsTypeDescriptionAndRunCardId()
    {
        ForgeCardModel card = Assert.Single(_decks.Forge([_decks.Catalog.Upgradable(7, _decks.Unit)]).UpgradeTiles).Card;

        Assert.Equal(new RunCardId(7), card.RunCardId);
        Assert.Equal(CardType.Unit, card.Type);
        Assert.Equal("UNIT", card.TypeBadge);
        Assert.Equal(_decks.Unit.Description, card.Description);
        Assert.Null(card.EnchantmentBadge);
    }

    [Fact]
    public void AnAscendedUnitsUpgradeTileAndEnchantRowCarryItsStarsBesideABaseCopys()
    {
        RunCardSnapshot veteran = _decks.Catalog.Upgradable(7, _decks.Unit).Ascended(PromotionTiers.Veteran);
        RunCardSnapshot printed = _decks.Catalog.Upgradable(8, _decks.Unit);

        ForgeCampModel forge = _decks.Forge([veteran, printed]);

        string[] expected = [CardStartingTierText.WithBadge("UNIT", PromotionTiers.Veteran), "UNIT"];
        Assert.Equal(expected, forge.UpgradeTiles.Select(static tile => tile.Card.TypeBadge));
        Assert.Equal(expected, forge.EnchantCards.Select(static row => row.Card.TypeBadge));
    }

    [Fact]
    public void AnEnchantedDeckCardCarriesItsEnchantmentsBadge()
    {
        RunCardSnapshot upgradable = _decks.Catalog.Upgradable(7, _decks.Unit);
        RunCardSnapshot enchanted = upgradable with { Loadout = upgradable.Loadout with { Enchantment = _decks.Bastion } };

        ForgeCardModel card = Assert.Single(_decks.Forge([enchanted]).UpgradeTiles).Card;

        Assert.Equal("✦ Bastion Plating", card.EnchantmentBadge);
    }

    [Fact]
    public void ADeckCardsPortraitIsResolvedFromTheCatalogsCardOfTheSameId()
    {
        CardDefinition unit = _decks.Unit;

        ForgeCardModel card = Assert.Single(_decks.Forge([_decks.Catalog.Upgradable(7, unit)]).UpgradeTiles).Card;

        Assert.Equal(new CardArtSubject(CardType.Unit, unit.Play.DeployUnitDefId, unit.Name, unit.Description, PromotionStage.Base), card.Portrait);
    }

    [Fact]
    public void ADeckCardTheCatalogLacksStopsTheForge()
    {
        CardDefinition missing = _decks.Unit with { Id = new CardDefId("card_not_in_the_catalog") };

        Assert.Throws<KeyNotFoundException>(() => _decks.Forge([_decks.Catalog.Upgradable(7, missing)]));
    }

    /// <summary>
    /// The forge lists the cards the run says can take an enchantment and judges no card's type: here the order may and
    /// the unit may not, which the rules never say, so nothing can be repeating the rule's own.
    /// </summary>
    [Fact]
    public void OnlyTheCardsTheRunSaysCanTakeAnEnchantmentAreListedToEnchantInDeckOrder()
    {
        ForgeCampModel forge = _decks.Forge(
        [
            WithEnchantAnswer(_decks.Catalog.Upgraded(1, _decks.Order), canTake: true),
            WithEnchantAnswer(_decks.Catalog.Upgraded(2, _decks.Banner), canTake: true),
            WithEnchantAnswer(_decks.Catalog.Upgraded(3, _decks.Augment), canTake: false),
            WithEnchantAnswer(_decks.Catalog.Upgradable(4, _decks.Unit), canTake: false),
        ]);

        Assert.Equal([new RunCardId(1), new RunCardId(2)], forge.EnchantCards.Select(static card => card.Card.RunCardId));
    }

    [Fact]
    public void ACardListedToEnchantIsNamedWithItsCostAndByItsPrintedName()
    {
        ForgeEnchantCardModel card = Assert.Single(_decks.Forge([_decks.Catalog.Upgraded(2, _decks.Banner)]).EnchantCards);

        Assert.Equal("[1⚡] Mana Relay +1", card.CostedName);
        Assert.Equal("Mana Relay", card.Name);
    }

    [Fact]
    public void EveryForgeEnchantmentIsListedByItsName()
    {
        IReadOnlyList<ForgeEnchantmentModel> listed = _decks.Forge(deck: []).Enchantments;

        Assert.Equal(
            _decks.Catalog.Enchantments.Values.Select(static enchantment => enchantment.Name).Order(StringComparer.Ordinal),
            listed.Select(static enchantment => enchantment.Name));
        Assert.Contains(
            new ForgeEnchantmentModel(_decks.Bastion.Id, "✦ Bastion Plating", "Bastion Plating", _decks.Bastion.Description),
            listed);
    }

    // The card as the run would show it if its answer to whether the forge can bind an enchantment to it were canTake.
    private static RunCardSnapshot WithEnchantAnswer(RunCardSnapshot card, bool canTake) =>
        card with { Forge = card.Forge with { CanTakeEnchantment = canTake } };
}
