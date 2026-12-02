using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run.MapGeneration;

/// <summary>
/// The first-floor lane of each of the <see cref="PathCount"/> walks: a few distinct lanes spread across the floor,
/// the walks beyond those starting again from one of them.
/// </summary>
internal sealed record WalkStarts(int DistinctCount, ImmutableArray<int> Lanes)
{
    public const int PathCount = 6;

    /// <summary>
    /// How many distinct lanes the walks start from. Each becomes a first-floor skirmish, so never fewer than the floor
    /// needs, and sometimes one more.
    /// </summary>
    private static readonly ImmutableArray<int> DistinctCounts =
        [FloorRoleConstraintRule.MinStartSkirmishes, FloorRoleConstraintRule.MinStartSkirmishes + 1];

    public static WalkStarts Draw(DeterministicRng rng)
    {
        int distinctCount = DistinctCounts[rng.NextInt(DistinctCounts.Length)];
        int[] spread = [.. Enumerable.Range(0, ActMapLayout.LanesPerFloor)];
        rng.Shuffle(spread);

        ImmutableArray<int>.Builder lanes = ImmutableArray.CreateBuilder<int>(PathCount);
        lanes.AddRange(spread.Take(distinctCount));
        while (lanes.Count < PathCount)
        {
            lanes.Add(lanes[rng.NextInt(distinctCount)]);
        }

        return new WalkStarts(distinctCount, lanes.MoveToImmutable());
    }
}
