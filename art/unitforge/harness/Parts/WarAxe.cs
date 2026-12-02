using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A crude bearded war axe in <see cref="Hand"/>, aimed along <see cref="Aim"/> in the unit's stance and turned
/// <see cref="Roll"/> degrees about its haft: a banded haft, a head with a honed edge, and a back spike, or a second
/// blade in its place when <see cref="Double"/>.
/// </summary>
public sealed record WarAxe : IPart
{
    public string Hand { get; init; } = "hand.R";

    public Vector3 Aim { get; init; } = new(-0.2f, 1f, 0.1f);

    public float Size { get; init; } = 1f;

    public float Roll { get; init; }

    public MaterialSlot Haft { get; init; } = MaterialSlot.Hide;

    public MaterialSlot Bands { get; init; } = MaterialSlot.Trim;

    /// <summary>The head, its back spike and the haft's top spike.</summary>
    public MaterialSlot Head { get; init; } = MaterialSlot.Plate;

    public MaterialSlot Edge { get; init; } = MaterialSlot.Bone;

    /// <summary>Whether a second blade, the first's mirror image, takes the back spike's place: a double-bitted war axe.</summary>
    public bool Double { get; init; }

    /// <summary>The head's outline in the haft's frame, its edge to the right.</summary>
    private static Vector2[] Blade => [V(-0.017f, 0.331f), V(0.05f, 0.348f), V(0.091f, 0.29f), V(0.158f, 0.24f), V(0.187f, 0.306f), V(0.199f, 0.389f), V(0.187f, 0.472f), V(0.149f, 0.522f), V(0.091f, 0.497f), V(0.05f, 0.464f), V(-0.017f, 0.477f)];

    /// <summary>The honed edge along the head's outer curve.</summary>
    private static Vector3[] Edging => [new(0.156f, 0.252f, 0), new(0.181f, 0.306f, 0), new(0.193f, 0.389f, 0), new(0.181f, 0.468f, 0), new(0.148f, 0.512f, 0)];

    public void Attach(UnitBuild u)
    {
        Matrix4x4 fist = Rot(0, Roll) * Matrix4x4.CreateScale(Size) * Hands.Grip(u, Hand, Aim);
        u.Rigid(Hand, Tube(Haft, [new(0, -0.08f, 0), new(0, 0.55f, 0)], [0.016f, 0.017f], 7), fist);
        foreach (float y in new[] { 0.3f, 0.5f }) u.Rigid(Hand, Cyl(Bands, 0.021f, 0.024f, 8), At(0, y, 0) * fist);
        u.Rigid(Hand, Slab(Head, 0.028f, 0.009f, Blade), fist);
        u.Rigid(Hand, Tube(Edge, Edging, 0.011f, 5, 0.5f), fist);
        if (Double)
        {
            u.Rigid(Hand, Slab(Head, 0.028f, 0.009f, [.. Blade.Select(p => V(-p.X, p.Y)).Reverse()]), fist);
            u.Rigid(Hand, Tube(Edge, [.. Edging.Select(p => p with { X = -p.X })], 0.011f, 5, 0.5f), fist);
        }
        else
        {
            u.Rigid(Hand, Slab(Head, 0.024f, 0.008f, V(-0.012f, 0.377f), V(-0.108f, 0.406f), V(-0.012f, 0.44f)), fist);
        }
        u.Rigid(Hand, Spike(Head, 0.017f, 0.055f, 5), At(0, 0.54f, 0) * fist);
    }
}
