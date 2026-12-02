using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Targeting;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Targeting;

/// <summary>The side's living units within the radius of the centre, in ID order; without a centre, nobody.</summary>
internal sealed class WithinRadiusChooser : TargetChooser<WithinRadiusSelector>
{
    protected override IEnumerable<Unit> Choose(WithinRadiusSelector selector, StepRun run) =>
        run.Resolve(selector.Center) is HexCoord center
            ? UnitQueries.WithinRadius(run.Battle, run.Context.FactionOf(selector.Side), center, selector.Radius)
            : [];
}
