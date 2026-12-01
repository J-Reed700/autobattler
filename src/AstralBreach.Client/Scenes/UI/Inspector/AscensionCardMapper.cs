using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;

namespace AstralBreach.Client.Scenes.UI.Inspector;

/// <summary>
/// Turns a unit's tier and promotion path into its ascension card: from tier 2, what its tier unlocked (and, for a
/// Veteran, what Apex adds next); below it, a preview of both tiers.
/// </summary>
internal static class AscensionCardMapper
{
    /// <summary>The ascension card of a unit with <paramref name="loadout"/>; null when its path says nothing to show.</summary>
    public static DossierSubCardModel? Map(UnitLoadoutSnapshot loadout, UnitPromotionPath promotion) =>
        loadout.Tier >= 2 ? Ascended(loadout, promotion) : Preview(promotion);

    private static DossierSubCardModel? Ascended(UnitLoadoutSnapshot loadout, UnitPromotionPath promotion)
    {
        int tier = loadout.Tier;
        string? apex = Stated(promotion.Tier3BonusSummary);
        string? unlocked = Stated(loadout.UnlockedTierSummary) ?? (tier >= 3 ? apex : null) ?? Stated(promotion.Tier2BonusSummary);
        string? apexNext = tier == 2 ? apex : null;
        if (unlocked is null)
        {
            return apexNext is null ? null : DossierSubCardModel.Titled(UnitDossierText.NextAscension, apexNext, AstralPalette.TierApexGold);
        }

        string body = apexNext is null ? unlocked : UnitDossierText.UnlockedAndNext(unlocked, apexNext);
        return tier >= 3
            ? DossierSubCardModel.Titled(UnitDossierText.ApexAscension, body, AstralPalette.TierApexGold)
            : DossierSubCardModel.Titled(UnitDossierText.VeteranAscension, body, AstralPalette.ForgeMoltenGold);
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
