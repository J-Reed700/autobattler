using AstralBreach.Domain.Content;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.CardFace;
using AstralBreach.Client.Scenes.UI.Inspector;
using AstralBreach.Client.Tests.Scenes.UI.CardFace;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;
using Godot;

namespace AstralBreach.Client.Tests.Scenes.UI.Inspector;

public sealed class CardDossierMapperTests
{
    private static readonly CardSnapshot Order = HandCards.Of(CardType.Order, CardTargetRule.AnyEnemy);
    private static readonly CardSnapshot Augment = HandCards.Of(CardType.Augment, CardTargetRule.AnyAlly);
    private static readonly CardSnapshot Unit = HandCards.Of(CardType.Unit, CardTargetRule.DeployOrPromoteHex);

    private readonly IContentCatalog _catalog = ShippedContent.Catalog;

    [Fact]
    public void TheHeaderWearsTheCardsTypeColorAndNamesItsCostTypeAndName()
    {
        Color orderColor = AstralPalette.ForCardType(CardType.Order);

        Assert.Equal(
            new CardDossierHeaderModel(orderColor, new EnergyCostSnapshot(1, false, 0), null, "ORDER", orderColor.Lerp(AstralPalette.TextSecondary, 0.25f), "Test Card", null),
            Map(Order).Header);
    }

    [Fact]
    public void AnUpgradedCardsNameSaysSo() =>
        Assert.Equal(CardNameText.WithUpgrade("Test Card", 1), Map(Order.UpgradedTo(1)).Header.Name);

    [Fact]
    public void AnArmamentIsNamedForItsSlotAndWearsItsColor()
    {
        CardDossierModel dossier = Map(Augment.InSlot(ArmamentSlot.Weapon));

        Assert.Equal("ARMAMENT · WEAPON", dossier.Header.Eyebrow);
        Assert.Equal(AstralPalette.ForArmamentSlot(ArmamentSlot.Weapon), dossier.Header.Accent);
        DossierBadgeModel slot = Assert.Single(dossier.Tags.Leading);
        Assert.Equal(("WEAPON", "weapon"), (slot.Text, slot.GlossaryId));
    }

    [Fact]
    public void ALegendaryHerosCardSaysSoFirst()
    {
        CardDossierModel dossier = Map(Unit.AsHero().AsLegendaryHero());

        Assert.Equal(CardFaceText.HeroTag("UNIT"), dossier.Header.Eyebrow);
        Assert.Equal(CardFaceText.HeroOnce, dossier.Tags.Leading[0].Text);
        Assert.Equal("legendary_hero", dossier.Tags.Leading[0].GlossaryId);
    }

    [Fact]
    public void AnEmberCostShowsInGoldWhetherOrNotThePlayerHasTheEmber() => Assert.Equal(
        new CardEmberCost("✹2", AstralPalette.ForgeMoltenGold, CardFacePalette.EmberCostFill),
        Map(Order.CostingStars(2, hasEnough: false)).Header.EmberCost);

    [Fact]
    public void ACardGrantingEmberIsBadgedSo()
    {
        DossierBadgeModel embers = Assert.Single(Map(Order.GrantingStars(2)).Tags.Leading);

        Assert.Equal(("+✹2 EMBERS", "ember"), (embers.Text, embers.GlossaryId));
    }

    [Fact]
    public void TheMicroTagNamesWhereTheCardIsPlayed() => Assert.Equal("ANY ENEMY", Map(Order).Tags.MicroTag);

    [Fact]
    public void AFracturedCardIsTaggedAndItsFractureIsAKeyword()
    {
        CardDossierModel dossier = Map(Order.Fractured());

        Assert.Equal(["FRACTURED"], dossier.Tags.Trailing.Select(badge => badge.Text));
        Assert.Contains("fracture", dossier.Keywords?.Select(badge => badge.GlossaryId) ?? []);
    }

    [Fact]
    public void ACardDeployingAUnitShowsItsPortraitAndTraits()
    {
        CardDossierModel dossier = Map(Unit.Deploying("railgunner"));

        Assert.Equal(new UnitDefId("railgunner"), dossier.Header.Portrait);
        Assert.Equal(["FLUX", "REAPER"], dossier.Traits.Select(badge => badge.Text));
    }

    [Fact]
    public void ACardDeployingNoUnitHasNoTraits() => Assert.Empty(Map(Order).Traits);

    [Fact]
    public void ACardDeployingAUnitTheCatalogLacksIsBrokenContent() =>
        Assert.Throws<KeyNotFoundException>(() => Map(Unit.Deploying("lost_unit")));

    [Fact]
    public void AnEnchantedCardShowsItsEnchantment() => Assert.Equal(
        new DossierSubCardModel("ENCHANT · VAMPIRIC CORE", "+7 Attack and +25% Leech.", AstralPalette.FluxViolet),
        Map(Order.EnchantedWith("ench_vampiric", "Vampiric Core")).Enchantment);

    [Fact]
    public void AnUnenchantedCardHasNoEnchantmentCard() => Assert.Null(Map(Order).Enchantment);

    [Fact]
    public void AnEnchantmentTheCatalogLacksIsBrokenContent() =>
        Assert.Throws<KeyNotFoundException>(() => Map(Order.EnchantedWith("ench_lost", "Lost Core")));

    [Fact]
    public void AnEnchantmentNamedWithoutItsIdIsBrokenContent() => Assert.Throws<InvalidOperationException>(
        () => Map(Order with { Loadout = Order.Loadout with { EnchantmentName = "Vampiric Core" } }));

    [Fact]
    public void TheCardsDescriptionAndGearAreShown()
    {
        CardDossierModel dossier = Map(Order.Described("Strike twice.").Equipped("item_vampiric_fang"));

        Assert.Equal("Strike twice.", dossier.Description);
        Assert.Equal(["VAMPIRIC FANG · COMMON"], dossier.Gear.Select(card => card.Title));
    }

    [Fact]
    public void TheKeywordsTheCardNamesAreBadged() => Assert.Equal(
        ["PLASMA BURN"],
        Map(Order.Described("Apply 2 Plasma Burn.")).Keywords?.Select(badge => badge.Text));

    [Fact]
    public void ACardNamingNoKeywordHasNoKeywordBadges() => Assert.Null(Map(Order.Described("Strike twice.")).Keywords);

    private CardDossierModel Map(CardSnapshot card) => CardDossierMapper.Map(card, _catalog);
}
