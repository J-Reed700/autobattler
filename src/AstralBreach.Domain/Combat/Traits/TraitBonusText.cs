using static AstralBreach.Domain.Content.WholeFigureText;

namespace AstralBreach.Domain.Combat.Traits;

/// <summary>The layout every trait's bonus text shares, around figures written by <see cref="Content.WholeFigureText"/>.</summary>
internal static class TraitBonusText
{
    /// <summary>The text for a trait below its first tier: what each tier grants, after the unit count that reaches it.</summary>
    public static string Preview(string tier1, string tier2) =>
        $"({Amount(TraitSynergyService.Tier1Threshold)}) {tier1}  ({Amount(TraitSynergyService.Tier2Threshold)}) {tier2}";
}
