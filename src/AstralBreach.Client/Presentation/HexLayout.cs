using AstralBreach.Domain.Spatial;
using Godot;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// Pure pointy-top hex projection math matching Domain's 7x6 odd-r offset/axial grid.
/// </summary>
public sealed class HexLayout
{
    private static readonly float Sqrt3 = Mathf.Sqrt(3.0f);

    public HexLayout(float hexRadius, Vector2 origin)
    {
        HexRadius = hexRadius;
        Origin = origin;
    }

    public float HexRadius { get; set; }
    public Vector2 Origin { get; set; }

    public Vector2 HexToPixel(HexCoord coord)
    {
        float x = HexRadius * Sqrt3 * (coord.Q + (coord.R * 0.5f));
        float y = HexRadius * 1.5f * coord.R;
        return Origin + new Vector2(x, y);
    }

    public HexCoord PixelToHex(Vector2 pixel)
    {
        Vector2 p = pixel - Origin;
        float fq = ((Sqrt3 / 3.0f) * p.X - (1.0f / 3.0f) * p.Y) / HexRadius;
        float fr = ((2.0f / 3.0f) * p.Y) / HexRadius;
        float fs = -fq - fr;

        int q = Mathf.RoundToInt(fq);
        int r = Mathf.RoundToInt(fr);
        int s = Mathf.RoundToInt(fs);

        float dq = Mathf.Abs(q - fq);
        float dr = Mathf.Abs(r - fr);
        float ds = Mathf.Abs(s - fs);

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

    public Vector2[] GetHexPolygon(Vector2 center, float scale = 1.0f)
    {
        var pts = new Vector2[6];
        float r = HexRadius * scale;
        for (int i = 0; i < 6; i++)
        {
            float angleRad = Mathf.DegToRad((60.0f * i) - 30.0f); // Pointy-top
            pts[i] = center + new Vector2(r * Mathf.Cos(angleRad), r * Mathf.Sin(angleRad));
        }

        return pts;
    }

    public Vector2 ComputeCenteredOrigin(Rect2 availableArea, int cols = BattlefieldGrid.DefaultColumns, int rows = BattlefieldGrid.DefaultRows)
    {
        float gridWidth = Sqrt3 * HexRadius * (cols + 0.5f);
        float gridHeight = HexRadius * (1.5f * (rows - 1) + 2.0f);
        float startX = availableArea.Position.X + ((availableArea.Size.X - gridWidth) * 0.5f) + (Sqrt3 * HexRadius * 0.5f);
        float startY = availableArea.Position.Y + ((availableArea.Size.Y - gridHeight) * 0.5f) + HexRadius;
        return new Vector2(startX, startY);
    }
}
