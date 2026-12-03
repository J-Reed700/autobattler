using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run.Picking;

namespace AstralBreach.Domain.Run.MapGeneration;

/// <summary>
/// Random walks from the first floor up to the pre-boss floor, one lane at most aside per floor.
/// No step crosses one taken before it, so the paths never cross; the walks branch and merge where they meet.
/// </summary>
internal sealed class RandomWalkCarver
{
    /// <summary>Slightly prefer gentle diagonal drift so paths weave organically instead of rigid straight rails.</summary>
    private const double StraightStepWeight = 1.0;

    private const double DiagonalStepWeight = 1.25;

    private readonly ImmutableArray<List<LaneStep>> _stepsByFloor =
        [.. Enumerable.Range(0, ActMapLayout.PreBossForgeFloor).Select(static _ => new List<LaneStep>())];

    private readonly FirstStepSpread _spread;
    private readonly DeterministicRng _rng;

    private RandomWalkCarver(int distinctStarts, DeterministicRng rng)
    {
        _spread = new FirstStepSpread(distinctStarts);
        _rng = rng;
    }

    public static CarvedRoutes Carve(DeterministicRng rng)
    {
        WalkStarts starts = WalkStarts.Draw(rng);
        var carver = new RandomWalkCarver(starts.DistinctCount, rng);
        foreach (int lane in starts.Lanes)
        {
            carver.Walk(lane);
        }

        return new CarvedRoutes([.. carver._stepsByFloor.Select(static steps => steps.ToImmutableArray())]);
    }

    private void Walk(int lane)
    {
        for (int floor = 0; floor < ActMapLayout.PreBossForgeFloor; floor++)
        {
            List<LaneStep> steps = _stepsByFloor[floor];
            IReadOnlyList<int> targets = NonCrossingTargets(lane, steps);
            int next = Step(lane, floor == 0 ? _spread.Narrow(targets) : targets);
            if (floor == 0)
            {
                _spread.Claim(next);
            }

            var step = new LaneStep(lane, next);
            if (!steps.Contains(step))
            {
                steps.Add(step);
            }

            lane = next;
        }
    }

    /// <summary>The lanes beside and ahead of <paramref name="lane"/> that a step can reach without crossing one already taken; going straight never crosses.</summary>
    private static List<int> NonCrossingTargets(int lane, List<LaneStep> steps)
    {
        int first = Math.Max(0, lane - 1);
        int last = Math.Min(ActMapLayout.LanesPerFloor - 1, lane + 1);
        return [.. Enumerable.Range(first, last - first + 1).Where(target => !steps.Any(step => step.Crosses(new LaneStep(lane, target))))];
    }

    private int Step(int lane, IReadOnlyList<int> targets) => targets.Count == 1
        ? targets[0]
        : WeightedDraw.PickByFraction([.. targets.Select(target => new Weighted<int>(target, target == lane ? StraightStepWeight : DiagonalStepWeight))], _rng);
}
