using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects;

namespace AstralBreach.BalanceRunner.Bot.Orders;

/// <summary>
/// An order that flips the battle's polarity (Phase Shift): the bot plays it to flip into the polarity it wants, or,
/// holding two copies, to flip twice.
/// </summary>
internal sealed class PolarityShift : IOrderTactic
{
    /// <summary>The copies in hand from which the bot flips whatever the polarity.</summary>
    public const int CopiesToDoubleFlip = 2;

    public bool Takes(CardDefinition order) => CardEffects.Has<ShiftPolarityStep>(order);

    public TargetChoice Choose(OrderPlay play)
    {
        BoardView view = play.View;
        int copiesInHand = view.Snapshot.Deck.Hand.Count(c => c.DefId == play.Card.DefId);
        return view.Snapshot.Flow.Polarity != DesiredPolarity.For(view) || copiesInHand >= CopiesToDoubleFlip
            ? TargetChoice.Untargeted
            : TargetChoice.Skip;
    }
}
