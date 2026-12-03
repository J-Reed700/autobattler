using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Movement;

/// <summary>Which way a knockback drives a unit, for the battle and for anything that predicts it.</summary>
public static class KnockbackDirection
{
    /// <summary>
    /// The board direction most nearly away from <paramref name="awayFromHex"/>, the first listed of equals. A unit of
    /// <paramref name="targetFaction"/> knocked from its own hex is driven back toward its own side's edge.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="targetFaction"/> fights for neither side.</exception>
    public static HexCoord Away(HexCoord awayFromHex, HexCoord targetHex, Faction targetFaction)
    {
        if (awayFromHex == targetHex)
        {
            return targetFaction switch
            {
                Faction.Enemy => new HexCoord(1, 0),
                Faction.Player => new HexCoord(-1, 0),
                _ => throw new ArgumentOutOfRangeException(nameof(targetFaction), targetFaction, "A unit fights for the player or the enemy."),
            };
        }

        int dq = targetHex.Q - awayFromHex.Q;
        int dr = targetHex.R - awayFromHex.R;
        int ds = targetHex.S - awayFromHex.S;
        HexCoord best = HexCoord.Directions[0];
        int bestDot = int.MinValue;
        foreach (HexCoord direction in HexCoord.Directions)
        {
            int dot = (dq * direction.Q) + (dr * direction.R) + (ds * direction.S);
            if (dot > bestDot)
            {
                bestDot = dot;
                best = direction;
            }
        }

        return best;
    }
}
