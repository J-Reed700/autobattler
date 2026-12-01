using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.CardFace;

/// <summary>Decides what a card in the hand shows, from its snapshot and whether it is selected or hovered.</summary>
internal static class CardFaceMapper
{
    /// <summary>What <paramref name="card"/> shows, selected and hovered as given.</summary>
    public static CardFaceLook Map(CardSnapshot card, bool isSelected, bool isHovered)
    {
        ArgumentNullException.ThrowIfNull(card);
        Color typeColor = AstralPalette.ForCardType(card.Profile.CardType, card.Payload.AugmentSlotCategory);
        bool isHero = card.Payload.IsLegendaryHero || card.Profile.Rarity == CardRarity.Heroic;
        return new CardFaceLook(
            Frame(typeColor, card.Cost.IsAffordable, isHero, isSelected, isHovered),
            new CardHeaderLook(CostGem(card.Cost), StarCost(card.Cost), TypeTag(card, typeColor, isHero)),
            new CardBodyLook(
                CardNameText.WithUpgrade(card.Profile.Name, card.Loadout.UpgradeLevel),
                LoadoutLine(card.Loadout),
                Description(card)),
            new CardFooterLook(Cue(card), StarsGranted(card.Payload)));
    }

    private static CardFrameLook Frame(Color typeColor, bool isAffordable, bool isHero, bool isSelected, bool isHovered) => new(
        typeColor,
        isAffordable,
        isHero,
        Strip: isAffordable ? typeColor : typeColor.Darkened(0.45f),
        Body: BodyColor(isAffordable, isSelected, isHovered),
        Modulate: isAffordable ? Colors.White : CardFacePalette.UnaffordableTint);

    private static Color BodyColor(bool isAffordable, bool isSelected, bool isHovered) => isSelected
        ? AstralPalette.SurfaceElevated
        : isAffordable
            ? (isHovered ? AstralPalette.SurfaceElevated : CardFacePalette.RestingBody)
            : AstralPalette.SurfaceInset;

    private static CardCostGem CostGem(CardCostSnapshot cost)
    {
        string costText = CardCostText.For(cost.Energy);
        bool wideCost = costText.Length > 1;
        return new CardCostGem(
            costText,
            wideCost ? new Vector2(36, 28) : new Vector2(28, 28),
            wideCost ? 11 : 13,
            cost.HasEnoughEnergy ? AstralPalette.TextOnBrass : AstralPalette.EnemyAccent,
            cost.HasEnoughEnergy);
    }

    private static CardStarCost? StarCost(CardCostSnapshot cost) => cost.StarCost > 0
        ? new CardStarCost(
            CardFaceText.StarCost(cost.StarCost),
            cost.HasEnoughStars ? AstralPalette.ForgeMoltenGold : AstralPalette.EnemyAccent,
            cost.HasEnoughStars ? CardFacePalette.StarCostFill : CardFacePalette.StarCostShortFill)
        : null;

    private static CardLine TypeTag(CardSnapshot card, Color typeColor, bool isHero)
    {
        string? armamentCategory = ArmamentCategory(card);
        string baseTag = armamentCategory ?? CardFaceText.TypeTag(card.Profile.CardType);
        Color tagColor = isHero
            ? AstralPalette.AccentBrass.Lerp(AstralPalette.TextSecondary, 0.25f)
            : armamentCategory is not null
                ? typeColor.Lerp(AstralPalette.TextPrimary, 0.20f)
                : typeColor.Lerp(AstralPalette.TextSecondary, 0.38f);
        return new CardLine(isHero ? CardFaceText.HeroTag(baseTag) : baseTag, tagColor);
    }

    // An augment's slot category (WEAPON/ARMOR/AURA) tags it in place of its type, unless the category is blank.
    private static string? ArmamentCategory(CardSnapshot card) =>
        card.Profile.CardType == CardType.Augment && !string.IsNullOrWhiteSpace(card.Payload.AugmentSlotCategory)
            ? card.Payload.AugmentSlotCategory.Trim().ToUpperInvariant()
            : null;

    private static CardLine? LoadoutLine(CardLoadoutSnapshot loadout)
    {
        string? enchantment = string.IsNullOrWhiteSpace(loadout.EnchantmentName) ? null : loadout.EnchantmentName;
        int gearCount = loadout.EquippedItemIds.Count;
        return (gearCount > 0, enchantment) switch
        {
            (true, string name) => new CardLine(CardFaceText.GearAndEnchantment(gearCount, name), AstralPalette.AccentBrass),
            (true, null) => new CardLine(CardFaceText.Gear(gearCount), AstralPalette.ShieldCyan),
            (false, string name) => new CardLine(CardFaceText.Enchantment(name), AstralPalette.FluxViolet),
            _ => null
        };
    }

    private static CardLine Description(CardSnapshot card) => new(
        KeywordGlossary.ToClickableBbCode(card.Profile.Description),
        card.Cost.IsAffordable ? AstralPalette.TextSecondary : AstralPalette.TextDim);

    private static CardLine Cue(CardSnapshot card)
    {
        if (card.IsFractured)
        {
            return new CardLine(CardFaceText.Fractures, AstralPalette.EnemyAccent);
        }

        if (!card.Cost.IsAffordable)
        {
            return new CardLine(card.Cost.HasEnoughEnergy ? CardFaceText.NeedStars : CardFaceText.NoEnergy, AstralPalette.EnemyAccent);
        }

        if (card.Payload.IsLegendaryHero)
        {
            return new CardLine(CardFaceText.HeroOnce, AstralPalette.AccentBrass);
        }

        return card.Profile.CardType switch
        {
            CardType.Unit when card.Payload.IsReforming => new CardLine(CardFaceText.Reforming, AstralPalette.HpGreen),
            CardType.Unit => new CardLine(CardFaceText.PromoteOrDeploy, AstralPalette.TextDim),
            CardType.Banner => new CardLine(CardFaceText.BannerOnce, AstralPalette.TextDim),
            _ => new CardLine(CardFaceText.TargetRuleHint(card.Profile.TargetRule), AstralPalette.TextDim)
        };
    }

    private static string? StarsGranted(CardPayloadSnapshot payload) =>
        payload.StarsGranted > 0 ? CardFaceText.StarsGranted(payload.StarsGranted) : null;
}
