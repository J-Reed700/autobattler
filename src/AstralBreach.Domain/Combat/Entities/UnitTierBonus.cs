using System.Globalization;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Entities;

/// <summary>
/// What a unit gains on reaching a tier beyond the flat promotion bonus: the Veteran bonus of its movement archetype at
/// tier 2 and the Apex bonus at tier 3. A pure rule; <see cref="Unit.Promote"/> applies the result to its own state.
/// The summaries shown to the player are built from the same constants the bonuses use.
/// </summary>
/// <param name="StatsAfter">The unit's stats after the tier's bonus.</param>
/// <param name="ThornsGained">Thorns the unit gains (a delta).</param>
/// <param name="ExecuteThresholdAfter">The unit's execute threshold after the bonus.</param>
/// <param name="SummaryAfter">The unlocked-tier summary after the bonus.</param>
internal readonly record struct UnitTierBonus(
    UnitStats StatsAfter,
    int ThornsGained,
    double ExecuteThresholdAfter,
    string? SummaryAfter)
{
    private const int VeteranThorns = 6;
    private const double VeteranLeech = 0.12;
    private const double LeechCap = 0.95;
    private const int VeteranRange = 1;
    private const double VeteranExecuteThreshold = 0.15;
    private const double ExecuteThresholdCap = 0.35;
    private const double VeteranHaste = 0.15;
    private const int VeteranAnchorMaxHp = 25;

    private const double ApexCritChance = 0.10;
    private const int ApexArmor = 2;
    private const double ApexAbilityMultiplier = 1.35;
    private const double TierFourAbilityMultiplier = 1.60;

    /// <summary>
    /// What the Apex stats give, in words. The Apex Surge trigger it unlocks is shown to the player under its own
    /// description, so this text states only the multiplier and the stats.
    /// </summary>
    private static readonly string DefaultApexSummary =
        $"★★★ Apex: +{Percent(ApexAbilityMultiplier - 1.0)}% Ability Power, +{Percent(ApexCritChance)}% Crit Chance & +{ApexArmor} Armor";

    /// <summary>The multiplier a unit of <paramref name="tier"/> applies to its ability damage and healing.</summary>
    public static double AbilityMultiplierAt(int tier) =>
        tier >= 4 ? TierFourAbilityMultiplier : tier == 3 ? ApexAbilityMultiplier : 1.0;

    public static UnitTierBonus For(
        int tier,
        UnitDefinition definition,
        UnitStats stats,
        double executeThresholdPercent,
        string? summary)
    {
        var unchanged = new UnitTierBonus(stats, 0, executeThresholdPercent, summary);
        return tier switch
        {
            2 => Veteran(definition, unchanged),
            3 => Apex(definition, unchanged),
            _ => unchanged
        };
    }

    private static UnitTierBonus Veteran(UnitDefinition definition, UnitTierBonus current)
    {
        UnitStats stats = current.StatsAfter;
        (UnitTierBonus bonus, string defaultSummary) = definition.MovementArchetype switch
        {
            MovementArchetype.Bulwark => (
                current with { ThornsGained = VeteranThorns },
                $"★★ Veteran: +{VeteranThorns} Thorns"),
            MovementArchetype.Vanguard => (
                current with { StatsAfter = stats with { Leech = Math.Clamp(stats.Leech + VeteranLeech, 0.0, LeechCap) } },
                $"★★ Veteran: +{Percent(VeteranLeech)}% Leech"),
            MovementArchetype.Skirmisher => (
                current with { StatsAfter = stats with { Range = Math.Max(1, stats.Range + VeteranRange) } },
                $"★★ Veteran: +{VeteranRange} Range"),
            MovementArchetype.PhaseStalker => (
                current with
                {
                    ExecuteThresholdAfter = Math.Min(ExecuteThresholdCap, current.ExecuteThresholdAfter + VeteranExecuteThreshold)
                },
                $"★★ Veteran: +{Percent(VeteranExecuteThreshold)}% Execute Threshold"),
            MovementArchetype.Swarm => (
                current with { StatsAfter = stats with { Haste = stats.Haste <= 0.0 ? stats.Haste : Math.Round(stats.Haste + VeteranHaste, 3) } },
                $"★★ Veteran: +{VeteranHaste.ToString("0.##", CultureInfo.InvariantCulture)} Haste"),
            MovementArchetype.Anchor => (
                current with { StatsAfter = stats with { MaxHp = stats.MaxHp + VeteranAnchorMaxHp } },
                $"★★ Veteran: +{VeteranAnchorMaxHp} Max HP"),
            _ => throw new ArgumentOutOfRangeException(nameof(definition), definition.MovementArchetype, "Undefined movement archetype.")
        };

        return bonus with
        {
            SummaryAfter = string.IsNullOrWhiteSpace(definition.Tier2BonusSummary) ? defaultSummary : definition.Tier2BonusSummary
        };
    }

    private static UnitTierBonus Apex(UnitDefinition definition, UnitTierBonus current)
    {
        string apexText = string.IsNullOrWhiteSpace(definition.Tier3BonusSummary)
            ? DefaultApexSummary
            : definition.Tier3BonusSummary;

        return current with
        {
            StatsAfter = current.StatsAfter with
            {
                CritChance = Math.Clamp(current.StatsAfter.CritChance + ApexCritChance, 0.0, 1.0),
                Armor = current.StatsAfter.Armor + ApexArmor
            },
            SummaryAfter = string.IsNullOrWhiteSpace(current.SummaryAfter) ? apexText : $"{current.SummaryAfter} | {apexText}"
        };
    }

    private static int Percent(double fraction) => (int)Math.Round(fraction * 100.0);
}
