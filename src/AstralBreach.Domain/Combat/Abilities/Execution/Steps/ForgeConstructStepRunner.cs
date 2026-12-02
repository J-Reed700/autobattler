using AstralBreach.Domain.Content.Effects;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Steps;

internal sealed class ForgeConstructStepRunner : StepRunner<ForgeConstructStep>
{
    protected override void Run(ForgeConstructStep step, EffectContext context, EffectKinds kinds) =>
        context.Battle.ForgeConstruct(step.Construct, step.AttackBonus, step.MaxHpBonus, step.ShieldBonus);
}
