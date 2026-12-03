using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Promotions;

namespace AstralBreach.Client.Scenes.UI.Inspector;

/// <summary>
/// Turns a unit's tier and promotion path into its ascension card: from tier 2, what its promotions unlocked (and, for a
/// Veteran, what Apex adds next); below it, a preview of both tiers.
/// </summary>
internal static class AscensionCardMapper
{
    /// <summary>
    /// The ascension card of a unit with <paramref name="loadout"/>; null when a tier 1 unit's path says nothing to
    /// preview.
    /// </summary>
    /// <exception cref="InvalidOperationException">A promoted unit has no tier bonus unlocked.</exception>
    public static DossierSubCardModel? Map(UnitLoadoutSnapshot loadout, UnitPromotionPath promotion) =>
        loadout.Tier >= 2 ? Ascended(loadout, promotion) : Preview(promotion);

    private static DossierSubCardModel Ascended(UnitLoadoutSnapshot loadout, UnitPromotionPath promotion)
    {
        int tier = loadout.Tier;
        string unlocked = UnlockedText(loadout.UnlockedTierBonuses, promotion)
            ?? throw new InvalidOperationException($"The tier {tier} unit has no tier bonus unlocked, though every promotion unlocks one.");
        string? apexNext = tier == 2 ? Stated(promotion.Tier3BonusSummary) : null;
        string body = apexNext is null ? unlocked : UnitDossierText.UnlockedAndNext(unlocked, apexNext);
        return tier >= 3
            ? DossierSubCardModel.Titled(UnitDossierText.ApexAscension, body, AstralPalette.TierApexGold)
            : DossierSubCardModel.Titled(UnitDossierText.VeteranAscension, body, AstralPalette.ForgeMoltenGold);
    }

    // What the promotions unlocked, in the unit's own words where its data gives them and the standard words where it doesn't.
    private static string? UnlockedText(UnlockedTierBonuses unlocked, UnitPromotionPath promotion)
    {
        if (unlocked.Veteran is not VeteranBonus veteran)
        {
            return null;
        }

        string veteranText = Stated(promotion.Tier2BonusSummary) ?? TierBonusText.Veteran(veteran);
        return unlocked.Apex is ApexBonus apex
            ? $"{veteranText} | {Stated(promotion.Tier3BonusSummary) ?? TierBonusText.Apex(apex)}"
            : veteranText;
    }

    // Tier 1 unit: show next Tier Ascension preview if defined on the unit
    private static DossierSubCardModel? Preview(UnitPromotionPath promotion)
    {
        List<string> previewLines = [];
        if (Stated(promotion.Tier2BonusSummary) is string veteran)
        {
            previewLines.Add(UnitDossierText.VeteranPreview(veteran));
        }

        if (Stated(promotion.Tier3BonusSummary) is string apex)
        {
            previewLines.Add(UnitDossierText.ApexPreview(apex));
        }

        return previewLines.Count > 0
            ? DossierSubCardModel.Titled(UnitDossierText.AscensionPreview, string.Join("\n", previewLines), AstralPalette.TextSecondary)
            : null;
    }

    private static string? Stated(string? summary) => string.IsNullOrWhiteSpace(summary) ? null : summary;
}
