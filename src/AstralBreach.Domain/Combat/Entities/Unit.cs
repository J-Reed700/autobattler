using AstralBreach.Domain.Combat.ValueObjects;
using AstralBreach.Domain.Items;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Combat.Entities;

/// <summary>
/// Core Combat Entity enforcing HP, Shield, Armor, Mana, Status, Promotion, and Escalation invariants.
/// </summary>
public sealed class Unit
{
    public const double OverloadDamageMultiplier = 1.20;
    public const double BlightHealingMultiplier = 0.65; // -35% healing & shielding
    public const double StasisSlowPerStack = 0.06;      // -6% haste & mana regen per stack

    private readonly List<TriggerDefinition> _attachedAugments = [];
    private readonly List<ItemDefinition> _equippedItems = [];

    public Unit(
        UnitId id,
        UnitDefinition definition,
        Faction faction,
        CardInstanceId? sourceCardId = null,
        int? startingHp = null,
        int? maxHpOverride = null,
        UnitStats? statsOverride = null)
    {
        ArgumentNullException.ThrowIfNull(definition);

        Id = id;
        Definition = definition;
        Faction = faction;
        SourceCardId = sourceCardId;
        Stats = statsOverride
            ?? (maxHpOverride.HasValue && maxHpOverride.Value > 0
                ? definition.BaseStats with { MaxHp = maxHpOverride.Value }
                : definition.BaseStats);
        CurrentHp = startingHp.HasValue
            ? Math.Clamp(startingHp.Value, 1, Stats.MaxHp)
            : Stats.MaxHp;
        Tier = 1;
    }

    public UnitId Id { get; }
    public UnitDefinition Definition { get; }
    public Faction Faction { get; }
    public CardInstanceId? SourceCardId { get; }

    public UnitStats Stats { get; private set; }
    public int Tier { get; private set; }
    public int CurrentHp { get; private set; }
    public int Shield { get; private set; }
    public double Mana { get; private set; }
    public double AttackCooldownTicks { get; set; }
    public int MoveCooldownTicks { get; set; }
    public int SkirmishDashCooldownTicks { get; set; }
    public bool HasPerformedOpeningBlink { get; set; }
    public double EscalationMultiplier { get; private set; } = 1.0;

    public StatusContainer Statuses { get; } = new();
    public IReadOnlyList<TriggerDefinition> AttachedAugments => _attachedAugments;
    public IReadOnlyList<ItemDefinition> EquippedItems => _equippedItems;
    public int ThornsDamage { get; private set; }
    public double ExecuteThresholdPercent { get; private set; }
    public double ApexAbilityMultiplier => Tier >= 4 ? 1.60 : Tier == 3 ? 1.35 : 1.0;
    public string? UnlockedTierSummary { get; private set; }
    public int ForgeCount { get; private set; }

    public bool IsAlive => CurrentHp > 0;
    public bool IsCommander => Definition.UnitClass == UnitClass.Commander;
    public bool IsChampion => Definition.UnitClass == UnitClass.Champion;
    public bool IsBoss => Definition.UnitClass == UnitClass.Boss;
    public bool IsLegendaryHero => Definition.IsLegendaryHero;
    public bool IsImmobile => Definition.MovementArchetype == MovementArchetype.Anchor || Stats.MoveTicks <= 0;

    public int EffectiveAttack => (int)Math.Max(1, Math.Round(Stats.Attack * EscalationMultiplier));
    public int EffectiveFlux => (int)Math.Max(0, Math.Round(Stats.Flux * EscalationMultiplier));

    public double EffectiveHaste
    {
        get
        {
            if (Statuses.IsFrozen)
            {
                return 0.0;
            }

            double slow = Math.Clamp(1.0 - (Statuses.GetStacks(StatusType.Stasis) * StasisSlowPerStack), 0.25, 1.0);
            return Math.Max(0.1, Stats.Haste * slow);
        }
    }

    public double EffectiveManaRegen
    {
        get
        {
            if (Statuses.IsFrozen || Stats.MaxMana <= 0)
            {
                return 0.0;
            }

            double slow = Math.Clamp(1.0 - (Statuses.GetStacks(StatusType.Stasis) * StasisSlowPerStack), 0.25, 1.0);
            return Stats.ManaRegen * slow;
        }
    }

    public bool CanCastAbility =>
        IsAlive &&
        !Statuses.IsFrozen &&
        Definition.ActiveAbility is not null &&
        Stats.MaxMana > 0 &&
        Mana >= Stats.MaxMana;

    public void SetEscalationMultiplier(double multiplier)
    {
        EscalationMultiplier = Math.Max(1.0, multiplier);
    }

    public void RecordForge() => ForgeCount++;

    public void ApplyEquipmentTriggerStats(TriggerDefinition trigger)
    {
        ArgumentNullException.ThrowIfNull(trigger);
        int oldMaxHp = Stats.MaxHp;
        Stats = Stats.WithEquipmentTrigger(trigger);
        int hpGain = Math.Max(0, Stats.MaxHp - oldMaxHp);
        if (IsAlive && hpGain > 0)
        {
            CurrentHp = Math.Min(Stats.MaxHp, CurrentHp + hpGain);
        }
        else if (CurrentHp > Stats.MaxHp)
        {
            CurrentHp = Stats.MaxHp;
        }

        if (trigger.BonusThorns > 0)
        {
            ThornsDamage += trigger.BonusThorns;
        }
    }

    public void Promote()
    {
        if (!IsAlive)
        {
            return;
        }

        int oldMaxHp = Stats.MaxHp;
        Stats = Stats.WithPromotionBonus();
        Tier++;
        int hpGain = Math.Max(0, Stats.MaxHp - oldMaxHp);
        CurrentHp = Math.Min(Stats.MaxHp, CurrentHp + hpGain);

        if (Tier == 2)
        {
            string defaultSummary;
            switch (Definition.MovementArchetype)
            {
                case MovementArchetype.Bulwark:
                    ThornsDamage += 6;
                    defaultSummary = "★★ Veteran: +6 Thorns";
                    break;
                case MovementArchetype.Vanguard:
                    Stats = Stats with { Leech = Math.Clamp(Stats.Leech + 0.12, 0.0, 0.95) };
                    defaultSummary = "★★ Veteran: +12% Leech";
                    break;
                case MovementArchetype.Skirmisher:
                    Stats = Stats with { Range = Math.Max(1, Stats.Range + 1) };
                    defaultSummary = "★★ Veteran: +1 Range";
                    break;
                case MovementArchetype.PhaseStalker:
                    ExecuteThresholdPercent = Math.Min(0.35, ExecuteThresholdPercent + 0.15);
                    defaultSummary = "★★ Veteran: +15% Execute Threshold";
                    break;
                case MovementArchetype.Swarm:
                    Stats = Stats with { Haste = Stats.Haste <= 0.0 ? Stats.Haste : Math.Round(Stats.Haste + 0.15, 3) };
                    defaultSummary = "★★ Veteran: +0.15 Haste";
                    break;
                case MovementArchetype.Anchor:
                    Stats = Stats with { MaxHp = Stats.MaxHp + 25 };
                    CurrentHp = Math.Min(Stats.MaxHp, CurrentHp + 25);
                    defaultSummary = "★★ Veteran: +25 Max HP";
                    break;
                default:
                    defaultSummary = "★★ Veteran";
                    break;
            }

            UnlockedTierSummary = string.IsNullOrWhiteSpace(Definition.Tier2BonusSummary)
                ? defaultSummary
                : Definition.Tier2BonusSummary;
        }
        else if (Tier == 3)
        {
            Stats = Stats with
            {
                CritChance = Math.Clamp(Stats.CritChance + 0.10, 0.0, 1.0),
                Armor = Stats.Armor + 2
            };

            string tier3Text = string.IsNullOrWhiteSpace(Definition.Tier3BonusSummary)
                ? "★★★ Apex: +35% Ability Power & +25 Mana/Pulse"
                : Definition.Tier3BonusSummary;

            UnlockedTierSummary = string.IsNullOrWhiteSpace(UnlockedTierSummary)
                ? tier3Text
                : $"{UnlockedTierSummary} | {tier3Text}";
        }
    }

    public void ApplyEnchantmentStats(CardEnchantmentDefinition enchantment)
    {
        ArgumentNullException.ThrowIfNull(enchantment);
        int oldMaxHp = Stats.MaxHp;
        Stats = Stats.WithEnchantment(enchantment);
        int hpGain = Math.Max(0, Stats.MaxHp - oldMaxHp);
        if (IsAlive && hpGain > 0)
        {
            CurrentHp = Math.Min(Stats.MaxHp, CurrentHp + hpGain);
        }
    }

    public void ApplyCardUpgradeStats(int upgradeLevel)
    {
        if (upgradeLevel <= 0)
        {
            return;
        }

        int oldMaxHp = Stats.MaxHp;
        Stats = Stats.WithCardUpgradeBonus(upgradeLevel);
        int hpGain = Math.Max(0, Stats.MaxHp - oldMaxHp);
        if (IsAlive && hpGain > 0)
        {
            CurrentHp = Math.Min(Stats.MaxHp, CurrentHp + hpGain);
        }
    }

    public void AttachAugment(TriggerDefinition augment)
    {
        ArgumentNullException.ThrowIfNull(augment);
        _attachedAugments.Add(augment);
    }

    public void ApplyItem(ItemDefinition item)
    {
        ArgumentNullException.ThrowIfNull(item);
        _equippedItems.Add(item);

        int oldMaxHp = Stats.MaxHp;
        Stats = Stats.WithItem(item);
        int hpGain = Math.Max(0, Stats.MaxHp - oldMaxHp);
        if (IsAlive && hpGain > 0)
        {
            CurrentHp = Math.Min(Stats.MaxHp, CurrentHp + hpGain);
        }

        if (item.ThornsDamage > 0)
        {
            ThornsDamage += item.ThornsDamage;
        }

        if (item.ExecuteThresholdPercent > 0.0)
        {
            ExecuteThresholdPercent = Math.Min(0.35, Math.Max(ExecuteThresholdPercent, item.ExecuteThresholdPercent));
        }

        if (item.StartingManaPercent > 0.0 && Stats.MaxMana > 0)
        {
            AddMana(Stats.MaxMana * item.StartingManaPercent);
        }
    }

    public void ApplyCombatBuff(
        int bonusAttack = 0,
        int bonusFlux = 0,
        int bonusArmor = 0,
        double bonusHaste = 0.0,
        int bonusMaxHp = 0)
    {
        if (!IsAlive)
        {
            return;
        }

        int oldMaxHp = Stats.MaxHp;
        Stats = Stats.WithCombatBuff(bonusAttack, bonusFlux, bonusArmor, bonusHaste, bonusMaxHp);
        int hpGain = Math.Max(0, Stats.MaxHp - oldMaxHp);
        if (bonusMaxHp > 0 && hpGain > 0)
        {
            CurrentHp = Math.Min(Stats.MaxHp, CurrentHp + hpGain);
        }
        else if (CurrentHp > Stats.MaxHp)
        {
            CurrentHp = Stats.MaxHp;
        }
    }

    public int StripShield(int maxAmount)
    {
        if (!IsAlive || Shield <= 0)
        {
            return 0;
        }

        int stripped = maxAmount <= 0 ? Shield : Math.Min(Shield, maxAmount);
        Shield -= stripped;
        return stripped;
    }

    public void CleanseNegativeStatuses()
    {
        Statuses.ConsumeAll(StatusType.Blight);
        Statuses.ConsumeAll(StatusType.PlasmaBurn);
        Statuses.ConsumeAll(StatusType.RiftBleed);
        Statuses.ConsumeAll(StatusType.Overload);
        Statuses.ConsumeAll(StatusType.Stasis);
        Statuses.ClearFreeze();
    }

    public int AddShield(int rawAmount)
    {
        if (!IsAlive || rawAmount <= 0)
        {
            return 0;
        }

        int effective = Statuses.GetStacks(StatusType.Blight) > 0
            ? (int)Math.Floor(rawAmount * BlightHealingMultiplier)
            : rawAmount;

        if (effective <= 0)
        {
            return 0;
        }

        Shield += effective;
        return effective;
    }

    public int Heal(int rawAmount)
    {
        if (!IsAlive || rawAmount <= 0)
        {
            return 0;
        }

        int effective = Statuses.GetStacks(StatusType.Blight) > 0
            ? (int)Math.Floor(rawAmount * BlightHealingMultiplier)
            : rawAmount;

        if (effective <= 0)
        {
            return 0;
        }

        int missing = Stats.MaxHp - CurrentHp;
        int healed = Math.Min(missing, effective);
        CurrentHp += healed;
        return healed;
    }

    public double AddMana(double amount)
    {
        if (!IsAlive || Stats.MaxMana <= 0 || amount <= 0)
        {
            return 0.0;
        }

        double before = Mana;
        Mana = Math.Min(Stats.MaxMana, Mana + amount);
        return Mana - before;
    }

    public double DrainMana(double amount)
    {
        if (!IsAlive || Stats.MaxMana <= 0 || amount <= 0)
        {
            return 0.0;
        }

        double drained = Math.Min(Mana, amount);
        Mana -= drained;
        return drained;
    }

    public void ConsumeManaForCast()
    {
        if (Stats.MaxMana > 0)
        {
            Mana = Math.Max(0.0, Mana - Stats.MaxMana);
        }
    }

    public DamageResult ApplyDamage(int rawAmount, DamageType damageType, bool isCritical = false)
    {
        if (!IsAlive || rawAmount <= 0)
        {
            return new DamageResult(rawAmount, 0, 0, 0, isCritical, false);
        }

        double amount = rawAmount;

        // Armor mitigates Kinetic damage.
        if (damageType == DamageType.Kinetic && Stats.Armor > 0)
        {
            amount = Math.Max(1.0, amount - Stats.Armor);
        }

        // Overload amplifies all non-true damage taken by +20%.
        if (damageType != DamageType.True && Statuses.GetStacks(StatusType.Overload) > 0)
        {
            amount *= OverloadDamageMultiplier;
        }

        int finalDamage = Math.Max(1, (int)Math.Round(amount));
        int shieldAbsorbed = Math.Min(Shield, finalDamage);
        Shield -= shieldAbsorbed;

        int remaining = finalDamage - shieldAbsorbed;
        int hpDamage = Math.Min(CurrentHp, remaining);
        CurrentHp -= hpDamage;

        bool killed = CurrentHp <= 0;
        return new DamageResult(rawAmount, finalDamage, shieldAbsorbed, hpDamage, isCritical, killed);
    }
}
