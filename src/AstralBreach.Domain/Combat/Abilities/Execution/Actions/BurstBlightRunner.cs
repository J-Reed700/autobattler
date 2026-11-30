using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Actions;

/// <summary>A target with Blight takes its stacks times the damage per stack and loses half its stacks, rounded up.</summary>
internal sealed class BurstBlightRunner : ActionRunner<BurstBlightAction>
{
    // A burst spends the Blight divided by this, rounded up so that a lone stack is spent too and no burst is free.
    private const int SpentDivisor = 2;

    protected override void Apply(BurstBlightAction action, StepRun run, Unit target)
    {
        int stacks = target.Statuses.GetStacks(StatusType.Blight);
        if (stacks <= 0)
        {
            return;
        }

        target.Statuses.ConsumeStacks(StatusType.Blight, (stacks + SpentDivisor - 1) / SpentDivisor);
        run.Strike(run.Context.SourceId, target, stacks * action.DamagePerStack, action.DamageType);
    }
}
