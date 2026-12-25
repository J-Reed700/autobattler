using AstralBreach.Domain.Content.Stats;

namespace AstralBreach.Domain.Content;

/// <summary>A unit's stats: its hull, how it strikes, its armor and mana, and how far it reaches and how fast it moves.</summary>
/// <param name="MaxHp">The unit's most HP.</param>
/// <param name="Offense">How hard and how often the unit strikes.</param>
/// <param name="Armor">The flat damage the unit shrugs off each Kinetic hit.</param>
/// <param name="Mana">How much mana fills the unit's cast, and how fast.</param>
/// <param name="Leech">The share, from 0 to 0.95, of the damage the unit deals that heals it.</param>
/// <param name="Range">How far, in hexes, the unit attacks.</param>
/// <param name="MoveTicks">The ticks the unit takes to step one hex; 0 or less for a unit that never moves.</param>
public readonly record struct UnitStats(
    int MaxHp,
    UnitOffense Offense,
    int Armor,
    UnitMana Mana,
    double Leech,
    int Range,
    int MoveTicks)
{
    /// <summary>The largest share of the damage it deals that a stat change lets heal a unit.</summary>
    private const double MaxLeech = 0.95;

    /// <summary>What a promotion multiplies the unit's Max HP by.</summary>
    public const double PromotionMaxHpMultiplier = 1.45;

    /// <summary>What a promotion multiplies the unit's attack and Flux by.</summary>
    public const double PromotionOffenseMultiplier = 1.35;

    /// <summary>What a promotion multiplies the unit's Haste by.</summary>
    public const double PromotionHasteMultiplier = 1.10;

    /// <summary>The armor a promotion adds.</summary>
    public const int PromotionArmor = 2;

    /// <summary>What each card upgrade level adds to Max HP, Attack, and Flux.</summary>
    public const double CardUpgradeStatStep = 0.15;

    /// <summary>Whether the leech is in its range, from 0 to 0.95, as a stat change keeps it.</summary>
    public bool IsLeechInRange => Leech is >= 0.0 and <= MaxLeech;

    /// <summary>Whether the unit has a mana pool that fills toward an active cast.</summary>
    public bool HasManaPool => Mana.HasPool;

    public UnitStats WithPromotionBonus() => this with
    {
        MaxHp = (int)Math.Round(MaxHp * PromotionMaxHpMultiplier),
        Offense = Offense with
        {
            Attack = (int)Math.Round(Offense.Attack * PromotionOffenseMultiplier),
            Flux = (int)Math.Round(Offense.Flux * PromotionOffenseMultiplier),
            Haste = UnitOffense.RoundHaste(Offense.Haste * PromotionHasteMultiplier)
        },
        Armor = Armor + PromotionArmor
    };

    /// <exception cref="ArgumentOutOfRangeException"><paramref name="upgradeLevel"/> is not a valid card upgrade level.</exception>
    public UnitStats WithCardUpgradeBonus(int upgradeLevel)
    {
        CardUpgradeLevel.Require(upgradeLevel, nameof(upgradeLevel));
        if (upgradeLevel == 0)
        {
            return this;
        }

        double factor = 1.0 + (CardUpgradeStatStep * upgradeLevel);
        return this with
        {
            MaxHp = (int)Math.Round(MaxHp * factor),
            Offense = Offense with
            {
                Attack = Offense.Attack <= 0 ? 0 : (int)Math.Round(Offense.Attack * factor),
                Flux = Offense.Flux <= 0 ? 0 : (int)Math.Round(Offense.Flux * factor)
            }
        };
    }

    /// <summary>
    /// The stats with <paramref name="modifier"/>'s bonuses added, whether a buff or the bonuses of an item, an
    /// enchantment or an attached trigger. A unit keeps at least 1 HP, and armor and range never fall below none.
    /// </summary>
    public UnitStats With(StatModifier modifier) => this with
    {
        MaxHp = Math.Max(1, MaxHp + modifier.MaxHp),
        Offense = Offense.With(modifier),
        Armor = Math.Max(0, Armor + modifier.Armor),
        Mana = Mana.WithRegenBonus(modifier.ManaRegen),
        Leech = Math.Clamp(Leech + modifier.Leech, 0.0, MaxLeech),
        Range = Math.Max(0, Range + modifier.Range)
    };
}
