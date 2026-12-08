using AstralBreach.Domain.Content.Promotions;
using AstralBreach.Domain.Primitives;
using static AstralBreach.Client.Presentation.FigureText;

namespace AstralBreach.Client.Presentation;

/// <summary>The standard words of the bonuses a promotion unlocks, for a unit whose data states none of its own.</summary>
public static class TierBonusText
{
    /// <summary>The Veteran bonus <paramref name="bonus"/>, as the tier 2 summary.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="bonus"/> is not a known kind of Veteran bonus.</exception>
    public static string Veteran(VeteranBonus bonus) => $"{PromotionStageText.Named(PromotionStage.Veteran)}: " + bonus.Kind switch
    {
        VeteranBonusKind.Thorns => $"+{Amount(bonus.Whole)} Thorns",
        VeteranBonusKind.Leech => $"+{Percent(bonus.Fraction)}% Leech",
        VeteranBonusKind.Range => $"+{Amount(bonus.Whole)} Range",
        VeteranBonusKind.ExecuteThreshold => $"+{Percent(bonus.Fraction)}% Execute Threshold",
        VeteranBonusKind.Haste => $"+{Figure(bonus.Fraction)} Haste",
        VeteranBonusKind.MaxHp => $"+{Amount(bonus.Whole)} Max HP",
        _ => throw new ArgumentOutOfRangeException(nameof(bonus), bonus.Kind, "Undefined Veteran bonus kind.")
    };

    /// <summary>The Apex bonus <paramref name="bonus"/>, as the tier 3 summary: the Apex Surge trigger it unlocks is described under its own text.</summary>
    public static string Apex(ApexBonus bonus) =>
        $"{PromotionStageText.Named(PromotionStage.Apex)}: +{PercentOver(bonus.AbilityMultiplier)}% Ability Power, +{Percent(bonus.CritChance)}% Crit Chance & +{Amount(bonus.Armor)} Armor";
}
