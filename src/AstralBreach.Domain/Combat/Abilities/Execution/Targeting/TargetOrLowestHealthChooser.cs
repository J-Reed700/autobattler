using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Targeting;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Targeting;

/// <summary>The primary target if it is a living unit of the side, else the side's unit with the least health.</summary>
internal sealed class TargetOrLowestHealthChooser : TargetChooser<TargetOrLowestHealthSelector>
{
    protected override IEnumerable<Unit> Choose(TargetOrLowestHealthSelector selector, StepRun run)
    {
        Faction faction = run.Context.FactionOf(selector.Side);
        Unit? primary = run.Context.PrimaryTarget;
        return IfAlive(primary is { IsAlive: true } && primary.Faction == faction
            ? primary
            : UnitQueries.LowestHealth(run.Battle, faction));
    }
}
