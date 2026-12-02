using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Actions;

/// <summary>
/// A target the execute rule ends at the action's health threshold takes lethal True damage.
/// </summary>
internal sealed class ExecuteRunner : ActionRunner<ExecuteAction>
{
    protected override void Apply(ExecuteAction action, StepRun run, Unit target)
    {
        if (ExecuteRule.Executes(target, action.HealthThreshold))
        {
            run.Strike(run.Context.SourceId, target, LethalDamage.For(target), DamageType.True);
        }
    }
}
