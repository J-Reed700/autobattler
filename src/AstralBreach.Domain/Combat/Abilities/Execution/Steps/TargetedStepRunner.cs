using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Content.Effects.Actions;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Steps;

/// <summary>
/// Runs a targeted step: its riders decide whether it runs and act before and after it, and each chosen target
/// gets the step's actions in order. A target that dies part way gets none of the actions after.
/// </summary>
internal sealed class TargetedStepRunner : StepRunner<TargetedStep>
{
    protected override void Run(TargetedStep step, EffectContext context, EffectKinds kinds)
    {
        var run = new StepRun(context, step.Riders, kinds);
        if (!run.Permitted())
        {
            return;
        }

        run.Before();
        foreach (Unit target in kinds.Selectors.For(step.Targets).Choose(step.Targets, run))
        {
            Apply(step.Actions, run, target, kinds);
        }

        run.After();
    }

    private static void Apply(IReadOnlyList<UnitAction> actions, StepRun run, Unit target, EffectKinds kinds)
    {
        foreach (UnitAction action in actions)
        {
            if (!target.IsAlive)
            {
                return;
            }

            kinds.Actions.For(action).Apply(action, run, target);
        }
    }
}
