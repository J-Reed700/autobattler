using AstralBreach.Domain.Content.Effects;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Steps;

internal sealed class GainEmbersStepRunner : PlayerStepRunner<GainEmbersStep>
{
    protected override void Grant(GainEmbersStep step, IBattleCombatContext battle) => battle.AddEmbers(step.Embers);
}
