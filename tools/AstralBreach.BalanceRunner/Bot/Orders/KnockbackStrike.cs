using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Content.Effects.Targeting;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Bot.Orders;

/// <summary>
/// An order that knocks its target back (Shockwave Pulse): the bot pushes the enemy with the best
/// <see cref="KnockbackScore"/> away from the commander, the weakest and then the closest first.
/// </summary>
internal sealed class KnockbackStrike : IOrderTactic
{
    public bool Takes(CardDefinition order) => CardEffects.Aims<PrimaryTargetSelector, KnockbackAction>(order);

    public TargetChoice Choose(OrderPlay play)
    {
        BoardView view = play.View;
        int distance = CardEffects.FirstAimed<PrimaryTargetSelector, KnockbackAction>(play.Order).Action.Distance;
        HexCoord awayFrom = view.Commander.Position;

        UnitSnapshot target = view.Enemies
            .OrderByDescending(e => KnockbackScore.Of(e, awayFrom, distance, view))
            .ThenBy(e => e.Condition.CurrentHp + e.Condition.Shield)
            .ThenBy(e => e.Position.DistanceTo(awayFrom))
            .ThenBy(e => e.Id.Value)
            .First();

        return TargetChoice.At(target.Position);
    }
}
