using AstralBreach.Domain.Content.Stats;

namespace AstralBreach.Domain.Content;

public readonly record struct UnitStats(
    int MaxHp,
    int Attack,
    int Flux,
    double Haste,          // Attacks per second (e.g., 1.0 = 1 attack every 20 ticks at 20Hz)
    int Armor,             // Flat mitigation vs Kinetic damage
    int MaxMana,           // 0 means unit has no active mana cast
    double ManaRegen,      // Passive mana per second
    double CritChance,     // 0.0 to 1.0
    double CritMultiplier, // e.g., 1.5
    double Leech,          // 0.0 to 1.0 (% of damage dealt healed)
    int Range,             // Attack range in hexes
    int MoveTicks)         // Fixed ticks per hex step (0 or <=0 = immobile)
{
    public UnitStats WithPromotionBonus() => this with
    {
        MaxHp = (int)Math.Round(MaxHp * 1.45),
        Attack = (int)Math.Round(Attack * 1.35),
        Flux = (int)Math.Round(Flux * 1.35),
        Armor = Armor + 2,
        Haste = Math.Round(Haste * 1.10, 3)
    };

    public UnitStats WithEnchantment(CardEnchantmentDefinition enchantment)
    {
        ArgumentNullException.ThrowIfNull(enchantment);
        return this with
        {
            MaxHp = Math.Max(1, MaxHp + enchantment.BonusMaxHp),
            Attack = Math.Max(0, Attack + enchantment.BonusAttack),
            Flux = Math.Max(0, Flux + enchantment.BonusFlux),
            Armor = Math.Max(0, Armor + enchantment.BonusArmor),
            Haste = Haste <= 0.0 ? Haste : Math.Round(Math.Max(0.1, Haste + enchantment.BonusHaste), 3),
            Leech = Math.Clamp(Leech + enchantment.BonusLeech, 0.0, 0.95)
        };
    }

    public UnitStats WithCardUpgradeBonus(int upgradeLevel)
    {
        if (upgradeLevel <= 0)
        {
            return this;
        }

        double factor = 1.0 + (0.15 * upgradeLevel);
        return this with
        {
            MaxHp = (int)Math.Round(MaxHp * factor),
            Attack = Attack <= 0 ? 0 : (int)Math.Round(Attack * factor),
            Flux = Flux <= 0 ? 0 : (int)Math.Round(Flux * factor)
        };
    }

    public UnitStats WithItem(ItemDefinition item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return this with
        {
            MaxHp = Math.Max(1, MaxHp + item.BonusMaxHp),
            Attack = Math.Max(0, Attack + item.BonusAttack),
            Flux = Math.Max(0, Flux + item.BonusFlux),
            Armor = Math.Max(0, Armor + item.BonusArmor),
            Haste = Haste <= 0.0 ? Haste : Math.Round(Math.Max(0.1, Haste + item.BonusHaste), 3),
            CritChance = Math.Clamp(CritChance + item.BonusCritChance, 0.0, 1.0),
            Leech = Math.Clamp(Leech + item.BonusLeech, 0.0, 0.95),
            ManaRegen = MaxMana <= 0 ? ManaRegen : Math.Max(0.0, ManaRegen + item.BonusManaRegen)
        };
    }

    public UnitStats With(StatModifier modifier)
    {
        ArgumentNullException.ThrowIfNull(modifier);
        return this with
        {
            MaxHp = Math.Max(1, MaxHp + modifier.MaxHp),
            Attack = Math.Max(0, Attack + modifier.Attack),
            Flux = Math.Max(0, Flux + modifier.Flux),
            Armor = Math.Max(0, Armor + modifier.Armor),
            Haste = Haste <= 0.0 ? Haste : Math.Round(Math.Max(0.1, Haste + modifier.Haste), 3),
            Leech = Math.Clamp(Leech + modifier.Leech, 0.0, 0.95),
            Range = Math.Max(0, Range + modifier.Range)
        };
    }

    public UnitStats WithEquipmentTrigger(TriggerDefinition trigger)
    {
        ArgumentNullException.ThrowIfNull(trigger);
        return With(new StatModifier
        {
            MaxHp = trigger.BonusMaxHp,
            Attack = trigger.BonusAttack,
            Flux = trigger.BonusFlux,
            Armor = trigger.BonusArmor,
            Haste = trigger.BonusHaste,
            Leech = trigger.BonusLeech,
            Range = trigger.BonusRange
        });
    }
}
