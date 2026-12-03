using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A floor-length reef tendril veil hanging behind the head and shoulders in the picture plane as a broad, fluted
/// jellyfish curtain ending in scalloped bell lappets. Widens into a billowing jellyfish cloak with a continuous
/// glowing rim visible outside the skirt when <see cref="LitRim"/> is set (champion upgrade).
/// </summary>
public sealed record TendrilVeil : IPart
{
    private const int Columns = 24;
    private const int Rows = 7;

    public string Bone { get; init; } = "spine.003";

    public MaterialSlot Cloth { get; init; } = MaterialSlot.Hide;

    /// <summary>Optional glowing rim along the scalloped outer edge (champion jellyfish cloak).</summary>
    public MaterialSlot? LitRim { get; init; }

    /// <summary>Overall width scale of the billowing veil.</summary>
    public float Width { get; init; } = 1f;

    /// <summary>Height of the veil's crown origin in stance space, and lowest hem height above the floor.</summary>
    public float TopY { get; init; } = 1.79f;

    public float HemY { get; init; } = 0.16f;

    public void Attach(UnitBuild u)
    {
        Matrix4x4 place = LimbFrame.FromStance(u, Bone);
        Vector3 top = StanceSpace.Posed(u, "head", new Vector3(0, TopY, -0.05f));
        Vector3 across = ScreenPlane.Across(u), toward = ScreenPlane.Toward(u);
        Vector3[][] grid = BuildGrid(top, across, toward);
        u.Rigid(Bone, Drape.Sheet(Cloth, grid), place);
        if (LitRim is { } rim) u.Rigid(Bone, Tube(rim, grid[^1], 0.022f, 6), place);
    }

    /// <summary>Constructs the fluted, bell-arched veil grid from behind the crown down to the scalloped hem.</summary>
    private Vector3[][] BuildGrid(Vector3 top, Vector3 across, Vector3 toward) =>
        [.. Enumerable.Range(0, Rows).Select(r =>
        {
            float v = r / (Rows - 1f);
            float halfW = float.Lerp(0.14f, 0.64f * Width, MathF.Pow(v, 0.54f));
            float drop = float.Lerp(0f, top.Y - HemY, v);
            return Enumerable.Range(0, Columns + 1).Select(c =>
            {
                float s = (2f * c / Columns) - 1f;
                float pleat = MathF.Cos(s * MathF.PI * 3.5f) * 0.036f * v;
                float wingLift = 0.22f * s * s * v * v;
                float scallop = 0.042f * MathF.Abs(MathF.Sin(s * MathF.PI * 3.5f)) * v * v;
                return top + (across * (s * halfW)) + new Vector3(0, -drop + wingLift + scallop,
                    0) + (toward * (-0.08f - (0.14f * v) + pleat));
            }).ToArray();
        })];
}
