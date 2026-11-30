using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Targeting;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Targeting;

/// <summary>The side's living unit with the least health plus shield.</summary>
internal sealed class LowestHealthChooser : TargetChooser<LowestHealthSelector>
{
    protected override IEnumerable<Unit> Choose(LowestHealthSelector selector, StepRun run) =>
        IfAlive(UnitQueries.LowestHealth(run.Battle, run.Context.FactionOf(selector.Side)));
}
