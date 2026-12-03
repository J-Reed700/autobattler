using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Actions;

/// <summary>The target blinks to the target hex; without one it stays.</summary>
internal sealed class BlinkRunner : ActionRunner<BlinkAction>
{
    protected override void Apply(BlinkAction action, StepRun run, Unit target)
    {
        if (run.Context.TargetHex is HexCoord destination)
        {
            run.Battle.TryBlinkUnit(target.Id, destination);
        }
    }
}
