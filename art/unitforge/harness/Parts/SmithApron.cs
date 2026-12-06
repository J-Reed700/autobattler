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

    private static readonly Vector2 Plan = new(1f, 0.92f);

    public MaterialSlot Leather { get; init; } = MaterialSlot.Hide;

    /// <summary>Draws the chest bib above the waist; disable when worn under a cuirass.</summary>
    public bool Bib { get; init; } = true;

    /// <summary>Scales the apron's horizontal/depth plan round the torso.</summary>
    public float Width { get; init; } = 1f;

    /// <summary>An iron plate over the bib, when set.</summary>
    public MaterialSlot? Plates { get; init; }

    public void Attach(UnitBuild u)
    {
        Vector2 plan = new(Plan.X * Width, Plan.Y * Width);
        Vector2 skirtPlan = new(1.02f * Width, 0.94f * Width);
        if (Bib) u.Soft(Shell(Leather, BibProfile, 0.012f, 116f, plan, 90f, 14), At(0, 0, -0.012f), Chest);
        u.Soft(Shell(Leather, [V(0.190f, 0.60f), V(0.184f, 0.80f), V(0.172f, 1.00f), V(0.156f, 1.16f)],
            0.013f, 134f, skirtPlan, 90f, 14), At(0, 0, -0.012f), Lap);
        if (Plates is { } iron) u.Soft(Shell(iron, [V(0.178f, 1.39f), V(0.176f, 1.22f)], 0.01f, 64f, plan, 90f, 8), At(0, 0, -0.012f), Chest);
    }

    private static Vector2[] BibProfile => [V(0.13f, 1.44f), V(0.158f, 1.36f), V(0.16f, 1.26f), V(0.148f, 1.15f)];
}
