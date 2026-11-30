using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Bot.Orders;

/// <summary>
/// An order that damages every enemy, on its own or as a polarity side (Eclipse Convergence, Solar Scourge): the bot
/// plays it unless the battle is in Solar with no enemy on the board, the one case where it has nothing to do. An order
/// that also flips the polarity is played for its strike, not for the flip.
/// </summary>
internal sealed class EveryEnemyStrike : IOrderTactic
{
    public bool Takes(CardDefinition order) => CardEffects.StrikesEveryEnemy(order);

    public TargetChoice Choose(OrderPlay play) =>
        play.View.Snapshot.Flow.Polarity == BattlePolarity.Solar && play.View.Enemies.IsEmpty
            ? TargetChoice.Skip
            : TargetChoice.Untargeted;
}
