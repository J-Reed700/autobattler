using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Actions;

/// <summary>
/// A target with Plasma Burn loses every stack and takes one hit of the stacks times the damage per stack, which
/// grows by 1 for every ConduitPerBonusDamage Conduit; the enemies around it take the splash.
/// </summary>
internal sealed class DetonatePlasmaBurnRunner : ActionRunner<DetonatePlasmaBurnAction>
{
    protected override void Apply(DetonatePlasmaBurnAction action, StepRun run, Unit target)
    {
        int stacks = target.Statuses.GetStacks(StatusType.PlasmaBurn);
        if (stacks <= 0)
        {
            return;
        }

        target.ClearStatus(StatusType.PlasmaBurn);

        HexCoord? center = run.Context.PositionOf(target) ?? run.Context.TargetHex;
        int perStack = action.DamagePerStack + (run.StartConduit / action.ConduitPerBonusDamage);
        int damage = stacks * perStack;
        run.Strike(run.Context.SourceId, target, damage, action.DamageType);
        SplashDamage.Around(run, target, center, action.SplashRadius, damage, action.DamageType);
    }
}
