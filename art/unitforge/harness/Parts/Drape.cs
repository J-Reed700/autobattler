using System.Numerics;
using PixelForge.Sdf;

/// <summary>
/// Cloth from a grid of points: one smooth-shaded surface through the grid (the renderer lights either side, so a sheet
/// needs no thickness). Rows run from the hanging edge to the hem and columns across; shape the grid in the unit's stance
/// and place it with <see cref="LimbFrame.FromStance"/> so cloth can flare and fall where the pose needs it.
/// </summary>
public static class Drape
{
    /// <summary>The surface through <paramref name="grid"/>, whose rows must all be the same length.</summary>
    public static Shape Sheet(MaterialSlot slot, Vector3[][] grid)
    {
        int rows = grid.Length, cols = grid[0].Length;
        var s = new Shape(slot);
        for (int r = 0; r < rows - 1; r++)
        {
            for (int c = 0; c < cols - 1; c++)
            {
                Vector3 a = grid[r][c], b = grid[r][c + 1], d = grid[r + 1][c], e = grid[r + 1][c + 1];
                s.Tri(a, d, b, Normal(grid, r, c), Normal(grid, r + 1, c), Normal(grid, r, c + 1));
                s.Tri(b, d, e, Normal(grid, r, c + 1), Normal(grid, r + 1, c), Normal(grid, r + 1, c + 1));
            }
        }
        return s;
    }

    /// <summary>The surface normal at a grid point, from the row and column directions through it.</summary>
    private static Vector3 Normal(Vector3[][] g, int r, int c)
    {
        int rows = g.Length, cols = g[0].Length;
        Vector3 down = g[Math.Min(rows - 1, r + 1)][c] - g[Math.Max(0, r - 1)][c];
        Vector3 across = g[r][Math.Min(cols - 1, c + 1)] - g[r][Math.Max(0, c - 1)];
        Vector3 n = Vector3.Cross(down, across);
        return n.LengthSquared() < 1e-12f ? Vector3.UnitZ : Vector3.Normalize(n);
    }
}
