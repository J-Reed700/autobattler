using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Actions;

/// <summary>
/// A target with Blight loses every stack and takes the stacks times the damage per stack, and the enemies around
/// where it stood take the splash.
/// </summary>
internal sealed class DetonateBlightRunner : ActionRunner<DetonateBlightAction>
{
    protected override void Apply(DetonateBlightAction action, StepRun run, Unit target)
    {
        int stacks = target.Statuses.GetStacks(StatusType.Blight);
        if (stacks <= 0)
        {
            return;
        }

        HexCoord? center = run.Context.PositionOf(target) ?? run.Context.TargetHex;
        int damage = stacks * action.DamagePerStack;
        target.Statuses.ConsumeStacks(StatusType.Blight, stacks);
        run.Strike(run.Context.SourceId, target, damage, action.DamageType);
        SplashDamage.Around(run, target, center, action.SplashRadius, damage, action.DamageType);
    }
}
