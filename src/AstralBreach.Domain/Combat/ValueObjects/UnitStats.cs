using AstralBreach.Domain.Items;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Combat.ValueObjects;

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

    public UnitStats WithCombatBuff(
        int bonusAttack = 0,
        int bonusFlux = 0,
        int bonusArmor = 0,
        double bonusHaste = 0.0,
        int bonusMaxHp = 0) => this with
    {
        MaxHp = Math.Max(1, MaxHp + bonusMaxHp),
        Attack = Math.Max(0, Attack + bonusAttack),
        Flux = Math.Max(0, Flux + bonusFlux),
        Armor = Math.Max(0, Armor + bonusArmor),
        Haste = Haste <= 0.0 ? Haste : Math.Round(Math.Max(0.1, Haste + bonusHaste), 3)
    };

    public UnitStats WithEquipmentTrigger(TriggerDefinition trigger)
    {
        ArgumentNullException.ThrowIfNull(trigger);
        return this with
        {
            MaxHp = Math.Max(1, MaxHp + trigger.BonusMaxHp),
            Attack = Math.Max(0, Attack + trigger.BonusAttack),
            Flux = Math.Max(0, Flux + trigger.BonusFlux),
            Armor = Math.Max(0, Armor + trigger.BonusArmor),
            Haste = Haste <= 0.0 ? Haste : Math.Round(Math.Max(0.1, Haste + trigger.BonusHaste), 3),
            Leech = Math.Clamp(Leech + trigger.BonusLeech, 0.0, 0.95),
            Range = Math.Max(0, Range + trigger.BonusRange)
        };
    }
}

public readonly record struct DamageResult(
    int RawAmount,
    int FinalAmount,
    int ShieldAbsorbed,
    int HpDamage,
    bool WasCritical,
    bool KilledTarget);

public sealed record EffectSpec(
    string EffectKey,
    int Amount = 0,
    double FluxScaling = 0.0,
    int Radius = 0,
    int Range = 0,
    StatusType? Status = null,
    int StatusStacks = 0,
    DamageType DamageType = DamageType.Flux,
    UnitDefId? SummonUnitDefId = null,
    AugmentDefId? AugmentDefId = null);

public sealed record AbilityDefinition(
    AbilityDefId Id,
    string Name,
    string Description,
    IReadOnlyList<EffectSpec> Effects);

public sealed record TriggerDefinition(
    AugmentDefId Id,
    string Name,
    string Description,
    string EventKind,         // e.g. "AbilityCast", "ShieldGained", "UnitDied", "AttackExecuted", "PulseStarted"
    TriggerPriority Priority,
    bool OwnerOnly,           // True if only fires when event actor == owner unit
    bool AlliedOnly,          // True if fires for any allied unit
    IReadOnlyList<EffectSpec> Effects,
    string SlotCategory = "Augment",
    int BonusMaxHp = 0,
    int BonusAttack = 0,
    int BonusFlux = 0,
    int BonusArmor = 0,
    double BonusHaste = 0.0,
    double BonusLeech = 0.0,
    int BonusRange = 0,
    int BonusThorns = 0,
    int GrantShieldOnAttach = 0,
    bool PromotesTargetOnAttach = false);

public sealed record UnitDefinition(
    UnitDefId Id,
    string Name,
    UnitClass UnitClass,
    MovementArchetype MovementArchetype,
    TargetingPriority TargetingPriority,
    UnitStats BaseStats,
    bool Reforming,
    AbilityDefinition? ActiveAbility = null,
    IReadOnlyList<TriggerDefinition>? InnateTriggers = null,
    IReadOnlyList<UnitTrait>? Traits = null,
    bool IsLegendaryHero = false,
    int CommandPhaseEnergyBonus = 0,
    AugmentDefId? Tier2UnlockTriggerId = null,
    string? Tier2BonusSummary = null,
    string? Tier3BonusSummary = null);

public sealed record EnemySpawnSpec(
    UnitDefId UnitDefId,
    int Col,
    int Row,
    int SpawnPulse = 1);

public sealed record EncounterDefinition(
    EncounterDefId Id,
    string Name,
    bool IsBossEncounter,
    IReadOnlyList<EnemySpawnSpec> Spawns,
    EncounterTier Tier = EncounterTier.Skirmish,
    int ActNumber = 1);

public sealed record RelicPassiveModifiers(
    int BonusEnergyPerPhase = 0,
    int BonusDrawPerPhase = 0,
    int BonusMaxEnergy = 0,
    bool PreserveUnspentEnergy = false,
    int StartingCommanderShield = 0,
    int FirstKillEnergyBankPerPulse = 0,
    bool RefundFirstAugmentPerBattle = false,
    double ShopDiscountPercent = 0.0,
    bool UpgradeDraftedUnits = false,
    int StartingStars = 0,
    int StartingConduit = 0,
    int ConduitOnPolarityShift = 0);

public sealed record RelicDefinition(
    RelicDefId Id,
    string Name,
    string Description,
    TriggerDefinition? Trigger = null,
    RelicRarity Rarity = RelicRarity.Common,
    string FactionTag = "neutral",
    RelicPassiveModifiers? Modifiers = null);
