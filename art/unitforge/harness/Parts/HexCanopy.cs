using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A floating hardlight plate held above a structure: a flat n-gon slab of dim light inside a thin glowing rim, with one
/// glowing inner ring, tipped toward the viewer so its face reads as a shield. A structure's variant of the Aegis hex
/// plate (which rides a hand): this one hangs at a fixed height over a bone and never moves.
/// </summary>
public sealed record HexCanopy : IPart
{
    private const string Bone = "crown";

    private const int Sides = 6;

    /// <summary>Which way one edge looks across the ground (degrees from +X toward +Z).</summary>
    private static float Facing => Faceted.Viewer;

    /// <summary>The height of the plate's centre.</summary>
    public required float Height { get; init; }

    /// <summary>The plate's circumradius, rim included.</summary>
    public required float Radius { get; init; }

    public float Thickness { get; init; } = 0.04f;

    /// <summary>How far the plate tips toward the viewer, in degrees.</summary>
    public float Tip { get; init; } = 20f;

    /// <summary>The width of the rim.</summary>
    public float RimWidth { get; init; } = 0.045f;

    /// <summary>The width of the inner ring: wider than the rim, since the tip foreshortens its near and far sides most.</summary>
    public float RingWidth { get; init; } = 0.07f;

    /// <summary>The inner ring's circumradius, as a fraction of the plate's.</summary>
    public float Ring { get; init; } = 0.55f;

    public MaterialSlot Fill { get; init; } = MaterialSlot.Crystal;

    public MaterialSlot Light { get; init; } = MaterialSlot.Energy;

    public void Attach(UnitBuild u)
    {
        float t = Thickness * 0.5f, inner = Radius * Ring;
        Matrix4x4 place = Matrix4x4.CreateFromQuaternion(Faceted.TowardViewer(Tip)) * At(0, Height, 0);
        u.Rigid(Bone, Faceted.Band(Light, Sides, Facing, Radius - RimWidth, Radius, -t, t), place);
        u.Rigid(Bone, Faceted.Slab(Fill, Sides, Facing, inner - RingWidth, -t, t), place);
        u.Rigid(Bone, Faceted.Band(Light, Sides, Facing, inner - RingWidth, inner, -t, t), place);
        u.Rigid(Bone, Faceted.Band(Fill, Sides, Facing, inner, Radius - RimWidth, -t, t), place);
    }
}
