using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects.Targeting;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Bot.Orders;

/// <summary>
/// An order whose Solar side strikes every enemy (Eclipse Convergence): the bot plays it whenever its current side has
/// something to do, which in Solar means an enemy on the board.
/// </summary>
internal sealed class EclipseConvergence : IOrderTactic
{
    public bool Takes(CardDefinition order) => CardEffects.HasPolarityStrikeWith<AllSelector>(order);

    public TargetChoice Choose(OrderPlay play) =>
        play.View.Snapshot.Flow.Polarity == BattlePolarity.Solar && play.View.Enemies.IsEmpty
            ? TargetChoice.Skip
            : TargetChoice.Untargeted;
}
