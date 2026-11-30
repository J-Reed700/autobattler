using AstralBreach.Domain.Content.Effects;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Steps;

internal sealed class DrawCardsStepRunner : PlayerStepRunner<DrawCardsStep>
{
    protected override void Grant(DrawCardsStep step, IBattleCombatContext battle) => battle.DrawPlayerCards(step.Cards);
}
