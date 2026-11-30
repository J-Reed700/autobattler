using AstralBreach.Application.Ports;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects;

namespace AstralBreach.BalanceRunner.Bot.Orders;

/// <summary>
/// An order that flips the battle's polarity (Phase Shift): the bot plays it to flip into the polarity it wants, or,
/// holding two copies, to flip twice. Already in the polarity it wants, it still plays a free flip, unless an
/// affordable polarity card in hand would fire on the side the battle is on now.
/// </summary>
internal sealed class PolarityShift(IContentCatalog catalog) : IOrderTactic
{
    /// <summary>The copies in hand from which the bot flips whatever the polarity.</summary>
    public const int CopiesToDoubleFlip = 2;

    public bool Takes(CardDefinition order) => CardEffects.Has<ShiftPolarityStep>(order);

    public TargetChoice Choose(OrderPlay play)
    {
        BoardView view = play.View;
        int copiesInHand = view.Snapshot.Deck.Hand.Count(c => c.DefId == play.Card.DefId);
        if (view.Snapshot.Flow.Polarity != DesiredPolarity.For(view) || copiesInHand >= CopiesToDoubleFlip)
        {
            return TargetChoice.Untargeted;
        }

        return play.Card.Cost.Energy.EffectiveCost == 0 && !HoldsPolarityPayoff(play)
            ? TargetChoice.Untargeted
            : TargetChoice.Skip;
    }

    // Another card in hand, affordable now, whose effect depends on the polarity.
    private bool HoldsPolarityPayoff(OrderPlay play) =>
        play.View.Snapshot.Deck.Hand.Any(c =>
            c.InstanceId != play.Card.InstanceId &&
            c.Cost.IsAffordable &&
            CardEffects.Has<PolarityStep>(catalog.GetCard(c.DefId)));
}
