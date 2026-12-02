using System.Collections.Immutable;

namespace AstralBreach.Domain.Run.MapGeneration;

/// <summary>The distinct steps the walks took from each floor below the pre-boss floor, in the order first taken.</summary>
internal sealed class CarvedRoutes(ImmutableArray<ImmutableArray<LaneStep>> stepsByFloor)
{
    public IReadOnlyList<LaneStep> StepsFrom(int floor) => stepsByFloor[floor];

    /// <summary>Whether a walk passed <paramref name="lane"/> on <paramref name="floor"/>: every walk steps on from its start, and onto every floor up to the pre-boss floor.</summary>
    public bool Visits(int floor, int lane) => floor == 0
        ? stepsByFloor[0].Any(step => step.From == lane)
        : stepsByFloor[floor - 1].Any(step => step.To == lane);
}
