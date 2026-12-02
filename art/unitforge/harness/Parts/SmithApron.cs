using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A smith's heavy leather apron: a bib over the chest, a skirt to the knees that bends with the legs, and a split up the
/// middle of the skirt so the two halves fall over each thigh. It draws no neck strap: a pack's straps over the shoulders
/// hold it, and a second pair of thin straps read as more parallel lines at board size. <see cref="Plates"/> lays a
/// blackened iron plate over the bib, for a veteran.
/// </summary>
public sealed record SmithApron : IPart
{
    private static string[] Chest => ["spine.003", "spine.002"];

    private static string[] Lap => ["spine.001", "hips", "thigh.L", "thigh.R"];

    /// <summary>The bib's fall as (radius, height), collarbone to waist.</summary>
    private static Vector2[] Bib => [V(0.13f, 1.44f), V(0.158f, 1.36f), V(0.16f, 1.26f), V(0.148f, 1.15f)];

    private static readonly Vector2 Plan = new(1f, 0.92f);

    public MaterialSlot Leather { get; init; } = MaterialSlot.Hide;

    /// <summary>An iron plate over the bib, when set.</summary>
    public MaterialSlot? Plates { get; init; }

    public void Attach(UnitBuild u)
    {
        u.Soft(Shell(Leather, Bib, 0.012f, 116f, Plan, 90f, 14), At(0, 0, -0.012f), Chest);
        foreach (float s in new[] { -1f, 1f })
        {
            u.Soft(Shell(Leather, [V(0.152f, 1.16f), V(0.175f, 1.0f), V(0.19f, 0.8f), V(0.2f, 0.6f)], 0.012f, 62f, Plan, 90f - (s * 33f), 8), At(0, 0, -0.012f), Lap);
        }
        if (Plates is { } iron) u.Soft(Shell(iron, [V(0.178f, 1.39f), V(0.176f, 1.22f)], 0.01f, 64f, Plan, 90f, 8), At(0, 0, -0.012f), Chest);
    }
}
