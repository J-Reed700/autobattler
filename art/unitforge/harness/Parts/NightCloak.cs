using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A wide wing-like cloak draped symmetrically in <see cref="ScreenPlane"/> from behind the shoulders out to the
/// wrists (or shoulder-height wing anchors when <see cref="AnchorY"/> is set) and sweeping down in curved nocturnal
/// wing panels behind the body, optionally decorated with bold four-point stars and hem trim.
/// </summary>
public sealed record NightCloak : IPart
{
    private const int Cols = 24, Rows = 6;

    public MaterialSlot Cloth { get; init; } = MaterialSlot.Cloth;

    /// <summary>Optional trim along the lower curved wing hem.</summary>
    public MaterialSlot? Trim { get; init; }

    /// <summary>Optional four-point star emblem on each wing.</summary>
    public MaterialSlot? Star { get; init; }

    /// <summary>Height of the cloak's central hem above the ground in the stance.</summary>
    public float Hem { get; init; } = 0.22f;

    /// <summary>Outward spread of the wing corners beyond the wrists.</summary>
    public float Spread { get; init; } = 0.02f;

    /// <summary>How far up the wingtips curve toward the wrists relative to <see cref="Hem"/>.</summary>
    public float WingLift { get; init; } = 0.55f;

    /// <summary>Depth behind the body so the arms, robe and armour stand cleanly in front.</summary>
    public float BackOffset { get; init; } = 0.08f;

    /// <summary>Optional height override (stance Y) for the outer wing top corners; defaults to wrist height.</summary>
    public float? AnchorY { get; init; }

    /// <summary>Optional half-span override in metres; defaults to wrist reach.</summary>
    public float? Span { get; init; }

    public void Attach(UnitBuild u)
    {
        Vector3 across = ScreenPlane.Across(u), toward = ScreenPlane.Toward(u);
        Vector3 neck = StanceSpace.Posed(u, "spine.003", new(0, 1.44f, -0.05f)) - (toward * BackOffset);
        Vector3 l = Limbs.Head(u, "hand.L"), r = Limbs.Head(u, "hand.R");
        float span = Span ?? ((MathF.Abs(Vector3.Dot(l - neck, across)) + MathF.Abs(Vector3.Dot(r - neck,
            across))) * 0.5f + Spread);
        float topY = AnchorY ?? ((l.Y + r.Y) * 0.5f);
        Vector3 left = new Vector3(neck.X, topY, neck.Z) + (across * span) + (toward * 0.04f);
        Vector3 right = new Vector3(neck.X, topY, neck.Z) - (across * span) + (toward * 0.04f);
        Vector3[][] grid = BuildGrid(neck, left, right, toward);
        u.Rigid("spine.003", Drape.Sheet(Cloth, grid), LimbFrame.FromStance(u, "spine.003"));
        if (Trim is { } trim)
        {
            Vector3[] local = StanceSpace.Unposed(u, "spine.003", grid[^1]);
            u.Rigid("spine.003", Tube(trim, local, 0.014f, 6), Id);
        }
        if (Star is { } star) AddStars(u, star, grid, toward);
    }

    private Vector3[][] BuildGrid(Vector3 neck, Vector3 left, Vector3 right, Vector3 toward)
    {
        var grid = new Vector3[Rows][];
        for (int r = 0; r < Rows; r++)
        {
            float v = r / (Rows - 1f);
            grid[r] = new Vector3[Cols + 1];
            for (int c = 0; c <= Cols; c++)
            {
                float u = (2f * c / Cols) - 1f, au = MathF.Abs(u);
                Vector3 top = u < 0f ? Vector3.Lerp(neck, right, au) : Vector3.Lerp(neck, left, au);
                float tipY = MathF.Min(top.Y - 0.18f, Hem + WingLift);
                float botY = float.Lerp(Hem, tipY, MathF.Pow(au, 1.55f));
                Vector3 bot = new(float.Lerp(neck.X, top.X, 0.94f), botY, float.Lerp(neck.Z, top.Z, 0.94f));
                Vector3 p = Vector3.Lerp(top, bot, v);
                p -= toward * (0.04f * MathF.Sin(v * MathF.PI));
                grid[r][c] = p;
            }
        }
        return grid;
    }

    private static void AddStars(UnitBuild u, MaterialSlot star, Vector3[][] grid, Vector3 toward)
    {
        foreach (int col in new[] { 6, Cols - 6 })
        {
            Vector3 at = grid[2][col] + (toward * 0.032f);
            Matrix4x4 face = ViewerFrame.On(u, "spine.003", StanceSpace.Unposed(u, "spine.003", at), 0f);
            u.Rigid("spine.003", Stars.FourPoint(star, 0.056f, 0.018f, 0.44f), face);
        }
    }
}
