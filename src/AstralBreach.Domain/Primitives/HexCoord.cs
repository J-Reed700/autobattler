using System.Collections.Immutable;

namespace AstralBreach.Domain.Primitives;

/// <summary>
/// Axial hex coordinate (Q, R) for pointy-top hex grids, with derived cube axis S = -Q - R.
/// </summary>
public readonly record struct HexCoord(int Q, int R) : IComparable<HexCoord>
{
    public static readonly ImmutableArray<HexCoord> Directions =
    [
        new(1, 0),   // East
        new(1, -1),  // North-East
        new(0, -1),  // North-West
        new(-1, 0),  // West
        new(-1, 1),  // South-West
        new(0, 1)    // South-East
    ];

    public int S => -Q - R;

    public static HexCoord FromOffset(int col, int row)
    {
        int q = col - ((row - (row & 1)) / 2);
        return new HexCoord(q, row);
    }

    public (int Col, int Row) ToOffset()
    {
        int col = Q + ((R - (R & 1)) / 2);
        return (col, R);
    }

    public int DistanceTo(HexCoord other)
    {
        int dq = Math.Abs(Q - other.Q);
        int dr = Math.Abs(R - other.R);
        int ds = Math.Abs(S - other.S);
        return (dq + dr + ds) / 2;
    }

    public HexCoord Add(HexCoord delta) => new(Q + delta.Q, R + delta.R);

    public IEnumerable<HexCoord> GetNeighbors()
    {
        for (int i = 0; i < Directions.Length; i++)
        {
            yield return Add(Directions[i]);
        }
    }

    public IReadOnlyList<HexCoord> GetLineTo(HexCoord target)
    {
        int n = DistanceTo(target);
        if (n == 0)
        {
            return [this];
        }

        var results = new List<HexCoord>(n + 1);
        for (int i = 0; i <= n; i++)
        {
            double t = (double)i / n;
            // Tiny deterministic nudge breaks exact edge ties cleanly.
            double q = Lerp(Q + 1e-6, target.Q + 1e-6, t);
            double r = Lerp(R + 1e-6, target.R + 1e-6, t);
            double s = Lerp(S - 2e-6, target.S - 2e-6, t);
            results.Add(CubeRound(q, r, s));
        }

        return results;
    }

    public int CompareTo(HexCoord other)
    {
        int rCmp = R.CompareTo(other.R);
        return rCmp != 0 ? rCmp : Q.CompareTo(other.Q);
    }

    public static bool operator <(HexCoord left, HexCoord right) => left.CompareTo(right) < 0;
    public static bool operator <=(HexCoord left, HexCoord right) => left.CompareTo(right) <= 0;
    public static bool operator >(HexCoord left, HexCoord right) => left.CompareTo(right) > 0;
    public static bool operator >=(HexCoord left, HexCoord right) => left.CompareTo(right) >= 0;

    public override string ToString() => $"({Q},{R})";

    private static double Lerp(double a, double b, double t) => a + ((b - a) * t);

    private static HexCoord CubeRound(double fracQ, double fracR, double fracS)
    {
        int q = (int)Math.Round(fracQ);
        int r = (int)Math.Round(fracR);
        int s = (int)Math.Round(fracS);

        double dq = Math.Abs(q - fracQ);
        double dr = Math.Abs(r - fracR);
        double ds = Math.Abs(s - fracS);

        if (dq > dr && dq > ds)
        {
            q = -r - s;
        }
        else if (dr > ds)
        {
            r = -q - s;
        }

        return new HexCoord(q, r);
    }
}
