using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Presentation.Glossary;
using AstralBreach.Domain.Content;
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
        ArmamentSlot? armamentSlot = CardSlot.Of(card);
        Color typeColor = AstralPalette.ForCardType(card.Profile.CardType, armamentSlot);
        return new CardFaceLook(
            Frame(typeColor, card.Cost.IsAffordable, card.Profile.IsHero, isSelected, isHovered),
            new CardHeaderLook(CostGem(card.Cost), EmberCost(card.Cost), TypeTag(card, armamentSlot, typeColor)),
            new CardBodyLook(
                CardNameText.WithUpgrade(card.Profile.Name, card.Loadout.UpgradeLevel),
                LoadoutLine(card.Loadout),
                Description(card),
                CardDescriptionSize.For(card.Profile.Description)),
            new CardFooterLook(Cue(card), EmbersGranted(card.Payload)));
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

    private static CardEmberCost? EmberCost(CardCostSnapshot cost) => cost.EmberCost > 0
        ? new CardEmberCost(
            EmberText.Cost(cost.EmberCost),
            cost.HasEnoughEmbers ? AstralPalette.ForgeMoltenGold : AstralPalette.EnemyAccent,
            cost.HasEnoughEmbers ? CardFacePalette.EmberCostFill : CardFacePalette.EmberCostShortFill)
        : null;

    // An augment's slot (AUGMENT/WEAPON/PLATING/MODULE) tags it in place of its type; no other card has one.
    private static CardLine TypeTag(CardSnapshot card, ArmamentSlot? armamentSlot, Color typeColor)
    {
        string baseTag = armamentSlot is { } slot ? BadgeText.ForArmamentSlot(slot) : BadgeText.For(card.Profile.CardType);
        Color tagColor = card.Profile.IsHero
            ? AstralPalette.AccentBrass.Lerp(AstralPalette.TextSecondary, 0.25f)
            : armamentSlot is not null
                ? typeColor.Lerp(AstralPalette.TextPrimary, 0.20f)
                : typeColor.Lerp(AstralPalette.TextSecondary, 0.38f);
        return new CardLine(CardFaceText.TypeTag(card, baseTag), tagColor);
    }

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
        GlossaryBbCode.ToClickable(card.Profile.Description),
        card.Cost.IsAffordable ? AstralPalette.TextSecondary : AstralPalette.TextDim);

    private static CardLine Cue(CardSnapshot card)
    {
        if (card.IsFractured)
        {
            return new CardLine(CardFaceText.Fractures, AstralPalette.EnemyAccent);
        }

        if (!card.Cost.IsAffordable)
        {
            string cue = card.Cost.Refusal switch
            {
                BattleCommandError.NotEnoughEnergy or BattleCommandError.XCostNeedsEnergy => CardFaceText.NoEnergy,
                BattleCommandError.NotEnoughEmber => EmberText.Need,
                BattleCommandError.CommanderHpTooLow => CardFaceText.HullTooLow,
                _ => throw new ArgumentOutOfRangeException(nameof(card), card.Cost.Refusal, "Unexpected card cost refusal.")
            };
            return new CardLine(cue, AstralPalette.EnemyAccent);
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
            CardType.Order or CardType.Augment => new CardLine(CardTargetRuleText.Cue(card.Profile.TargetRule), AstralPalette.TextDim),
            _ => throw new ArgumentOutOfRangeException(nameof(card), card.Profile.CardType, "Unsupported card type.")
        };
    }

    private static string? EmbersGranted(CardPayloadSnapshot payload) =>
        payload.EmbersGranted > 0 ? EmberText.Granted(payload.EmbersGranted) : null;
}
