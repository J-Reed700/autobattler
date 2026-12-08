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
        List<TargetedStep> targeted = ExpandSteps(ability.Effects, context.Polarity).OfType<TargetedStep>().ToList();
        if (targeted.Count == 0)
        {
            return true;
        }

        if (targeted.All(IsSelfCenteredEnemyAoE))
        {
            return targeted.Any(step =>
                step.Targets is WithinRadiusSelector wr &&
                context.Enemies.Any(e => context.Caster.DistanceTo(e) <= wr.Radius));
        }

        if (targeted.All(IsPureAllyRecovery))
        {
            return targeted.Any(step => StepHasUsefulRecovery(step, context));
        }

        return true;
    }

    public static PositionedUnit ChooseCastTarget(
        AbilityDefinition ability,
        AbilityCastContext context,
        PositionedUnit defaultTarget)
    {
        if (context.Enemies.Count == 0)
        {
            return defaultTarget;
        }

        foreach (TargetedStep step in ExpandSteps(ability.Effects, context.Polarity).OfType<TargetedStep>())
        {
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

    private static IEnumerable<EffectStep> ExpandSteps(IReadOnlyList<EffectStep> steps, BattlePolarity polarity)
    {
        foreach (EffectStep step in steps)
        {
            if (step is PolarityStep pol)
            {
                EffectStep branch = polarity switch
                {
                    BattlePolarity.Solar => pol.Solar,
                    BattlePolarity.Umbral => pol.Umbral,
                    _ => throw new ArgumentOutOfRangeException(nameof(polarity), polarity, "Unknown battle polarity.")
                };
                foreach (EffectStep inner in ExpandSteps([branch], polarity))
                {
                    yield return inner;
                }
            }
            else
            {
                yield return step;
            }
        }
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
        List<PositionedUnit> allies = EligibleAllies([step], context).ToList();
        bool canHeal = step.Actions.Any(a => a is HealAction) && allies.Any(a => a.Unit.CurrentHp < a.Unit.Stats.MaxHp);
        bool canCleanse = step.Actions.Any(a => a is CleanseAction) && allies.Any(a => a.Unit.Statuses.HasNegativeStatus);
        return canHeal || canCleanse;
    }

    private static bool IsAllySelector(TargetSelector selector) => selector switch
    {
        SelfSelector => true,
        WithinRadiusSelector { Side: TargetSide.Allies } => true,
        LowestHealthSelector { Side: TargetSide.Allies } => true,
        LowestHealthRatioSelector { Side: TargetSide.Allies } => true,
        AllSelector { Side: TargetSide.Allies } => true,
        NearestFirstSelector { Side: TargetSide.Allies } => true,
        TargetAllyOrSelfSelector => true,
        TargetNonCommanderAllySelector => true,
        _ => false
    };

    private static IEnumerable<PositionedUnit> EligibleAllies(IReadOnlyList<TargetedStep> steps, AbilityCastContext context)
    {
        List<PositionedUnit> pool = [context.Caster, .. context.Allies];
        if (steps.All(s => s.Targets is SelfSelector))
        {
            return [context.Caster];
        }

        if (steps.Any(s => s.Targets is WithinRadiusSelector { Side: TargetSide.Allies, Center.FirstOf: [HexAnchor.SourceHex, ..] }))
        {
            int maxRadius = steps
                .Select(s => s.Targets)
                .OfType<WithinRadiusSelector>()
                .Max(wr => wr.Radius);
            return pool.Where(a => context.Caster.DistanceTo(a) <= maxRadius);
        }

        return pool;
    }

    private static PositionedUnit BestLineTarget(
        PositionedUnit caster,
        IReadOnlyList<PositionedUnit> enemies,
        PositionedUnit defaultTarget,
        int? selectorReach)
    {
        int maxRange = selectorReach ?? caster.Unit.Stats.Range;
        List<PositionedUnit> inRange = enemies.Where(e => caster.DistanceTo(e) <= maxRange).ToList();
        IReadOnlyList<PositionedUnit> candidates = inRange.Count > 0 ? inRange : enemies;

        return candidates
            .OrderByDescending(c => CountLineHits(caster.Pos, c.Pos, enemies, selectorReach))
            .ThenBy(c => c.Unit.Id == defaultTarget.Unit.Id ? 0 : 1)
            .ThenBy(c => caster.DistanceTo(c))
            .ThenBy(c => c.Unit.Id)
            .First();
    }

    private static int CountLineHits(
        HexCoord origin,
        HexCoord end,
        IReadOnlyList<PositionedUnit> enemies,
        int? selectorReach)
    {
        if (origin == end)
        {
            return 0;
        }

        int reach = selectorReach ?? origin.DistanceTo(end);
        HashSet<HexCoord> line = origin.GetLineTo(end)
            .Where(h => h != origin && origin.DistanceTo(h) <= reach)
            .ToHashSet();
        return enemies.Count(e => e.OccupiedHexes.Any(line.Contains));
    }

    private static PositionedUnit BestSplashTarget(
        PositionedUnit caster,
        IReadOnlyList<PositionedUnit> enemies,
        PositionedUnit defaultTarget,
        int radius)
    {
        List<PositionedUnit> inRange = enemies.Where(e => caster.DistanceTo(e) <= caster.Unit.Stats.Range).ToList();
        IReadOnlyList<PositionedUnit> candidates = inRange.Count > 0 ? inRange : enemies;

        return candidates
            .OrderByDescending(c => enemies.Count(e => e.DistanceTo(c.Pos) <= radius))
            .ThenBy(c => c.Unit.Id == defaultTarget.Unit.Id ? 0 : 1)
            .ThenBy(c => caster.DistanceTo(c))
            .ThenBy(c => c.Unit.Id)
            .First();
    }
}
