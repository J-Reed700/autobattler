using AstralBreach.Domain.Content;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.CardFace;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Tests.Scenes.UI.CardFace;

public sealed class CardFaceMapperTests
{
    private static readonly CardSnapshot Order = HandCards.Of(CardType.Order, CardTargetRule.AnyEnemy);
    private static readonly CardSnapshot Unit = HandCards.Of(CardType.Unit, CardTargetRule.DeployOrPromoteHex);
    private static readonly CardSnapshot Augment = HandCards.Of(CardType.Augment, CardTargetRule.AnyAlly);
    private static readonly Color OrderColor = AstralPalette.ForCardType(CardType.Order);

    [Fact]
    public void ACardThePlayerCanPayForWearsItsTypeColorUntinted()
    {
        CardFrameLook frame = Look(Order).Frame;

        Assert.True(frame.IsAffordable);
        Assert.Equal(OrderColor, frame.TypeColor);
        Assert.Equal(OrderColor, frame.Strip);
        Assert.Equal(CardFacePalette.RestingBody, frame.Body);
        Assert.Equal(Colors.White, frame.Modulate);
    }

    [Fact]
    public void ACardThePlayerCantPayForIsDarkenedAndGreyed()
    {
        CardFrameLook frame = Look(Order.ShortOfEnergy()).Frame;

        Assert.False(frame.IsAffordable);
        Assert.Equal(OrderColor.Darkened(0.45f), frame.Strip);
        Assert.Equal(AstralPalette.SurfaceInset, frame.Body);
        Assert.Equal(CardFacePalette.UnaffordableTint, frame.Modulate);
    }

    [Fact]
    public void ACardShortOfStarsAloneCantBePaidFor() =>
        Assert.False(Look(Order.CostingStars(2, hasEnough: false)).Frame.IsAffordable);

    [Fact]
    public void AHoveredOrSelectedCardLiftsItsBodyToTheElevatedSurface()
    {
        Assert.Equal(AstralPalette.SurfaceElevated, Look(Order, isHovered: true).Frame.Body);
        Assert.Equal(AstralPalette.SurfaceElevated, Look(Order, isSelected: true).Frame.Body);
        Assert.Equal(AstralPalette.SurfaceElevated, Look(Order.ShortOfEnergy(), isSelected: true).Frame.Body);
    }

    [Fact]
    public void AHoveredCardThePlayerCantPayForKeepsItsInsetBody() =>
        Assert.Equal(AstralPalette.SurfaceInset, Look(Order.ShortOfEnergy(), isHovered: true).Frame.Body);

    [Fact]
    public void ACardIsFramedAsAHeroWhenItsSnapshotSaysItIsOne()
    {
        Assert.True(Look(Order.AsHero()).Frame.IsHero);
        Assert.False(Look(Order).Frame.IsHero);
    }

    [Fact]
    public void AnAugmentWearsItsSlotCategorysColor() =>
        Assert.Equal(AstralPalette.ArmamentWeapon, Look(Augment.InSlot(ArmamentSlot.Weapon)).Frame.TypeColor);

    [Fact]
    public void ASingleFigureCostSitsInTheRoundGem() => Assert.Equal(
        new CardCostGem("1", new Vector2(28, 28), 13, AstralPalette.TextOnBrass, HasEnoughEnergy: true),
        Look(Order).Header.Cost);

    [Fact]
    public void ALongerCostWidensTheGemAndShrinksItsFigure()
    {
        CardCostGem cost = Look(Order.Costing(new EnergyCostSnapshot(0, IsXCost: true, XBonus: 1))).Header.Cost;

        Assert.Equal("X+1", cost.Text);
        Assert.Equal(new Vector2(36, 28), cost.MinimumSize);
        Assert.Equal(11, cost.FontSize);
    }

    [Fact]
    public void AnEnergyCostThePlayerCantPayIsRed()
    {
        CardCostGem cost = Look(Order.ShortOfEnergy()).Header.Cost;

        Assert.Equal(AstralPalette.EnemyAccent, cost.Ink);
        Assert.False(cost.HasEnoughEnergy);
    }

    [Fact]
    public void ACardThatCostsNoStarsHasNoStarPill() => Assert.Null(Look(Order).Header.EmberCost);

    [Fact]
    public void AnEmberCostThePlayerCanPayIsGold() => Assert.Equal(
        new CardEmberCost("✹2", AstralPalette.ForgeMoltenGold, CardFacePalette.EmberCostFill),
        Look(Order.CostingStars(2, hasEnough: true)).Header.EmberCost);

    [Fact]
    public void AnEmberCostThePlayerCantPayYetIsRed() => Assert.Equal(
        new CardEmberCost("✹3", AstralPalette.EnemyAccent, CardFacePalette.EmberCostShortFill),
        Look(Order.CostingStars(3, hasEnough: false)).Header.EmberCost);

    [Fact]
    public void ACardIsTaggedWithItsTypeTintedTowardTheSecondaryText() => Assert.Equal(
        new CardLine("ORDER", OrderColor.Lerp(AstralPalette.TextSecondary, 0.38f)),
        Look(Order).Header.TypeTag);

    [Fact]
    public void AnAugmentIsTaggedWithItsSlotCategoryTintedTowardThePrimaryText() => Assert.Equal(
        new CardLine("WEAPON", AstralPalette.ArmamentWeapon.Lerp(AstralPalette.TextPrimary, 0.20f)),
        Look(Augment.InSlot(ArmamentSlot.Weapon)).Header.TypeTag);

    [Fact]
    public void AnAugmentInTheAugmentSlotIsTaggedAsAnAugment() =>
        Assert.Equal("AUGMENT", Look(Augment.InSlot(ArmamentSlot.Augment)).Header.TypeTag.Text);

    [Fact]
    public void AnAugmentWithNoSlotFailsLoudly() =>
        Assert.Throws<InvalidOperationException>(() => Look(Augment with { Payload = Augment.Payload with { AugmentSlot = null } }));

    [Fact]
    public void OnlyAnAugmentIsTaggedWithItsSlotCategory() =>
        Assert.Equal("ORDER", Look(Order.InSlot(ArmamentSlot.Weapon)).Header.TypeTag.Text);

    [Fact]
    public void AHerosCardIsTaggedAsAHeroInBrass()
    {
        Color brass = AstralPalette.AccentBrass.Lerp(AstralPalette.TextSecondary, 0.25f);

        Assert.Equal(new CardLine("UNIT · HERO", brass), Look(Unit.AsHero()).Header.TypeTag);
        Assert.Equal(new CardLine("MODULE · HERO", brass), Look(Augment.InSlot(ArmamentSlot.Module).AsHero()).Header.TypeTag);
    }

    [Fact]
    public void APromotedCardsTypeTagCarriesItsStarsAndABaseCardsDoesNot()
    {
        CardSnapshot veteran = Unit with { Loadout = Unit.Loadout with { StartingTier = PromotionTiers.Veteran } };
        CardSnapshot apexHero = Unit.AsHero() with { Loadout = Unit.Loadout with { StartingTier = PromotionTiers.Apex } };

        Assert.Equal(CardStartingTierText.WithBadge("UNIT", PromotionTiers.Veteran), Look(veteran).Header.TypeTag.Text);
        Assert.Equal(CardStartingTierText.WithBadge("UNIT · HERO", PromotionTiers.Apex), Look(apexHero).Header.TypeTag.Text);
        Assert.Equal("UNIT", Look(Unit).Header.TypeTag.Text);
    }

    [Fact]
    public void AnUpgradedCardsNameCarriesItsLevel() =>
        Assert.Equal("Test Card +2", Look(Order.UpgradedTo(2)).Body.Name);

    [Fact]
    public void ACardCarryingGearAndAnEnchantmentListsBothInBrass() => Assert.Equal(
        new CardLine("GEAR ×2 · EMBER EDGE", AstralPalette.AccentBrass),
        Look(Unit.Carrying(2, "Ember Edge")).Body.Loadout);

    [Fact]
    public void ACardCarryingOnlyGearCountsItInCyan() => Assert.Equal(
        new CardLine("GEAR ×1", AstralPalette.ShieldCyan),
        Look(Unit.Carrying(1, enchantment: null)).Body.Loadout);

    [Fact]
    public void ACardCarryingOnlyAnEnchantmentNamesItInViolet() => Assert.Equal(
        new CardLine("EMBER EDGE", AstralPalette.FluxViolet),
        Look(Unit.Carrying(0, "Ember Edge")).Body.Loadout);

    [Fact]
    public void ACardCarryingNothingHasNoLoadoutLine()
    {
        Assert.Null(Look(Unit).Body.Loadout);
        Assert.Null(Look(Unit.Carrying(0, "  ")).Body.Loadout);
    }

    [Fact]
    public void TheDescriptionLinksItsKeywords()
    {
        CardLine description = Look(Order.Described("Gain 4 Shield.")).Body.Description;

        Assert.Contains("[url=shield]", description.Text, StringComparison.Ordinal);
        Assert.Equal(AstralPalette.TextSecondary, description.Ink);
    }

    [Fact]
    public void ADescriptionAtTheLongThresholdKeepsTheRegularSize() => Assert.Equal(
        CardDescriptionSize.Regular,
        Look(Order.Described(new string('a', CardDescriptionSize.LongAboveLength))).Body.DescriptionSize);

    [Fact]
    public void ADescriptionPastTheLongThresholdStepsDown() => Assert.Equal(
        CardDescriptionSize.Compact,
        Look(Order.Described(new string('a', CardDescriptionSize.LongAboveLength + 1))).Body.DescriptionSize);

    [Fact]
    public void TheDescriptionIsMeasuredBeforeItsKeywordsAreLinked()
    {
        string text = "Gain Shield. " + new string('a', CardDescriptionSize.LongAboveLength - 13);
        CardFaceLook look = Look(Order.Described(text));

        Assert.True(look.Body.Description.Text.Length > CardDescriptionSize.LongAboveLength);
        Assert.Equal(CardDescriptionSize.Regular, look.Body.DescriptionSize);
    }

    [Fact]
    public void TheDescriptionOfACardThePlayerCantPayForIsDimmed() =>
        Assert.Equal(AstralPalette.TextDim, Look(Order.ShortOfEnergy()).Body.Description.Ink);

    [Fact]
    public void AFracturedCardWarnsItBreaksBeforeAnythingElse() => Assert.Equal(
        new CardLine("FRACTURES", AstralPalette.EnemyAccent),
        Cue(Unit.AsLegendaryHero().ShortOfEnergy().Fractured()));

    [Fact]
    public void ACardThePlayerLacksTheEnergyForSaysSoEvenWhenShortOfStarsToo() => Assert.Equal(
        new CardLine("NO ENERGY", AstralPalette.EnemyAccent),
        Cue(Order.ShortOfEnergy().CostingStars(1, hasEnough: false)));

    [Fact]
    public void ACardThePlayerLacksOnlyTheEmberForAsksForIt() => Assert.Equal(
        new CardLine("NEED ✹", AstralPalette.EnemyAccent),
        Cue(Order.CostingStars(2, hasEnough: false)));

    [Fact]
    public void ACardThePlayerCannotPayHealthForWarnsHullTooLowAndDims()
    {
        CardSnapshot blood = Order with
        {
            Cost = Order.Cost with { CanPayHealthCost = false, Refusal = BattleCommandError.CommanderHpTooLow }
        };

        CardFaceLook look = Look(blood);

        Assert.Equal(new CardLine(CardFaceText.HullTooLow, AstralPalette.EnemyAccent), look.Footer.Cue);
        Assert.False(look.Frame.IsAffordable);
        Assert.Equal(AstralPalette.TextDim, look.Body.Description.Ink);
    }

    [Fact]
    public void ALegendaryHerosCardIsPlayedOnceEvenWhileReforming() => Assert.Equal(
        new CardLine("HERO · ONCE", AstralPalette.AccentBrass),
        Cue(Unit.AsLegendaryHero().Reforming()));

    [Fact]
    public void AReformingUnitSaysSoInGreen() => Assert.Equal(
        new CardLine("REFORMING", AstralPalette.HpGreen),
        Cue(Unit.Reforming()));

    [Fact]
    public void AUnitCardDeploysOrPromotes() => Assert.Equal(
        new CardLine("PROMOTE / DEPLOY", AstralPalette.TextDim),
        Cue(Unit));

    [Fact]
    public void ABannerIsPlayedOnce() => Assert.Equal(
        new CardLine("BANNER · ONCE", AstralPalette.TextDim),
        Cue(HandCards.Of(CardType.Banner)));

    [Fact]
    public void AnyOtherCardHintsAtItsTargetEvenWhileReforming() => Assert.Equal(
        new CardLine("TARGET ENEMY", AstralPalette.TextDim),
        Cue(Order.Reforming()));

    [Fact]
    public void ACardThatGrantsEmberTagsIt() =>
        Assert.Equal("+✹2", Look(Order.GrantingStars(2)).Footer.EmbersGranted);

    [Fact]
    public void ACardThatGrantsNoStarsHasNoTag() => Assert.Null(Look(Order).Footer.EmbersGranted);

    [Fact]
    public void MappingNoCardFailsLoudly() =>
        Assert.Throws<ArgumentNullException>(() => CardFaceMapper.Map(null!, isSelected: false, isHovered: false));

    private static CardFaceLook Look(CardSnapshot card, bool isSelected = false, bool isHovered = false) =>
        CardFaceMapper.Map(card, isSelected, isHovered);

    private static CardLine Cue(CardSnapshot card) => Look(card).Footer.Cue;
}
