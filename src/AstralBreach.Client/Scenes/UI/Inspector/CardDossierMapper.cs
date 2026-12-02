using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation.Glossary;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.CardFace;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Inspector;

/// <summary>Turns a card's snapshot into the card's dossier.</summary>
internal static class CardDossierMapper
{
    /// <summary>The keyword a fractured card names, so its keyword badges include the one on fracturing.</summary>
    private const string FracturedKeyword = "Fractured";

    /// <summary>The dossier of <paramref name="card"/>, whose unit, enchantment and items <paramref name="catalog"/> must define.</summary>
    public static CardDossierModel Map(CardSnapshot card, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(card);
        ArgumentNullException.ThrowIfNull(catalog);
        string? armamentCategory = CardFaceMapper.ArmamentCategory(card);
        Color typeColor = AstralPalette.ForCardType(card.Profile.CardType, card.Payload.AugmentSlotCategory);
        return new CardDossierModel(
            Header(card, armamentCategory, typeColor),
            Tags(card, armamentCategory, typeColor),
            DeployedTraits(card.Payload.DeployUnitDefId, catalog),
            Enchantment(card.Loadout, catalog),
            card.Profile.Description,
            DossierGearMapper.Map(card.Loadout.EquippedItemIds, catalog),
            DossierBadges.Keywords(KeywordSource(card)));
    }

    private static CardDossierHeaderModel Header(CardSnapshot card, string? armamentCategory, Color typeColor)
    {
        string typeTag = armamentCategory is null
            ? CardFaceText.TypeTag(card.Profile.CardType)
            : CardDossierText.ArmamentEyebrow(armamentCategory);
        int starCost = card.Cost.StarCost;
        return new CardDossierHeaderModel(
            typeColor,
            CardCostText.For(card.Cost.Energy),
            starCost > 0
                ? new CardStarCost(CardFaceText.StarCost(starCost), AstralPalette.ForgeMoltenGold, CardFacePalette.StarCostFill)
                : null,
            card.Payload.IsLegendaryHero ? CardFaceText.HeroTag(typeTag) : typeTag,
            typeColor.Lerp(AstralPalette.TextSecondary, 0.25f),
            CardNameText.WithUpgrade(card.Profile.Name, card.Loadout.UpgradeLevel),
            card.Payload.DeployUnitDefId);
    }

    private static DossierTagRowModel Tags(CardSnapshot card, string? armamentCategory, Color typeColor)
    {
        List<DossierBadgeModel> leading = [];
        if (card.Payload.IsLegendaryHero)
        {
            leading.Add(DossierBadges.Badge(CardFaceText.HeroOnce, AstralPalette.AccentBrass, DossierGlossaryIds.LegendaryHero));
        }

        if (armamentCategory is not null)
        {
            leading.Add(DossierBadges.Badge(armamentCategory, typeColor, DossierGlossaryIds.Slot(armamentCategory)));
        }

        int starsGranted = card.Payload.StarsGranted;
        if (starsGranted > 0)
        {
            leading.Add(DossierBadges.Badge(
                CardDossierText.StarsBadge(CardFaceText.StarsGranted(starsGranted)),
                AstralPalette.ForgeMoltenGold,
                DossierGlossaryIds.Stars));
        }

        List<DossierBadgeModel> trailing = [];
        if (card.IsFractured)
        {
            trailing.Add(DossierBadges.Badge(CardDossierText.Fractured, AstralPalette.EnemyAccent, DossierGlossaryIds.Fracture));
        }

        return new DossierTagRowModel(leading, CardDossierText.TargetRuleTag(card.Profile.TargetRule), trailing);
    }

    private static IReadOnlyList<DossierBadgeModel> DeployedTraits(UnitDefId? deployedUnitId, IContentCatalog catalog) =>
        deployedUnitId is UnitDefId unitId ? DossierBadges.Traits(catalog.GetUnit(unitId).Profile.Traits) : [];

    private static DossierSubCardModel? Enchantment(CardLoadoutSnapshot loadout, IContentCatalog catalog)
    {
        if (string.IsNullOrWhiteSpace(loadout.EnchantmentName))
        {
            return null;
        }

        // A card's snapshot names its enchantment only beside the enchantment's id.
        EnchantmentDefId enchantmentId = loadout.EnchantmentId ??
            throw new InvalidOperationException($"The card's enchantment '{loadout.EnchantmentName}' has no id.");
        string description = catalog.GetEnchantment(enchantmentId).Description;
        return DossierSubCardModel.Titled(CardDossierText.Enchantment(loadout.EnchantmentName), description, AstralPalette.FluxViolet);
    }

    private static string KeywordSource(CardSnapshot card) => card.IsFractured
        ? $"{card.Profile.Name}\n{card.Profile.Description}\n{FracturedKeyword}"
        : $"{card.Profile.Name}\n{card.Profile.Description}";
}
