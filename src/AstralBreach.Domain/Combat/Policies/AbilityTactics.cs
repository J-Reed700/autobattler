using System.Collections.Immutable;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Content.Effects.Targeting;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Policies;

/// <summary>
/// Gates wasteful ability casts (empty self-centered AoEs, full-HP heals, clean-ally cleanses) and picks the
/// geometry-optimal enemy target for piercing <see cref="HexLineSelector"/> beams and splash AoEs.
/// </summary>
public static class AbilityTactics
{
    public static bool ShouldCast(AbilityDefinition ability, AbilityCastContext context)
    {
        IReadOnlyList<EffectStep> steps = ability.Effects;
        int targetedCount = 0;
        bool allSelfCenteredAoE = true;
        bool hasEnemyInSelfAoE = false;
        bool allPureAllyRecovery = true;
        bool hasUsefulRecovery = false;

        for (int i = 0; i < steps.Count; i++)
        {
            if (ResolvePolarity(steps[i], context.Polarity) is not TargetedStep step)
            {
                continue;
            }

            targetedCount++;
            allSelfCenteredAoE &= IsSelfCenteredEnemyAoE(step);
            hasEnemyInSelfAoE |= allSelfCenteredAoE && HasEnemyInSelfAoE(step, context);
            allPureAllyRecovery &= IsPureAllyRecovery(step);
            hasUsefulRecovery |= allPureAllyRecovery && StepHasUsefulRecovery(step, context);
        }

        if (targetedCount == 0)
        {
            return true;
        }

        if (allSelfCenteredAoE)
        {
            return hasEnemyInSelfAoE;
        }

        return !allPureAllyRecovery || hasUsefulRecovery;
    }

    private static bool HasEnemyInSelfAoE(TargetedStep step, AbilityCastContext context) =>
        step.Targets is WithinRadiusSelector wr && HasEnemyWithinRadius(context, wr.Radius);

    public static PositionedUnit ChooseCastTarget(
        AbilityDefinition ability,
        AbilityCastContext context,
        PositionedUnit defaultTarget)
    {
        if (context.Enemies.Count == 0)
        {
            return defaultTarget;
        }

        IReadOnlyList<EffectStep> steps = ability.Effects;
        for (int i = 0; i < steps.Count; i++)
        {
            if (ResolvePolarity(steps[i], context.Polarity) is not TargetedStep step)
            {
                continue;
            }

            if (step.Targets is HexLineSelector { Side: TargetSide.Enemies } line)
            {
                return BestLineTarget(context.Caster, context.Enemies, defaultTarget, line.Reach);
            }

            if (step.Targets is WithinRadiusSelector { Side: TargetSide.Enemies } splash &&
                splash.Center.FirstOf.Count > 0 &&
                splash.Center.FirstOf[0] is HexAnchor.TargetHex or HexAnchor.PrimaryTarget)
            {
                return BestSplashTarget(context.Caster, context.Enemies, defaultTarget, splash.Radius);
            }
        }

        return defaultTarget;
    }

    private static EffectStep ResolvePolarity(EffectStep current, BattlePolarity polarity)
    {
        while (current is PolarityStep pol)
        {
            current = polarity switch
            {
                BattlePolarity.Solar => pol.Solar,
                BattlePolarity.Umbral => pol.Umbral,
                _ => throw new ArgumentOutOfRangeException(nameof(polarity), polarity, "Unknown battle polarity.")
            };
        }

        return current;
    }

    private static bool HasEnemyWithinRadius(AbilityCastContext context, int radius)
    {
        IReadOnlyList<PositionedUnit> enemies = context.Enemies;
        for (int i = 0; i < enemies.Count; i++)
        {
            if (context.Caster.DistanceTo(enemies[i]) <= radius)
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsSelfCenteredEnemyAoE(TargetedStep step) =>
        step.Targets is WithinRadiusSelector { Side: TargetSide.Enemies } wr &&
        wr.Center.FirstOf.Count > 0 &&
        wr.Center.FirstOf[0] == HexAnchor.SourceHex;

    private static bool IsPureAllyRecovery(TargetedStep step) =>
        step.Targets is not WithinRadiusSelector { Side: TargetSide.Enemies } &&
        step.Targets is not PrimaryTargetSelector &&
        step.Actions.Count > 0 &&
        step.Actions.All(a => a is HealAction or CleanseAction) &&
        IsAllySelector(step.Targets);

    private static bool StepHasUsefulRecovery(TargetedStep step, AbilityCastContext context)
    {
        bool hasHeal = step.Actions.Any(static a => a is HealAction);
        bool hasCleanse = step.Actions.Any(static a => a is CleanseAction);
        if (!hasHeal && !hasCleanse)
        {
            return false;
        }

        if (CanTargetCaster(step.Targets, context) && NeedsRecovery(context.Caster.Unit, hasHeal, hasCleanse))
        {
            return true;
        }

        if (step.Targets is SelfSelector)
        {
            return false;
        }

        int? maxRadius = MaxCasterRadius(step.Targets);
        IReadOnlyList<PositionedUnit> allies = context.Allies;
        for (int i = 0; i < allies.Count; i++)
        {
            PositionedUnit ally = allies[i];
            if (AllyMatches(step.Targets, ally) &&
                (!maxRadius.HasValue || context.Caster.DistanceTo(ally) <= maxRadius.Value) &&
                NeedsRecovery(ally.Unit, hasHeal, hasCleanse))
            {
                return true;
            }
        }

        return false;
    }

    private static int? MaxCasterRadius(TargetSelector selector) => selector switch
    {
        WithinRadiusSelector { Side: TargetSide.Allies, Center.FirstOf: [HexAnchor.SourceHex, ..] } wr => wr.Radius,
        AdjacentSelector { Side: TargetSide.Allies, Center.FirstOf: [HexAnchor.SourceHex, ..] } => 1,
        _ => null
    };

    private static bool AllyMatches(TargetSelector selector, PositionedUnit ally) => selector switch
    {
        CommanderSelector => ally.Unit.IsCommander,
        TargetNonCommanderAllySelector => !ally.Unit.IsCommander,
        _ => true
    };

    private static bool CanTargetCaster(TargetSelector selector, AbilityCastContext context) => selector switch
    {
        SelfSelector => true,
        TargetAllyOrSelfSelector => true,
        CommanderSelector => context.Caster.Unit.IsCommander,
        TargetNonCommanderAllySelector => !context.Caster.Unit.IsCommander,
        PrimaryTargetSelector => false,
        PrimaryTargetOrCommanderSelector => false,
        _ => CanSidedTargetCaster(selector)
    };

    private static bool CanSidedTargetCaster(TargetSelector selector) => selector switch
    {
        AdjacentSelector s => s.Center.FirstOf.Count == 0 || s.Center.FirstOf[0] != HexAnchor.SourceHex,
        HexLineSelector => false,
        AllSelector => true,
        LowestHealthSelector => true,
        LowestHealthRatioSelector => true,
        NearestFirstSelector => true,
        TargetOrLowestHealthSelector => true,
        TargetOrMostStacksSelector => true,
        WithinRadiusSelector => true,
        _ => throw new ArgumentOutOfRangeException(nameof(selector), selector, "Unhandled target selector.")
    };

    private static bool NeedsRecovery(Unit unit, bool hasHeal, bool hasCleanse) =>
        (hasHeal && unit.CurrentHp < unit.Stats.MaxHp) ||
        (hasCleanse && unit.Statuses.HasNegativeStatus);

    private static bool IsAllySelector(TargetSelector selector) => selector switch
    {
        SelfSelector => true,
        CommanderSelector => true,
        TargetAllyOrSelfSelector => true,
        TargetNonCommanderAllySelector => true,
        PrimaryTargetSelector => false,
        PrimaryTargetOrCommanderSelector => false,
        _ => IsSidedAllySelector(selector)
    };

    private static bool IsSidedAllySelector(TargetSelector selector) => selector switch
    {
        WithinRadiusSelector s => s.Side == TargetSide.Allies,
        LowestHealthSelector s => s.Side == TargetSide.Allies,
        LowestHealthRatioSelector s => s.Side == TargetSide.Allies,
        AllSelector s => s.Side == TargetSide.Allies,
        NearestFirstSelector s => s.Side == TargetSide.Allies,
        AdjacentSelector s => s.Side == TargetSide.Allies,
        TargetOrLowestHealthSelector s => s.Side == TargetSide.Allies,
        TargetOrMostStacksSelector s => s.Side == TargetSide.Allies,
        HexLineSelector s => s.Side == TargetSide.Allies,
        _ => throw new ArgumentOutOfRangeException(nameof(selector), selector, "Unhandled target selector.")
    };

    private static PositionedUnit BestLineTarget(
        PositionedUnit caster,
        IReadOnlyList<PositionedUnit> enemies,
        PositionedUnit defaultTarget,
        int? selectorReach)
    {
        int maxRange = selectorReach ?? caster.Unit.Stats.Range;
        IReadOnlyList<PositionedUnit> candidates = ReachPreference.InReachOrAll(enemies, e => caster.DistanceTo(e) <= maxRange);
        return PickBestScoredTarget(caster, candidates, defaultTarget, c => CountLineHits(caster.Pos, c.Pos, enemies, selectorReach));
    }

    private static int CountLineHits(
        HexCoord origin,
        HexCoord end,
        IReadOnlyList<PositionedUnit> enemies,
        int? selectorReach)
    {
        List<HexCoord> line = HexLineGeometry.Trace(origin, end, selectorReach);
        if (line.Count == 0)
        {
            return 0;
        }

        int hits = 0;
        for (int i = 0; i < enemies.Count; i++)
        {
            if (IntersectsLine(enemies[i], line))
            {
                hits++;
            }
        }

        return hits;
    }

    private static bool IntersectsLine(PositionedUnit enemy, List<HexCoord> line)
    {
        ImmutableArray<HexCoord> offsets = UnitFootprints.Offsets(enemy.Footprint);
        for (int i = 0; i < offsets.Length; i++)
        {
            if (line.Contains(enemy.Pos.Add(offsets[i])))
            {
                return true;
            }
        }

        return false;
    }

    private static PositionedUnit BestSplashTarget(
        PositionedUnit caster,
        IReadOnlyList<PositionedUnit> enemies,
        PositionedUnit defaultTarget,
        int radius)
    {
        IReadOnlyList<PositionedUnit> candidates = ReachPreference.InReachOrAll(caster, enemies);
        return PickBestScoredTarget(caster, candidates, defaultTarget, c => CountWithinRadius(c.Pos, enemies, radius));
    }

    private static int CountWithinRadius(HexCoord center, IReadOnlyList<PositionedUnit> enemies, int radius)
    {
        int count = 0;
        for (int i = 0; i < enemies.Count; i++)
        {
            if (enemies[i].DistanceTo(center) <= radius)
            {
                count++;
            }
        }

        return count;
    }

    /// <summary>
    /// The candidate scoring highest, then the default target, then the nearest, then the lowest id. The candidates are
    /// never empty: a cast target is chosen only while an enemy stands, so an empty list is a fault.
    /// </summary>
    private static PositionedUnit PickBestScoredTarget(
        PositionedUnit caster,
        IReadOnlyList<PositionedUnit> candidates,
        PositionedUnit defaultTarget,
        Func<PositionedUnit, int> scoreOf)
    {
        if (candidates.Count == 0)
        {
            throw new ArgumentException("A cast target is chosen from at least one candidate.", nameof(candidates));
        }

        PositionedUnit best = default;
        (int NegScore, int DefaultRank, int Distance, UnitId Id) bestKey = default;
        for (int i = 0; i < candidates.Count; i++)
        {
            PositionedUnit candidate = candidates[i];
            var key = (
                -scoreOf(candidate),
                candidate.Unit.Id == defaultTarget.Unit.Id ? 0 : 1,
                caster.DistanceTo(candidate),
                candidate.Unit.Id);
            if (i == 0 || key.CompareTo(bestKey) < 0)
            {
                best = candidate;
                bestKey = key;
            }
        }

        return best;
    }
}
