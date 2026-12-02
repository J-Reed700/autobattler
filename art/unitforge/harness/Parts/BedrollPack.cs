using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A horizontal bedroll pack strapped across the upper back behind the shoulders, with two cinch straps and optional
/// armored end caps for elite variants.
/// </summary>
public sealed record BedrollPack : IPart
{
    public Vector3 Mount { get; init; } = new(0f, 1.38f, -0.22f);

    public float Width { get; init; } = 0.38f;

    public float Radius { get; init; } = 0.072f;

    public MaterialSlot Cloth { get; init; } = MaterialSlot.Cloth;

    public MaterialSlot Straps { get; init; } = MaterialSlot.Hide;

    /// <summary>Armored end caps on the bedroll, when set.</summary>
    public MaterialSlot? Caps { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 roll = Rot(0, 0, 90f) * At(Mount);
        u.Rigid("spine.003", Cyl(Cloth, Radius, Width, 12), roll);
        foreach (float x in new[] { -Width * 0.28f, Width * 0.28f })
        {
            u.Rigid("spine.003", Cyl(Straps, Radius + 0.008f, 0.026f, 12), At(0, x, 0) * roll);
        }
        if (Caps is { } caps)
        {
            foreach (float x in new[] { -Width * 0.48f, Width * 0.48f })
            {
                u.Rigid("spine.003", Cyl(caps, Radius + 0.01f, 0.036f, 12), At(0, x, 0) * roll);
            }
        }
    }
}
