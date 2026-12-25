using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

/// <summary>
/// Which enemy an encounter features, and how far promoted its art shows it: a boss further along the deeper the breach
/// and one stage more in an apex sector, and an elite's doctrine bearer promoted in an apex sector. Only the art
/// changes; an enemy's combat stats stay with sector and Breach Depth scaling.
/// </summary>
public static class EncounterTierRules
{
    /// <summary>The lowest Breach Depth at which a boss shows its Veteran art.</summary>
    public const int VeteranBossMinDepth = 2;

    /// <summary>The lowest Breach Depth at which a boss shows its Apex art.</summary>
    public const int ApexBossMinDepth = 4;

    /// <summary>
    /// Whether an enemy of <paramref name="unitClass"/> is the one an encounter of <paramref name="tier"/> features: a
    /// boss fight features its boss, an elite fight the enemy that bears its doctrine, and a skirmish none.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="tier"/> is not an <see cref="EncounterTier"/> member.</exception>
    public static bool Features(EncounterTier tier, UnitClass unitClass, bool bearsDoctrine) => tier switch
    {
        EncounterTier.Skirmish => false,
        EncounterTier.Elite => bearsDoctrine,
        EncounterTier.Boss => unitClass == UnitClass.Boss,
        _ => throw new ArgumentOutOfRangeException(nameof(tier), tier, "Undefined encounter tier.")
    };

    /// <summary>
    /// The enemy <paramref name="encounter"/> features and the stage its art shows, fought in <paramref name="actNumber"/>
    /// at <paramref name="breachDepth"/> in a sector under <paramref name="modifier"/>; none for a skirmish, or for an
    /// elite without a doctrine bearer.
    /// </summary>
    /// <exception cref="KeyNotFoundException">A spawn's unit is not in <paramref name="units"/>.</exception>
    public static FeaturedEnemy? FeaturedEnemyOf(
        EncounterDefinition encounter,
        IReadOnlyDictionary<UnitDefId, UnitDefinition> units,
        int actNumber,
        int breachDepth,
        SectorModifier modifier)
    {
        ArgumentNullException.ThrowIfNull(encounter);
        ArgumentNullException.ThrowIfNull(units);
        EnemySpawnSpec? featured = encounter.Spawns
            .FirstOrDefault(spawn => Features(encounter.Tier, units[spawn.UnitDefId].Profile.UnitClass, spawn.IsDoctrineBearer));
        return featured is null ? null : new FeaturedEnemy(featured.UnitDefId, FeaturedStage(encounter.Tier, actNumber, breachDepth, modifier));
    }

    /// <summary>
    /// The stage the art of the enemy an encounter of <paramref name="tier"/> features shows, fought in
    /// <paramref name="actNumber"/> at <paramref name="breachDepth"/> in a sector under <paramref name="modifier"/>.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The tier is a skirmish, which features no enemy, or a figure the tier's art reads is out of its range.
    /// </exception>
    public static PromotionStage FeaturedStage(EncounterTier tier, int actNumber, int breachDepth, SectorModifier modifier)
    {
        if (!BreachDepthModifiers.IsBreachDepth(breachDepth))
        {
            throw new ArgumentOutOfRangeException(nameof(breachDepth), breachDepth, $"{breachDepth} is not a breach depth; {BreachDepthModifiers.PlayedRange}.");
        }

        if (actNumber is < 1 or > 5)
        {
            throw new ArgumentOutOfRangeException(nameof(actNumber), actNumber, $"Act {actNumber} is outside playable acts 1 to 5.");
        }

        bool isApex = SectorModifierRules.For(modifier).IsApex;
        return tier switch
        {
            EncounterTier.Skirmish => throw new ArgumentOutOfRangeException(nameof(tier), tier, "A skirmish features no enemy."),
            EncounterTier.Elite => isApex ? ApexEliteBearerStage(actNumber) : PromotionStage.Base,
            EncounterTier.Boss => BossStage(breachDepth, isApex),
            _ => throw new ArgumentOutOfRangeException(nameof(tier), tier, "Undefined encounter tier.")
        };
    }

    // The doctrine bearer of an elite fought in an apex sector, by validated act (1..5): promoted once early on, and to Apex later.
    private static PromotionStage ApexEliteBearerStage(int actNumber) =>
        actNumber <= 2 ? PromotionStage.Veteran : PromotionStage.Apex;

    private static PromotionStage BossStage(int breachDepth, bool isApex)
    {
        PromotionStage atDepth = breachDepth < VeteranBossMinDepth ? PromotionStage.Base
            : breachDepth < ApexBossMinDepth ? PromotionStage.Veteran
            : PromotionStage.Apex;
        return isApex ? atDepth.PromotedOnceUpToApex() : atDepth;
    }
}
