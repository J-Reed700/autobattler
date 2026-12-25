using System.Collections.Immutable;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects.Targeting;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Bot.Orders;

/// <summary>
/// An order aimed at any unit whose Solar side strikes an enemy and whose Umbral side supports an ally (Solar Flare,
/// Equinox Strike): in Solar the bot aims it at the enemy with the least health and shield, and skips it with no enemy
/// on the board; in Umbral it aims it at the fighting ally with the least, which is never a banner, since the
/// commander always fights.
/// </summary>
internal sealed class EclipseStrike : IOrderTactic
{
    public bool Takes(CardDefinition order) => CardEffects.HasPolarityStrikeWith<TargetOrLowestHealthSelector>(order);

    public TargetChoice Choose(OrderPlay play)
    {
        BoardView view = play.View;
        return view.Snapshot.Flow.Polarity switch
        {
            BattlePolarity.Solar => view.Enemies.IsEmpty ? TargetChoice.Skip : TargetChoice.At(Weakest(view.Enemies).Position),
            BattlePolarity.Umbral => TargetChoice.At(Weakest(view.NonBannerAllies).Position),
            _ => throw new ArgumentOutOfRangeException(nameof(play), view.Snapshot.Flow.Polarity, "Unhandled battle polarity.")
        };
    }

    private static UnitSnapshot Weakest(ImmutableArray<UnitSnapshot> units) =>
        units
            .OrderBy(u => u.Condition.CurrentHp + u.Condition.Shield)
            .ThenBy(u => u.Id.Value)
            .First();
}
