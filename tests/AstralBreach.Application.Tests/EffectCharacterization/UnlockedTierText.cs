using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Promotions;
using System.Globalization;

namespace AstralBreach.Application.Tests.EffectCharacterization;

/// <summary>
/// What the recorder writes for a unit's unlocked tier bonuses: the unit's own summaries where its data states them, the
/// standard wording of each bonus where it doesn't. The recorded text is the characterization's fixed point; the game's
/// own wording is the client's and is tested there.
/// </summary>
internal static class UnlockedTierText
{
    public static string Of(UnlockedTierBonuses unlocked, UnitPromotionPath promotion)
    {
        if (unlocked.Veteran is not VeteranBonus veteran)
        {
            return "-";
        }

        string veteranText = Stated(promotion.Tier2BonusSummary) ?? VeteranText(veteran);
        return unlocked.Apex is ApexBonus apex ? $"{veteranText} | {Stated(promotion.Tier3BonusSummary) ?? ApexText(apex)}" : veteranText;
    }

    private static string? Stated(string? summary) => string.IsNullOrWhiteSpace(summary) ? null : summary;

    private static string Percent(double fraction) => Math.Round(fraction * 100).ToString(CultureInfo.InvariantCulture);

    private static string VeteranText(VeteranBonus bonus) => "★★ Veteran: " + bonus.Kind switch
    {
        VeteranBonusKind.Thorns => $"+{bonus.Amount:0} Thorns",
        VeteranBonusKind.Leech => $"+{Percent(bonus.Amount)}% Leech",
        VeteranBonusKind.Range => $"+{bonus.Amount:0} Range",
        VeteranBonusKind.ExecuteThreshold => $"+{Percent(bonus.Amount)}% Execute Threshold",
        VeteranBonusKind.Haste => "+" + bonus.Amount.ToString("0.##", CultureInfo.InvariantCulture) + " Haste",
        VeteranBonusKind.MaxHp => $"+{bonus.Amount:0} Max HP",
        _ => throw new ArgumentOutOfRangeException(nameof(bonus), bonus.Kind, "Undefined Veteran bonus kind.")
    };

    private static string ApexText(ApexBonus bonus) =>
        $"★★★ Apex: +{Percent(bonus.AbilityMultiplier - 1.0)}% Ability Power, +{Percent(bonus.CritChance)}% Crit Chance & +{bonus.Armor} Armor";
}
