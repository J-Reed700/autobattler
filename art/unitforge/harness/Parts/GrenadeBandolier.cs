using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A bandolier slung from the left shoulder to the right hip over a coat, with a row of round grenades on the chest:
/// each a plain iron ball with a fuse cap on top. A glowing band round each read as a row of orange specks at token size.
/// It follows the chest as the stance bends it.
/// </summary>
public sealed record GrenadeBandolier : IPart
{
    private static string[] Chest => ["spine.003", "spine.002", "spine.001"];

    /// <summary>The strap's line over the front, shoulder to hip, lying on a coat's chest.</summary>
    private static Vector3[] Front =>
    [
        new(0.15f, 1.47f, 0.08f), new(0.12f, 1.4f, 0.15f), new(0.04f, 1.3f, 0.182f), new(-0.05f, 1.19f, 0.178f), new(-0.14f, 1.08f, 0.118f),
        new(-0.19f, 1.0f, 0.03f),
    ];

    public MaterialSlot Strap { get; init; } = MaterialSlot.Hide;

    public MaterialSlot Shells { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Caps { get; init; } = MaterialSlot.Trim;

    public int Count { get; init; } = 4;

    public float Radius { get; init; } = 0.036f;

    /// <summary>Widens the strap's line round the spine, to lie on a thickened torso or coat.</summary>
    public float Girth { get; init; } = 1f;

    public void Attach(UnitBuild u)
    {
        u.Soft(Tube(Strap, [.. Front.Select(Wide)], 0.024f, 6, 0.35f, Vector3.UnitZ), Id, Chest);
        for (int k = 0; k < Count; k++)
        {
            Vector3 on = Wide(Along((k + 0.6f) / (Count + 0.4f)));
            Vector3 outward = Vector3.Normalize(new Vector3(on.X * 0.6f, 0f, 1f));
            Vector3 c = on + (outward * (Radius * 0.8f));
            u.Soft(Ball(Shells, Radius, 12), At(c.X, c.Y, c.Z), Chest);
            u.Soft(Cyl(Caps, 0.012f, 0.02f, 8), At(c.X, c.Y + Radius + 0.006f, c.Z), Chest);
        }
    }

    private Vector3 Wide(Vector3 p) => new(p.X * Girth, p.Y, p.Z * Girth);

    /// <summary>The point <paramref name="t"/> of the way down the strap's chest stretch, from the shoulder to the belly.</summary>
    private static Vector3 Along(float t)
    {
        float at = t * 3f;
        int k = Math.Min((int)at, 2);
        return Vector3.Lerp(Front[k], Front[k + 1], at - k);
    }
}
