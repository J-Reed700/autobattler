using AstralBreach.Domain.Content.Effects;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Steps;

internal sealed class GainStarsStepRunner : PlayerStepRunner<GainStarsStep>
{
    protected override void Grant(GainStarsStep step, IBattleCombatContext battle) => battle.AddStars(step.Stars);
}
