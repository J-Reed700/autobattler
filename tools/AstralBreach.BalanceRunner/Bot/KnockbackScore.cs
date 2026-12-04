using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Battle.Movement;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Bot;

/// <summary>
/// What the bot expects from knocking an enemy back: a collision with the board's edge or with another enemy hurts,
/// one with an ally is to be avoided, and a push into open ground is worth a little.
/// </summary>
internal static class KnockbackScore
{
    public const int IntoBoardEdge = 100;

    // Slamming into another enemy damages both of them.
    public const int IntoEnemy = 150;

    public const int IntoAlly = -80;

    public const int IntoOpenGround = 10;

    private const int MinPushSteps = 1;

    /// <summary>
    /// The score of pushing <paramref name="enemy"/> <paramref name="distance"/> hexes away from
    /// <paramref name="origin"/>, at least one hex: the first collision on the way decides it.
    /// </summary>
    public static int Of(UnitSnapshot enemy, HexCoord origin, int distance, BoardView view)
    {
        HexCoord push = KnockbackDirection.Away(origin, enemy.Position, enemy.Faction);
        HexCoord current = enemy.Position;
        int steps = Math.Max(MinPushSteps, distance);

        for (int step = 0; step < steps; step++)
        {
            HexCoord next = current.Add(push);
            if (!view.Grid.IsInBounds(next))
            {
                return IntoBoardEdge;
            }

            if (view.Enemies.Any(e => e.Position == next))
            {
                return IntoEnemy;
            }

            if (view.Allies.Any(a => a.Position == next))
            {
                return IntoAlly;
            }

            current = next;
        }

        return IntoOpenGround;
    }
}
