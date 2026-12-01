using System.Globalization;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Stats;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Entities;

/// <summary>
/// What a unit gains on reaching a tier beyond the flat promotion bonus: the Veteran bonus of its movement archetype at
/// tier 2 and the Apex bonus at tier 3. A pure rule; <see cref="Unit.Promote"/> applies the result to its own state,
/// and <see cref="BaselineAt"/> takes the same steps to work out the stats a tier gives a unit.
/// A bonus to stats is a stat change like any other, so it keeps to the same bounds. The summaries shown to the
/// player are built from the same constants the bonuses use.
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

    /// <summary>
    /// What a unit of <paramref name="definition"/> with <paramref name="stats"/> gains on its promotion to
    /// <paramref name="tier"/>: the flat promotion bonus, then the bonus of the tier it reaches.
    /// </summary>
    public static UnitTierBonus OnPromotionTo(
        int tier,
        UnitDefinition definition,
        UnitStats stats,
        double executeThresholdPercent,
        string? summary) =>
        For(tier, definition, stats.WithPromotionBonus(), executeThresholdPercent, summary);

    /// <summary>
    /// The stats a unit of <paramref name="definition"/> has at <paramref name="tier"/> from promotion alone: its
    /// definition's base stats with each promotion's bonuses, before gear, sector scaling and anything a battle changes.
    /// </summary>
    public static UnitStats BaselineAt(int tier, UnitDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);
        UnitStats stats = definition.BaseStats;
        for (int reached = 2; reached <= tier; reached++)
        {
            stats = OnPromotionTo(reached, definition, stats, executeThresholdPercent: 0.0, summary: null).StatsAfter;
        }

        return stats;
    }

    private static UnitTierBonus For(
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
        (UnitTierBonus bonus, string defaultSummary) = definition.Profile.MovementArchetype switch
        {
            MovementArchetype.Bulwark => (
                current with { ThornsGained = VeteranThorns },
                $"★★ Veteran: +{VeteranThorns} Thorns"),
            MovementArchetype.Vanguard => (
                current.Gaining(new StatModifier { Leech = VeteranLeech }),
                $"★★ Veteran: +{Percent(VeteranLeech)}% Leech"),
            MovementArchetype.Skirmisher => (
                current.Gaining(new StatModifier { Range = VeteranRange }),
                $"★★ Veteran: +{VeteranRange} Range"),
            MovementArchetype.PhaseStalker => (
                current with
                {
                    ExecuteThresholdAfter = Math.Min(ExecuteThresholdCap, current.ExecuteThresholdAfter + VeteranExecuteThreshold)
                },
                $"★★ Veteran: +{Percent(VeteranExecuteThreshold)}% Execute Threshold"),
            MovementArchetype.Swarm => (
                current.Gaining(new StatModifier { Haste = VeteranHaste }),
                $"★★ Veteran: +{VeteranHaste.ToString("0.##", CultureInfo.InvariantCulture)} Haste"),
            MovementArchetype.Anchor => (
                current.Gaining(new StatModifier { MaxHp = VeteranAnchorMaxHp }),
                $"★★ Veteran: +{VeteranAnchorMaxHp} Max HP"),
            _ => throw new ArgumentOutOfRangeException(nameof(definition), definition.Profile.MovementArchetype, "Undefined movement archetype.")
        };

        return bonus with { SummaryAfter = definition.Promotion.Tier2SummaryOr(defaultSummary) };
    }

    private static UnitTierBonus Apex(UnitDefinition definition, UnitTierBonus current)
    {
        string apexText = definition.Promotion.Tier3SummaryOr(DefaultApexSummary);
        return current.Gaining(new StatModifier { CritChance = ApexCritChance, Armor = ApexArmor }) with
        {
            SummaryAfter = string.IsNullOrWhiteSpace(current.SummaryAfter) ? apexText : $"{current.SummaryAfter} | {apexText}"
        };
    }

    /// <summary>This bonus with <paramref name="gain"/> added to the stats after it.</summary>
    private UnitTierBonus Gaining(StatModifier gain) => this with { StatsAfter = StatsAfter.With(gain) };

    private static int Percent(double fraction) => (int)Math.Round(fraction * 100.0);
}
