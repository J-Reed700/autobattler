using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Targeting;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Targeting;

/// <summary>Every living unit of the side, nearest the centre first.</summary>
internal sealed class NearestFirstChooser : TargetChooser<NearestFirstSelector>
{
    protected override IEnumerable<Unit> Choose(NearestFirstSelector selector, StepRun run) =>
        UnitQueries.NearestFirst(run.Battle, run.Context.FactionOf(selector.Side), run.Resolve(selector.Center));
}
