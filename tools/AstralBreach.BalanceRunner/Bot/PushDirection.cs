using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Bot;

/// <summary>The way the bot expects a knockback to push an enemy: straight away from where the push comes from.</summary>
internal static class PushDirection
{
    private static readonly HexCoord East = new(1, 0);

    /// <summary>
    /// The one of the six hex directions that points most nearly from <paramref name="origin"/> to
    /// <paramref name="target"/>, the first in <see cref="HexCoord.Directions"/> order on a tie. A target on the origin
    /// itself is pushed east, towards the enemy's side of the board.
    /// </summary>
    public static HexCoord Away(HexCoord origin, HexCoord target)
    {
        if (origin == target)
        {
            return East;
        }

        int dq = target.Q - origin.Q;
        int dr = target.R - origin.R;
        int ds = target.S - origin.S;

        HexCoord bestDir = HexCoord.Directions[0];
        int bestDot = int.MinValue;
        foreach (HexCoord dir in HexCoord.Directions)
        {
            int dot = (dq * dir.Q) + (dr * dir.R) + (ds * dir.S);
            if (dot > bestDot)
            {
                bestDot = dot;
                bestDir = dir;
            }
        }

        return bestDir;
    }
}
