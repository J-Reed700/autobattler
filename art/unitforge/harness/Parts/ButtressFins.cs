using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// Sloped buttress fins bracing a structure's foot: flat plates standing out from the shaft, evenly round it, each rising
/// from a short upright toe on the plinth and sloping in to meet the shaft, with a trim line along the slope. The shaft
/// shows between them, so they read as separate braces rather than a skirt.
/// </summary>
public sealed record ButtressFins : IPart
{
    private const string Bone = "base";

    private const int Count = 3;

    /// <summary>Which way the first fin points across the ground, so two fins flank the front and one stands behind.</summary>
    private static float Lead => Faceted.Viewer + 60f;

    /// <summary>The fin's foot on the plinth: its radius and height.</summary>
    public required Vector2 Foot { get; init; }

    /// <summary>Where the slope meets the shaft: the shaft's radius there, and the height.</summary>
    public required Vector2 Head { get; init; }

    /// <summary>The height of the upright toe at the foot, before the slope starts.</summary>
    public float Toe { get; init; } = 0.06f;

    private const float Thickness = 0.05f;

    public MaterialSlot Panel { get; init; } = MaterialSlot.Armor;

    public MaterialSlot Edge { get; init; } = MaterialSlot.Trim;

    public void Attach(UnitBuild u)
    {
        Vector2 shin = new(Foot.X, Foot.Y + Toe);
        float inner = Head.X - Thickness;
        Shape fin = Slab(Panel, Thickness, Thickness * 0.2f, V(inner, Foot.Y), Foot, shin, Head, V(inner, Head.Y));
        Vector2 along = Vector2.Normalize(Head - shin), across = new Vector2(along.Y, -along.X) * (Thickness * 0.15f), run = along * 0.01f;
        Shape line = Slab(Edge, Thickness * 1.05f, 0.004f, shin - run - across, Head + run - across, Head + run + across, shin - run + across);
        for (int k = 0; k < Count; k++)
        {
            float a = (Lead + (360f * k / Count)) * MathF.PI / 180f;
            Matrix4x4 turn = Matrix4x4.CreateRotationY(-a);
            u.Rigid(Bone, fin, turn);
            u.Rigid(Bone, line, turn);
        }
    }
}
