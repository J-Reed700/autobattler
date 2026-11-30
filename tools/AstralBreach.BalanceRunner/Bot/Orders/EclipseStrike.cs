using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects.Targeting;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Bot.Orders;

/// <summary>
/// An order whose Solar side strikes its target or the weakest enemy (Solar Flare): in Solar the bot aims it at the
/// enemy with the most enemies beside it, in Umbral at the enemy with the least health and shield.
/// </summary>
internal sealed class EclipseStrike : IOrderTactic
{
    // The strike hits one unit; in Solar the bot still favours a target with enemies beside it.
    private const int ClusterRadius = 1;

    public bool Takes(CardDefinition order) => CardEffects.HasPolarityStrikeWith<TargetOrLowestHealthSelector>(order);

    public TargetChoice Choose(OrderPlay play)
    {
        BoardView view = play.View;
        UnitSnapshot target = view.Snapshot.Flow.Polarity == BattlePolarity.Solar
            ? view.Enemies
                .OrderByDescending(u => view.Enemies.Count(other => u.Position.DistanceTo(other.Position) <= ClusterRadius))
                .ThenBy(u => u.Condition.CurrentHp + u.Condition.Shield)
                .ThenBy(u => u.Id.Value)
                .First()
            : view.Enemies
                .OrderBy(u => u.Condition.CurrentHp + u.Condition.Shield)
                .ThenBy(u => u.Id.Value)
                .First();

        return TargetChoice.At(target.Position);
    }
}
