using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Bot.Orders;

/// <summary>
/// An order that dashes an ally into the enemy and cleaves (Kinetic Ram): the bot dashes the fighting ally with the best
/// <see cref="DashScore"/>, a frontliner, then the commander, then the toughest first.
/// </summary>
internal sealed class DashStrike : IOrderTactic
{
    public bool Takes(CardDefinition order) => CardEffects.Has<DashAndCleaveAction>(order);

    public TargetChoice Choose(OrderPlay play)
    {
        BoardView view = play.View;
        if (view.Enemies.IsEmpty)
        {
            return TargetChoice.Skip;
        }

        int maxSteps = CardEffects.First<DashAndCleaveAction>(play.Order).DashDistance;
        if (maxSteps < 1)
        {
            throw new InvalidOperationException($"Card {play.Order.Id} has non-positive dash distance ({maxSteps}).");
        }
        UnitSnapshot dasher = view.NonBannerAllies
            .OrderByDescending(u => DashScore.Of(u, maxSteps, view))
            .ThenByDescending(u => UnitRole.IsFrontliner(u) ? 2
                : u.Profile.UnitClass == UnitClass.Commander ? 1
                : 0)
            .ThenByDescending(u => u.Stats.MaxHp)
            .ThenBy(u => u.Id.Value)
            .First();

        return TargetChoice.At(dasher.Position);
    }
}
