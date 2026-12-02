using AstralBreach.Domain.Content.Effects;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Steps;

internal sealed class BankEnergyStepRunner : PlayerStepRunner<BankEnergyStep>
{
    protected override void Grant(BankEnergyStep step, IBattleCombatContext battle) => battle.BankPlayerEnergy(step.Energy);
}
