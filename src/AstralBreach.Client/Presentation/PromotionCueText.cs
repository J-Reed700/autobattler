using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// The words of the battle moment a unit reaching Apex shows, built on <see cref="PromotionStageText"/>. The Veteran
/// moment reads as the dossier's own title for the tier, <see cref="UnitDossierText.VeteranAscension"/>.
/// </summary>
public static class PromotionCueText
{
    /// <summary>The moment a unit reaches Apex.</summary>
    public static string ApexOverdrive { get; } = $"{PromotionStageText.Named(PromotionStage.Apex).ToUpperInvariant()} OVERDRIVE";
}
