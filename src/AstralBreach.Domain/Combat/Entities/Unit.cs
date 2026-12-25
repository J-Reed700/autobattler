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
    public const double BlightHealingMultiplier = 0.65;
    public const double AbilityImminentManaFraction = 0.70;

    private readonly List<TriggerDefinition> _attachedAugments = [];
    private readonly List<ItemDefinition> _equippedItems = [];
    private readonly CooldownTimers _cooldowns = new();
    private readonly StatusContainer _statuses = new();

    /// <summary>
    /// A unit entering the battle with <paramref name="stats"/>, or its definition's when none are given, at
    /// <paramref name="startingHp"/> (between 1 and Max HP), or at full health when none is given.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="startingHp"/> is outside 1..Max HP.</exception>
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
        if (startingHp.HasValue && (startingHp.Value < 1 || startingHp.Value > Stats.MaxHp))
        {
            throw new ArgumentOutOfRangeException(
                nameof(startingHp),
                startingHp.Value,
                $"Starting HP must be between 1 and Max HP ({Stats.MaxHp}).");
        }

        CurrentHp = startingHp ?? Stats.MaxHp;
        Tier = PromotionTiers.Base;
        AttachedAugments = _attachedAugments.AsReadOnly();
        EquippedItems = _equippedItems.AsReadOnly();
    }

    public UnitId Id { get; }
    public UnitDefinition Definition { get; }
    public Faction Faction { get; }
    public CardInstanceId? SourceCardId { get; }

    public UnitStats Stats { get; private set; }
    public int Tier { get; private set; }

    /// <summary>Where the unit stands on its promotion path.</summary>
    public PromotionStage Stage => PromotionTiers.StageOf(Tier);

    public int CurrentHp { get; private set; }
    public int Shield { get; private set; }
    public double Mana { get; private set; }
    public double AttackCooldownTicks => _cooldowns.AttackTicks;
    public int MoveCooldownTicks => _cooldowns.MoveTicks;
    public int SkirmishDashCooldownTicks => _cooldowns.DashTicks;
    public int BlinkRecoveryTicks => _cooldowns.BlinkRecoveryTicks;
    public bool IsRecoveringFromBlink => _cooldowns.BlinkRecoveryTicks > 0;
    public bool HasPerformedOpeningBlink { get; private set; }
    public double EscalationMultiplier { get; private set; } = 1.0;

    public IStatusReadout Statuses => _statuses;
    public IReadOnlyList<TriggerDefinition> AttachedAugments { get; }
    public IReadOnlyList<ItemDefinition> EquippedItems { get; }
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
    public int ActivePhaseIndex { get; private set; }
    public int CurrentPhaseNumber => ActivePhaseIndex + 1;
    public int TotalPhases => Definition.Kit.Phases.Count + 1;
    public BossPhaseDefinition? ActivePhase => ActivePhaseIndex > 0 ? Definition.Kit.Phases[ActivePhaseIndex - 1] : null;
    public BossPhaseDefinition? NextPhase => ActivePhaseIndex < Definition.Kit.Phases.Count ? Definition.Kit.Phases[ActivePhaseIndex] : null;
    public MovementArchetype MovementArchetype => ActivePhase?.MovementArchetype ?? Definition.Profile.MovementArchetype;
    public TargetingPriority TargetingPriority => ActivePhase?.TargetingPriority ?? Definition.Profile.TargetingPriority;
    public AbilityDefinition? ActiveAbility => ActivePhase?.PhaseAbility ?? Definition.Kit.ActiveAbility;

    public bool IsDespawned { get; private set; }
    public bool IsAlive => !IsDespawned && CurrentHp > 0;
    public int EffectiveHp => CurrentHp + Shield;
    public bool UsesMana => Stats.Mana.Max > 0;
    public bool IsAbilityImminent => UsesMana && Mana >= Stats.Mana.Max * AbilityImminentManaFraction;
    public bool IsCommander => Definition.Profile.UnitClass == UnitClass.Commander;
    public bool IsBoss => Definition.Profile.UnitClass == UnitClass.Boss;

    /// <summary>Whether this unit leads its side: a Commander or a Boss.</summary>
    public bool IsLeader => IsCommander || IsBoss;
    public bool IsLegendaryHero => Definition.Profile.IsLegendaryHero;
    public bool IsImmovable => UnitFootprints.IsImmovable(Definition.Profile.Footprint);
    public bool IsImmobile => MovementArchetype == MovementArchetype.Anchor || Stats.MoveTicks <= 0 || IsImmovable;

    public int EffectiveAttack => Stats.Offense.Attack <= 0
        ? 0
        : (int)Math.Max(1, Math.Round(Stats.Offense.Attack * EscalationMultiplier));
    public int EffectiveFlux => (int)Math.Max(0, Math.Round(Stats.Offense.Flux * EscalationMultiplier));

    public double EffectiveHaste =>
        Statuses.IsFrozen ? 0.0 : Math.Max(UnitOffense.MinimumHaste, Stats.Offense.Haste * Statuses.StasisSlowFactor);

    public double EffectiveManaRegen =>
        Statuses.IsFrozen || !UsesMana ? 0.0 : Stats.Mana.Regen * Statuses.StasisSlowFactor;

    public bool CanCastAbility =>
        IsAlive &&
        !Statuses.IsFrozen &&
        !IsRecoveringFromBlink &&
        ActiveAbility is not null &&
        UsesMana &&
        Mana >= Stats.Mana.Max;

    public void SetEscalationMultiplier(double multiplier)
    {
        if (!double.IsFinite(multiplier) || multiplier < 1.0)
        {
            throw new ArgumentOutOfRangeException(nameof(multiplier), multiplier, "Escalation multiplier must be finite and at least 1.0.");
        }

        EscalationMultiplier = multiplier;
    }

    /// <summary>Marks a living unit cleanly despawned without killing it.</summary>
    public void MarkDespawned() => IsDespawned = true;

    public void RecordForge() => ForgeCount++;

    /// <summary>Advances a living boss into its next defined phase.</summary>
    /// <exception cref="InvalidOperationException">The unit is dead or has no remaining phases.</exception>
    public void AdvancePhase()
    {
        if (!IsAlive || ActivePhaseIndex >= Definition.Kit.Phases.Count)
        {
            throw new InvalidOperationException($"Unit {Id.Value} cannot advance phase at index {ActivePhaseIndex}.");
        }

        ActivePhaseIndex++;
    }

    /// <summary>The unit has used its opening blink, which a phase stalker makes once.</summary>
    public void MarkOpeningBlink() => HasPerformedOpeningBlink = true;

    /// <summary>Puts stacks of a status on the unit; Stasis that reaches the freeze threshold is spent on a freeze.</summary>
    public void AddStatusStacks(StatusType status, int stacks) => _statuses.AddStacks(status, stacks);

    /// <summary>Takes up to <paramref name="stacks"/> stacks of a status off the unit.</summary>
    public void ConsumeStatusStacks(StatusType status, int stacks) => _statuses.ConsumeStacks(status, stacks);

    /// <summary>Takes every stack of a status off the unit.</summary>
    public void ClearStatus(StatusType status) => _statuses.ConsumeAll(status);

    /// <summary>One tick of a freeze passes.</summary>
    public void TickFreeze() => _statuses.TickFreeze();

    /// <summary>One tick passes: every running cooldown counts down toward zero and stops there.</summary>
    public void CountCooldownsDown() => _cooldowns.CountDown();

    /// <summary>Starts the wait before the next basic attack.</summary>
    public void StartAttackCooldown(double ticks) => _cooldowns.StartAttack(ticks);

    /// <summary>Starts the wait before the next move.</summary>
    public void StartMoveCooldown(int ticks) => _cooldowns.StartMove(ticks);

    /// <summary>Starts the phase-in recovery wait after an opening blink.</summary>
    public void StartBlinkRecovery(int ticks) => _cooldowns.StartBlinkRecovery(ticks);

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

    /// <summary>A living unit reaches its next tier.</summary>
    /// <exception cref="InvalidOperationException">The unit is dead.</exception>
    public void Promote()
    {
        if (!IsAlive)
        {
            throw new InvalidOperationException($"Unit {Id.Value} is dead and cannot be promoted.");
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
        ChangeStats(Stats.With(enchantment.StatBonuses));
    }

    public void ApplyCardUpgradeStats(int upgradeLevel)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(upgradeLevel);
        if (upgradeLevel == 0)
        {
            return;
        }

        ChangeStats(Stats.WithCardUpgradeBonus(upgradeLevel));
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

        ChangeStats(Stats.With(item.StatBonuses));

        if (item.Passives.ThornsDamage > 0)
        {
            ThornsDamage += item.Passives.ThornsDamage;
        }

        if (item.Passives.ExecuteThresholdPercent > 0.0)
        {
            ExecuteThresholdPercent = Math.Max(ExecuteThresholdPercent, item.Passives.ExecuteThresholdPercent);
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

    /// <summary>A living unit loses all of its shield.</summary>
    public void StripAllShield()
    {
        if (IsAlive)
        {
            Shield = 0;
        }
    }

    public void CleanseNegativeStatuses() => _statuses.CleanseNegative();

    public int AddShield(int rawAmount)
    {
        int effective = EffectiveRecovery(rawAmount);
        Shield += effective;
        return effective;
    }

    public int Heal(int rawAmount)
    {
        int healed = Math.Min(Stats.MaxHp - CurrentHp, EffectiveRecovery(rawAmount));
        CurrentHp += healed;
        return healed;
    }

    private int EffectiveRecovery(int rawAmount) => !IsAlive || rawAmount <= 0
        ? 0
        : Statuses.GetStacks(StatusType.Blight) > 0
            ? (int)Math.Floor(rawAmount * BlightHealingMultiplier)
            : rawAmount;

    public double AddMana(double amount)
    {
        if (!IsAlive || !UsesMana || amount <= 0)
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
        if (share > 0.0 && UsesMana)
        {
            AddMana(Stats.Mana.Max * share);
        }
    }

    public double DrainMana(double amount)
    {
        if (!IsAlive || !UsesMana || amount <= 0)
        {
            return 0.0;
        }

        double drained = Math.Min(Mana, amount);
        Mana -= drained;
        return drained;
    }

    public void ConsumeManaForCast()
    {
        if (UsesMana)
        {
            Mana = Math.Max(0.0, Mana - Stats.Mana.Max);
        }
    }

    /// <summary>The final damage a hit of <paramref name="rawAmount"/> would deal after Armor and Overload.</summary>
    public int PreviewDamage(int rawAmount, DamageType damageType) =>
        !IsAlive || rawAmount <= 0
            ? 0
            : UnitDamageCalculation.FinalDamage(rawAmount, damageType, Stats.Armor, Statuses.GetStacks(StatusType.Overload) > 0);

    /// <summary>
    /// Takes a hit of <paramref name="rawAmount"/> through armor, Overload and shield, and reports how it landed. Whether
    /// the hit was critical is for the caller, who rolled it, to say.
    /// </summary>
    public DamageResult ApplyDamage(int rawAmount, DamageType damageType)
    {
        if (!IsAlive || rawAmount <= 0)
        {
            return new DamageResult(rawAmount, 0, 0, 0, false, false, false);
        }

        int finalDamage = PreviewDamage(rawAmount, damageType);
        int shieldAbsorbed = Math.Min(Shield, finalDamage);
        Shield -= shieldAbsorbed;

        int remaining = finalDamage - shieldAbsorbed;
        int hpDamage = Math.Min(CurrentHp, remaining);
        CurrentHp -= hpDamage;

        bool brokeShield = shieldAbsorbed > 0 && Shield == 0;
        bool killed = CurrentHp <= 0;
        return new DamageResult(rawAmount, finalDamage, shieldAbsorbed, hpDamage, false, brokeShield, killed);
    }
}
