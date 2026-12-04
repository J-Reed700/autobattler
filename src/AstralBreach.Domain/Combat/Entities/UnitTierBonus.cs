using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Promotions;
using AstralBreach.Domain.Content.Stats;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Entities;

/// <summary>
/// What a unit gains on reaching a tier beyond the flat promotion bonus: the Veteran bonus of its movement archetype at
/// the Veteran stage and the Apex bonus at the Apex stage. A pure rule; <see cref="Unit.Promote"/> applies the result to its own state,
/// and <see cref="BaselineAt"/> takes the same steps to work out the stats a tier gives a unit.
/// A bonus to stats is a stat change like any other, so it keeps to the same bounds.
/// </summary>
/// <param name="StatsAfter">The unit's stats after the tier's bonus.</param>
/// <param name="ThornsGained">Thorns the unit gains (a delta).</param>
/// <param name="ExecuteThresholdAfter">The unit's execute threshold after the bonus.</param>
internal readonly record struct UnitTierBonus(
    UnitStats StatsAfter,
    int ThornsGained,
    double ExecuteThresholdAfter)
{
    private const double PastApexAbilityMultiplier = 1.60;

    /// <summary>The multiplier a unit of <paramref name="tier"/> applies to its ability damage and healing.</summary>
    public static double AbilityMultiplierAt(int tier) => PromotionTiers.StageOf(tier) switch
    {
        PromotionStage.Base or PromotionStage.Veteran => 1.0,
        PromotionStage.Apex => ApexBonus.Standard.AbilityMultiplier,
        PromotionStage.PastApex => PastApexAbilityMultiplier,
        var stage => throw new ArgumentOutOfRangeException(nameof(tier), stage, "Undefined promotion stage.")
    };

    /// <summary>
    /// What a unit of <paramref name="definition"/> with <paramref name="stats"/> gains on its promotion to
    /// <paramref name="tier"/>: the flat promotion bonus, then the bonus of the tier it reaches.
    /// </summary>
    public static UnitTierBonus OnPromotionTo(int tier, UnitDefinition definition, UnitStats stats, double executeThresholdPercent) =>
        For(tier, definition, stats.WithPromotionBonus(), executeThresholdPercent);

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
            stats = OnPromotionTo(reached, definition, stats, executeThresholdPercent: 0.0).StatsAfter;
        }

        return stats;
    }

    /// <summary>The bonuses a unit of <paramref name="definition"/> has unlocked by reaching <paramref name="tier"/>.</summary>
    public static UnlockedTierBonuses UnlockedAt(int tier, UnitDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);
        VeteranBonus veteran = VeteranBonus.For(definition.Profile.MovementArchetype);
        return PromotionTiers.StageOf(tier) switch
        {
            PromotionStage.Base => new UnlockedTierBonuses(null, null),
            PromotionStage.Veteran => new UnlockedTierBonuses(veteran, null),
            PromotionStage.Apex or PromotionStage.PastApex => new UnlockedTierBonuses(veteran, ApexBonus.Standard),
            var stage => throw new ArgumentOutOfRangeException(nameof(tier), stage, "Undefined promotion stage.")
        };
    }

    private static UnitTierBonus For(int tier, UnitDefinition definition, UnitStats stats, double executeThresholdPercent)
    {
        var unchanged = new UnitTierBonus(stats, 0, executeThresholdPercent);
        return PromotionTiers.StageOf(tier) switch
        {
            PromotionStage.Base or PromotionStage.PastApex => unchanged,
            PromotionStage.Veteran => Veteran(VeteranBonus.For(definition.Profile.MovementArchetype), unchanged),
            PromotionStage.Apex => Apex(ApexBonus.Standard, unchanged),
            var stage => throw new ArgumentOutOfRangeException(nameof(tier), stage, "Undefined promotion stage.")
        };
    }

    private static UnitTierBonus Veteran(VeteranBonus veteran, UnitTierBonus current) => veteran.Kind switch
    {
        VeteranBonusKind.Thorns => current with { ThornsGained = veteran.Whole },
        VeteranBonusKind.Leech => current.Gaining(new StatModifier { Leech = veteran.Fraction }),
        VeteranBonusKind.Range => current.Gaining(new StatModifier { Range = veteran.Whole }),
        VeteranBonusKind.ExecuteThreshold => current with
        {
            ExecuteThresholdAfter = Math.Min(ItemPassives.MaxExecuteThreshold, current.ExecuteThresholdAfter + veteran.Fraction)
        },
        VeteranBonusKind.Haste => current.Gaining(new StatModifier { Haste = veteran.Fraction }),
        VeteranBonusKind.MaxHp => current.Gaining(new StatModifier { MaxHp = veteran.Whole }),
        _ => throw new ArgumentOutOfRangeException(nameof(veteran), veteran.Kind, "Undefined Veteran bonus kind.")
    };

    private static UnitTierBonus Apex(ApexBonus apex, UnitTierBonus current) =>
        current.Gaining(new StatModifier { CritChance = apex.CritChance, Armor = apex.Armor });

    /// <summary>This bonus with <paramref name="gain"/> added to the stats after it.</summary>
    private UnitTierBonus Gaining(StatModifier gain) => this with { StatsAfter = StatsAfter.With(gain) };
}
