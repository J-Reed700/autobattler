using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Content.Effects.Targeting;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Bot.Orders;

/// <summary>
/// An order that knocks back every enemy in a circle (Orbital Impact): the bot aims it at the hex where the enemies it
/// would hit score best, each one a hit plus its <see cref="KnockbackScore"/> away from that hex, the first such hex in
/// the board's order on a tie, and fires only when that score is positive.
/// </summary>
internal sealed class OrbitalImpact : IOrderTactic
{
    /// <summary>What each enemy in the circle is worth before its knockback is scored.</summary>
    public const int HitScore = 30;

    public bool Takes(CardDefinition order) => CardEffects.Aims<WithinRadiusSelector, KnockbackAction>(order);

    public TargetChoice Choose(OrderPlay play)
    {
        (WithinRadiusSelector circle, KnockbackAction knockback) = CardEffects.FirstAimed<WithinRadiusSelector, KnockbackAction>(play.Order);
        int radius = circle.Radius >= 1
            ? circle.Radius
            : throw new InvalidOperationException($"Card {play.Order.Id} has non-positive orbital impact radius ({circle.Radius}).");
        BoardView view = play.View;

        (HexCoord Hex, int Score)? best = null;
        foreach (HexCoord hex in view.Grid.Hexes)
        {
            List<UnitSnapshot> hit = [.. view.Enemies.Where(e => hex.DistanceTo(e.Position) <= radius)];
            if (hit.Count == 0)
            {
                continue;
            }

            int score = hit.Sum(e => HitScore + KnockbackScore.Of(e, hex, knockback.Distance, view));
            if (best is null || score > best.Value.Score)
            {
                best = (hex, score);
            }
        }

        return best is { } aim && IsWorthFiring(aim.Score) ? TargetChoice.At(aim.Hex) : TargetChoice.Skip;
    }

    private static bool IsWorthFiring(int score) => score > 0;
}
