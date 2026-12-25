using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content.Promotions;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Inspector;

/// <summary>
/// Turns a unit's tier, class and archetype into its ascension card, deriving Veteran and Apex text directly from
/// Domain promotion rules: unpromotable Commanders show no card.
/// </summary>
internal static class AscensionCardMapper
{
    /// <summary>
    /// The ascension card of a unit with <paramref name="loadout"/>; null for unpromotable Commanders at base tier.
    /// </summary>
    /// <exception cref="InvalidOperationException">A promoted unit has no tier bonus unlocked.</exception>
    public static DossierSubCardModel? Map(UnitLoadoutSnapshot loadout, UnitClass unitClass, MovementArchetype archetype) =>
        loadout.Stage switch
        {
            PromotionStage.Base => unitClass == UnitClass.Commander ? null : Preview(archetype),
            PromotionStage.Veteran or PromotionStage.Apex or PromotionStage.PastApex => Ascended(loadout),
            _ => throw new ArgumentOutOfRangeException(nameof(loadout), loadout.Stage, "Undefined promotion stage.")
        };

    private static DossierSubCardModel Ascended(UnitLoadoutSnapshot loadout)
    {
        string unlocked = UnlockedText(loadout.UnlockedTierBonuses)
            ?? throw new InvalidOperationException($"The tier {loadout.Tier} unit has no tier bonus unlocked, though every promotion unlocks one.");
        return loadout.Stage switch
        {
            PromotionStage.Veteran => DossierSubCardModel.Titled(
                UnitDossierText.VeteranAscension,
                UnitDossierText.UnlockedAndNext(unlocked, TierBonusText.ApexBody(ApexBonus.Standard)),
                AstralPalette.ForgeMoltenGold),
            PromotionStage.Apex or PromotionStage.PastApex => DossierSubCardModel.Titled(
                UnitDossierText.ApexAscension, unlocked, AstralPalette.TierApexGold),
            _ => throw new ArgumentOutOfRangeException(nameof(loadout), loadout.Stage, "Only a promoted unit has an ascension to show.")
        };
    }

    private static string? UnlockedText(UnlockedTierBonuses unlocked)
    {
        if (unlocked.Veteran is not VeteranBonus veteran)
        {
            return null;
        }

        string veteranText = TierBonusText.Veteran(veteran);
        return unlocked.Apex is ApexBonus apex
            ? $"{veteranText} | {TierBonusText.Apex(apex)}"
            : veteranText;
    }

    private static DossierSubCardModel Preview(MovementArchetype archetype)
    {
        string body = $"{TierBonusText.Veteran(VeteranBonus.For(archetype))}\n{TierBonusText.Apex(ApexBonus.Standard)}";
        return DossierSubCardModel.Titled(UnitDossierText.AscensionPreview, body, AstralPalette.TextSecondary);
    }
}
