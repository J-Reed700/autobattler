using AstralBreach.Domain.Content.Effects;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Steps;

internal sealed class GrantEnergyStepRunner : PlayerStepRunner<GrantEnergyStep>
{
    protected override void Grant(GrantEnergyStep step, IBattleCombatContext battle) => battle.AddPlayerEnergy(step.Energy);
}
