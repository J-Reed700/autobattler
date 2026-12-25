using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Content.Effects.Targeting;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run.MapGeneration;

/// <summary>
/// Ranks an encounter's baseline combat threat from its enemy spawns' tier-scaled body (HP, flat Kinetic armor
/// mitigation, and DPS), active ability cadence and potency, and backline-dive pressure, so the map generator can
/// reserve the gentler half of Act 1 skirmishes for the opening floors without naming encounter IDs.
/// </summary>
internal static class EncounterThreat
{
    private const double ArmorHitsMitigated = 4.0;
    private const double DpsWeight = 5.0;
    private const double AbilityWindowSeconds = 5.0;
    private const double BaseAbilityPotency = 20.0;
    private const double FluxPotencyWeight = 2.5;
    private const double AreaTargetMultiplier = 2.0;
    private const double AdjacentTargetMultiplier = 1.5;
    private const double OffensiveActionPotency = 35.0;
    private const double DisruptionActionPotency = 20.0;
    private const double SupportActionPotency = 15.0;
    private const double PhaseStalkerWeight = 30.0;

    /// <summary>Total threat score of <paramref name="encounter"/> from its spawns in <paramref name="units"/>.</summary>
    public static double Score(EncounterDefinition encounter, IReadOnlyDictionary<UnitDefId, UnitDefinition> units)
    {
        ArgumentNullException.ThrowIfNull(encounter);
        ArgumentNullException.ThrowIfNull(units);

        double total = 0.0;
        foreach (EnemySpawnSpec spawn in encounter.Spawns)
        {
            if (!units.TryGetValue(spawn.UnitDefId, out UnitDefinition? unit))
            {
                throw new InvalidOperationException($"Encounter {encounter.Id} names unknown unit {spawn.UnitDefId}.");
            }

            total += SpawnThreat(unit, spawn.StartingTier, units);
        }

        return total;
    }

    internal static double StepPotency(EffectStep step, IReadOnlyDictionary<UnitDefId, UnitDefinition> units) => step switch
    {
        SummonStep summon => SummonBodyThreat(summon.Unit, summon.Count, units),
        TargetedStep targeted => TargetedPotency(targeted),
        PolarityStep polarity => 0.5 * (StepPotency(polarity.Solar, units) + StepPotency(polarity.Umbral, units)),
        // These steps are scored at zero because enemy-side threat ignores card/economy/polarity-side effects.
        // BankEnergy, DrawCards, ForgeConstruct, GainEmbers and GrantEnergy inherit PlayerStepRunner (no-op for enemies);
        // GainConduit, PayCommanderHealth and ShiftPolarity inherit StepRunner directly and can execute for enemy casters.
        BankEnergyStep
            or DrawCardsStep
            or ForgeConstructStep
            or GainConduitStep
            or GainEmbersStep
            or GrantEnergyStep
            or PayCommanderHealthStep
            or ShiftPolarityStep => 0.0,
        _ => throw new NotSupportedException($"EncounterThreat has no rule for effect step '{step.GetType().Name}'.")
    };

    internal static double TargetMultiplier(TargetSelector selector) => selector switch
    {
        WithinRadiusSelector or AllSelector or HexLineSelector => AreaTargetMultiplier,
        AdjacentSelector => AdjacentTargetMultiplier,
        PrimaryTargetSelector
            or PrimaryTargetOrCommanderSelector
            or SelfSelector
            or CommanderSelector
            or LowestHealthSelector
            or LowestHealthRatioSelector
            or NearestFirstSelector
            or TargetAllyOrSelfSelector
            or TargetNonCommanderAllySelector
            or TargetOrLowestHealthSelector
            or TargetOrMostStacksSelector => 1.0,
        _ => throw new NotSupportedException($"EncounterThreat has no rule for target selector '{selector.GetType().Name}'.")
    };

    internal static double ActionPotency(UnitAction action) => action switch
    {
        DamageAction
            or DashAndCleaveAction
            or ShieldBashAction
            or ExecuteAction
            or BurstBlightAction
            or DetonateBlightAction
            or DetonatePlasmaBurnAction
            or StripShieldAction
            or SacrificeAction => OffensiveActionPotency,
        ApplyStatusAction
            or DrainManaAction
            or SiphonManaAction
            or KnockbackAction
            or PullAction
            or BlinkAction
            or RelocateAction
            or SwapAction => DisruptionActionPotency,
        GrantShieldAction
            or HealAction
            or BuffAction
            or BuffStatAction
            or CleanseAction
            or GrantManaAction
            or FillManaAction
            or PromoteAction => SupportActionPotency,
        DespawnAction => 0.0,
        _ => throw new NotSupportedException($"EncounterThreat has no rule for unit action '{action.GetType().Name}'.")
    };

    private static double SpawnThreat(
        UnitDefinition unit,
        int startingTier,
        IReadOnlyDictionary<UnitDefId, UnitDefinition> units)
    {
        PromotionTiers.RequireStartingTier(startingTier, nameof(startingTier));
        UnitStats stats = UnitTierBonus.BaselineAt(startingTier, unit);
        double abilityThreat = AbilityThreat(unit.Kit.ActiveAbility, stats, units);
        double stalkerPressure = unit.Profile.MovementArchetype == MovementArchetype.PhaseStalker ? PhaseStalkerWeight : 0.0;
        return BodyThreat(stats) + abilityThreat + stalkerPressure;
    }

    // Combat subtracts armor flat from Kinetic hits (Unit.cs), so armor contributes flat durability per expected hit.
    private static double BodyThreat(UnitStats stats) =>
        stats.MaxHp + (ArmorHitsMitigated * stats.Armor) + (DpsWeight * stats.Offense.Attack * stats.Offense.Haste);

    private static double AbilityThreat(
        AbilityDefinition? ability,
        UnitStats stats,
        IReadOnlyDictionary<UnitDefId, UnitDefinition> units)
    {
        if (ability is null || !stats.HasManaPool)
        {
            return 0.0;
        }

        double manaPerSecond = stats.Mana.Regen + (CombatTickService.ManaGainPerBasicAttack * stats.Offense.Haste);
        double cadence = manaPerSecond / stats.Mana.Max;
        double potency = BaseAbilityPotency + (FluxPotencyWeight * stats.Offense.Flux) + EffectsPotency(ability.Effects, units);
        return AbilityWindowSeconds * cadence * potency;
    }

    private static double EffectsPotency(IReadOnlyList<EffectStep> effects, IReadOnlyDictionary<UnitDefId, UnitDefinition> units)
    {
        double total = 0.0;
        foreach (EffectStep step in effects)
        {
            total += StepPotency(step, units);
        }

        return total;
    }

    private static double SummonBodyThreat(UnitDefId unitId, int count, IReadOnlyDictionary<UnitDefId, UnitDefinition> units)
    {
        if (!units.TryGetValue(unitId, out UnitDefinition? summoned))
        {
            throw new InvalidOperationException($"Ability summons unknown unit {unitId}.");
        }

        return count * BodyThreat(UnitTierBonus.BaselineAt(PromotionTiers.Base, summoned));
    }

    private static double TargetedPotency(TargetedStep targeted)
    {
        double areaMultiplier = TargetMultiplier(targeted.Targets);
        double sum = 0.0;
        foreach (UnitAction action in targeted.Actions)
        {
            sum += ActionPotency(action) * areaMultiplier;
        }

        return sum;
    }
}
