using AstralBreach.Domain.Content.Effects;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Steps;

internal sealed class ForgeConstructStepRunner : PlayerStepRunner<ForgeConstructStep>
{
    protected override void Grant(ForgeConstructStep step, IBattleCombatContext battle) =>
        battle.ForgeConstruct(step.Construct, step.AttackBonus, step.MaxHpBonus, step.ShieldBonus);
}
