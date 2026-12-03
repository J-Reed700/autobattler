using AstralBreach.Domain.Combat.ValueObjects;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Promotions;
using AstralBreach.Domain.Content.Stats;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Entities;

/// <summary>
/// Core Combat Entity enforcing HP, Shield, Armor, Mana, Status, Promotion, and Escalation invariants.
/// </summary>
public sealed class Unit
{
    public const double OverloadDamageMultiplier = 1.20;
    public const double BlightHealingMultiplier = 0.65; // -35% healing & shielding
    public const double StasisSlowPerStack = 0.06;      // -6% haste & mana regen per stack
    public const double StasisSlowFloor = 0.25;         // the slow stops at -75%

    private readonly List<TriggerDefinition> _attachedAugments = [];
    private readonly List<ItemDefinition> _equippedItems = [];
    private readonly CooldownTimers _cooldowns = new();

    /// <summary>
    /// A unit entering the battle with <paramref name="stats"/>, or its definition's when none are given, at
    /// <paramref name="startingHp"/> kept between 1 and its Max HP, or at full health when none is given.
    /// </summary>
    public Unit(
        UnitId id,
        UnitDefinition definition,
        Faction faction,
        CardInstanceId? sourceCardId = null,
        int? startingHp = null,
        UnitStats? stats = null)
    {
        ArgumentNullException.ThrowIfNull(definition);

        Id = id;
        Definition = definition;
        Faction = faction;
        SourceCardId = sourceCardId;
        Stats = stats ?? definition.BaseStats;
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
    public double AttackCooldownTicks => _cooldowns.AttackTicks;
    public int MoveCooldownTicks => _cooldowns.MoveTicks;
    public int SkirmishDashCooldownTicks => _cooldowns.DashTicks;
    public bool HasPerformedOpeningBlink { get; set; }
    public double EscalationMultiplier { get; private set; } = 1.0;

    public StatusContainer Statuses { get; } = new();
    public IReadOnlyList<TriggerDefinition> AttachedAugments => _attachedAugments;
    public IReadOnlyList<ItemDefinition> EquippedItems => _equippedItems;
    public int ThornsDamage { get; private set; }
    public double ExecuteThresholdPercent { get; private set; }
    public double ApexAbilityMultiplier => UnitTierBonus.AbilityMultiplierAt(Tier);
    public UnlockedTierBonuses UnlockedTierBonuses => UnitTierBonus.UnlockedAt(Tier, Definition);

    /// <summary>
    /// The stats the unit's tier gives it: its definition's base stats with each promotion's bonuses, as
    /// <see cref="Promote"/> applies them, before gear, sector scaling and anything the battle changes.
    /// </summary>
    public UnitStats TierBaseline => UnitTierBonus.BaselineAt(Tier, Definition);

    public int ForgeCount { get; private set; }

    public bool IsAlive => CurrentHp > 0;
    public bool IsCommander => Definition.Profile.UnitClass == UnitClass.Commander;
    public bool IsChampion => Definition.Profile.UnitClass == UnitClass.Champion;
    public bool IsBoss => Definition.Profile.UnitClass == UnitClass.Boss;
    public bool IsLegendaryHero => Definition.Profile.IsLegendaryHero;
    public bool IsImmobile => Definition.Profile.MovementArchetype == MovementArchetype.Anchor || Stats.MoveTicks <= 0;

    public int EffectiveAttack => (int)Math.Max(1, Math.Round(Stats.Offense.Attack * EscalationMultiplier));
    public int EffectiveFlux => (int)Math.Max(0, Math.Round(Stats.Offense.Flux * EscalationMultiplier));

    public double EffectiveHaste
    {
        get
        {
            if (Statuses.IsFrozen)
            {
                return 0.0;
            }

            double slow = Math.Clamp(1.0 - (Statuses.GetStacks(StatusType.Stasis) * StasisSlowPerStack), StasisSlowFloor, 1.0);
            return Math.Max(0.1, Stats.Offense.Haste * slow);
        }
    }

    public double EffectiveManaRegen
    {
        get
        {
            if (Statuses.IsFrozen || Stats.Mana.Max <= 0)
            {
                return 0.0;
            }

            double slow = Math.Clamp(1.0 - (Statuses.GetStacks(StatusType.Stasis) * StasisSlowPerStack), StasisSlowFloor, 1.0);
            return Stats.Mana.Regen * slow;
        }
    }

    public bool CanCastAbility =>
        IsAlive &&
        !Statuses.IsFrozen &&
        Definition.Kit.ActiveAbility is not null &&
        Stats.Mana.Max > 0 &&
        Mana >= Stats.Mana.Max;

    public void SetEscalationMultiplier(double multiplier)
    {
        EscalationMultiplier = Math.Max(1.0, multiplier);
    }

    public void RecordForge() => ForgeCount++;

    /// <summary>One tick passes: every running cooldown counts down toward zero and stops there.</summary>
    public void CountCooldownsDown() => _cooldowns.CountDown();

    /// <summary>Starts the wait before the next basic attack.</summary>
    public void StartAttackCooldown(double ticks) => _cooldowns.StartAttack(ticks);

    /// <summary>Starts the wait before the next move.</summary>
    public void StartMoveCooldown(int ticks) => _cooldowns.StartMove(ticks);

    /// <summary>Starts the wait before the skirmisher can dash away again.</summary>
    public void StartDashCooldown(int ticks) => _cooldowns.StartDash(ticks);

    /// <summary>Starts the first move and attack waits of a pulse, each only if that timer is not already running.</summary>
    public void StaggerOpeningCooldowns(int moveTicks, double attackTicks) => _cooldowns.StaggerOpening(moveTicks, attackTicks);

    public void ApplyEquipmentTriggerStats(TriggerDefinition trigger)
    {
        ArgumentNullException.ThrowIfNull(trigger);
        ChangeStats(Stats.With(trigger.Attachment.StatBonuses));
        if (trigger.Attachment.Thorns > 0)
        {
            ThornsDamage += trigger.Attachment.Thorns;
        }
    }

    public void Promote()
    {
        if (!IsAlive)
        {
            return;
        }

        Tier++;
        UnitTierBonus bonus = UnitTierBonus.OnPromotionTo(Tier, Definition, Stats, ExecuteThresholdPercent);
        // Neither bonus lowers Max HP, so one change heals by their summed gain exactly as one change per bonus would.
        ChangeStats(bonus.StatsAfter);
        ThornsDamage += bonus.ThornsGained;
        ExecuteThresholdPercent = bonus.ExecuteThresholdAfter;
    }

    public void ApplyEnchantmentStats(CardEnchantmentDefinition enchantment)
    {
        ArgumentNullException.ThrowIfNull(enchantment);
        int oldMaxHp = Stats.MaxHp;
        Stats = Stats.With(enchantment.StatBonuses);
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
        Stats = Stats.With(item.StatBonuses);
        int hpGain = Math.Max(0, Stats.MaxHp - oldMaxHp);
        if (IsAlive && hpGain > 0)
        {
            CurrentHp = Math.Min(Stats.MaxHp, CurrentHp + hpGain);
        }

        if (item.Passives.ThornsDamage > 0)
        {
            ThornsDamage += item.Passives.ThornsDamage;
        }

        if (item.Passives.ExecuteThresholdPercent > 0.0)
        {
            ExecuteThresholdPercent = Math.Min(0.35, Math.Max(ExecuteThresholdPercent, item.Passives.ExecuteThresholdPercent));
        }
    }

    /// <summary>A combat buff lasts the rest of the battle; a dead unit's stats no longer change.</summary>
    public void ApplyStatModifier(StatModifier modifier)
    {
        if (IsAlive)
        {
            ChangeStats(Stats.With(modifier));
        }
    }

    // A living unit gains the health its maximum gained; a lower maximum only caps current health.
    private void ChangeStats(UnitStats changed)
    {
        int hpGain = Math.Max(0, changed.MaxHp - Stats.MaxHp);
        Stats = changed;
        if (IsAlive && hpGain > 0)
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
        if (!IsAlive || Stats.Mana.Max <= 0 || amount <= 0)
        {
            return 0.0;
        }

        double before = Mana;
        Mana = Math.Min(Stats.Mana.Max, Mana + amount);
        return Mana - before;
    }

    /// <summary>Fills <paramref name="share"/>, from 0 to 1, of the unit's mana; a unit without a cast gains none.</summary>
    public void AddManaShare(double share)
    {
        if (share > 0.0 && Stats.Mana.Max > 0)
        {
            AddMana(Stats.Mana.Max * share);
        }
    }

    public double DrainMana(double amount)
    {
        if (!IsAlive || Stats.Mana.Max <= 0 || amount <= 0)
        {
            return 0.0;
        }

        double drained = Math.Min(Mana, amount);
        Mana -= drained;
        return drained;
    }

    public void ConsumeManaForCast()
    {
        if (Stats.Mana.Max > 0)
        {
            Mana = Math.Max(0.0, Mana - Stats.Mana.Max);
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
