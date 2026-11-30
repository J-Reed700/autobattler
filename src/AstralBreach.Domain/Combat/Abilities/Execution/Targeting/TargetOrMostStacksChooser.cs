using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Targeting;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Targeting;

/// <summary>
/// The primary target while it lives, whichever side it is on; else the side's unit with the most stacks of the
/// status, ties to the lower ID. Nobody when no unit of the side has any.
/// </summary>
internal sealed class TargetOrMostStacksChooser : TargetChooser<TargetOrMostStacksSelector>
{
    protected override IEnumerable<Unit> Choose(TargetOrMostStacksSelector selector, StepRun run)
    {
        Unit? primary = run.Context.PrimaryTarget;
        if (primary is { IsAlive: true })
        {
            return [primary];
        }

        return IfAlive(run.Battle.GetAliveUnits(run.Context.FactionOf(selector.Side))
            .Where(unit => unit.Statuses.GetStacks(selector.Status) > 0)
            .OrderByDescending(unit => unit.Statuses.GetStacks(selector.Status))
            .ThenBy(unit => unit.Id)
            .FirstOrDefault());
    }
}
