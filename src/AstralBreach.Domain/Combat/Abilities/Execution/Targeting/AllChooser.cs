using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Targeting;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Targeting;

/// <summary>Every living unit of the side, in ID order.</summary>
internal sealed class AllChooser : TargetChooser<AllSelector>
{
    protected override IEnumerable<Unit> Choose(AllSelector selector, StepRun run) =>
        [.. run.Battle.GetAliveUnits(run.Context.FactionOf(selector.Side)).OrderBy(unit => unit.Id)];
}
