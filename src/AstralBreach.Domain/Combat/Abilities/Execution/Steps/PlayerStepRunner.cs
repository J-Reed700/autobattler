using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Steps;

/// <summary>Runs a step that grants the player a resource; for an enemy source it does nothing.</summary>
internal abstract class PlayerStepRunner<TStep> : StepRunner<TStep>
    where TStep : EffectStep
{
    protected sealed override void Run(TStep step, EffectContext context, EffectKinds kinds)
    {
        if (context.SourceFaction == Faction.Player)
        {
            Grant(step, context.Battle);
        }
    }

    protected abstract void Grant(TStep step, IBattleCombatContext battle);
}
