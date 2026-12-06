using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A closed robe flaring from the chest to a trimmed hem at the ankles, falling in a few deep folds below a sash with a hanging
/// tail, and bell sleeves cuffed in trim, bending with the standard rig's legs.
/// </summary>
public sealed record Robe : IPart
{
    private static string[] Legs => ["spine.002", "spine.001", "hips", "thigh.L", "thigh.R", "shin.L", "shin.R"];

    private static readonly Vector2 Plan = new(1f, 0.8f);

    public MaterialSlot Cloth { get; init; } = MaterialSlot.Cloth;

    /// <summary>The hem and the cuffs.</summary>
    public MaterialSlot Trim { get; init; } = MaterialSlot.Trim;

    public MaterialSlot? Sash { get; init; } = MaterialSlot.Stone;

    /// <summary>A disc clasping the sash at the front, when set.</summary>
    public MaterialSlot? Buckle { get; init; }

    /// <summary>Which forearms wear the bell sleeves: both by default.</summary>
    public Sides Sleeves { get; init; } = Sides.Both;

    /// <summary>
    /// Top height of the torso shell in bind space; raise to 1.45 to cover bare upper-chest rig seams.
    /// </summary>
    public float Top { get; init; } = 1.3f;

    /// <summary>The coat's fall as (radius, height), chest to hem.</summary>
    private Vector2[] Coat => Top > 1.31f
        ? [V(0.165f, Top), V(0.184f, 1.37f), V(0.168f, 1.3f), V(0.15f, 1.12f), V(0.172f, 0.96f), V(0.215f, 0.66f),
            V(0.27f, 0.3f), V(0.3f, 0.12f)]
        : [V(0.165f, 1.3f), V(0.15f, 1.12f), V(0.172f, 0.96f), V(0.215f, 0.66f), V(0.27f, 0.3f), V(0.3f, 0.12f)];

    /// <summary>Where the folds fall, in degrees round the hem from the right side (90 is the front).</summary>
    private static float[] Folds => [60f, 98f, 126f];

    public void Attach(UnitBuild u)
    {
        u.Soft(Shell(Cloth, Coat, 0.012f, 360f, Plan, 90f, 20), At(0, 0, -0.01f), Legs);
        foreach (float fold in Folds) u.Soft(Fold(fold), At(0, 0, -0.01f), Legs);
        u.Soft(Shell(Trim, [V(0.301f, 0.105f), V(0.301f, 0.135f)], 0.014f, 360f, Plan, 90f, 20), At(0, 0, -0.01f),
            Legs);
        if (Sash is { } sash)
        {
            u.Rigid("hips", Shell(sash, [V(0.176f, 0.99f), V(0.168f, 1.05f)], 0.02f, 360f, new(1f, 0.82f), 90f, 18), Id);
            if (Buckle is { } buckle) u.Rigid("hips", Cyl(buckle, 0.034f, 0.014f, 10).Moved(Rot(90)), At(0, 1.02f, 0.146f));
            Vector3[] tail = [new(0.06f, 1.0f, 0.146f), new(0.066f, 0.85f, 0.152f), new(0.072f, 0.7f, 0.16f)];
            u.Soft(Tube(sash, tail, [0.022f, 0.022f, 0.018f], 6, 0.3f, Vector3.UnitZ), Id, "hips", "thigh.L");
        }
        if (Sleeves == Sides.None) return;
        Matrix4x4 sleeve = Rot(0, 0, -90) * At(0.466f, 1.441f, -0.068f);
        Seat arm = Seat.On("forearm.L");
        Sided.Put(u, arm, Sleeves, Shell(Cloth, [V(0.05f, -0.03f), V(0.056f, 0.08f), V(0.066f, 0.17f), V(0.082f,
            0.255f)], 0.01f, 360f, null, 90f, 14), sleeve);
        Sided.Put(u, arm, Sleeves, Shell(Trim, [V(0.083f, 0.235f), V(0.086f, 0.262f)], 0.012f, 360f, null, 90f, 14),
            sleeve);
    }

    /// <summary>
    /// A fold standing out of the coat from below the sash to the hem, widening as it falls. It is sunk to
    /// <see cref="Sink"/> of its own radius, so it meets the coat at a shallow angle: a fold standing on the coat meets it
    /// square, and the edge pass inks that seam in broken dashes.
    /// </summary>
    private Shape Fold(float degrees)
    {
        float a = degrees * MathF.PI / 180f;
        float[] radii = [0.006f, 0.016f, 0.024f, 0.028f];
        Vector3[] line = [.. Coat.Skip(Top > 1.31f ? 4 : 2).Select((p,
            k) => p with { X = p.X - (Sink * radii[k]) }).Select(p => new Vector3(p.X * MathF.Cos(a), p.Y,
            p.X * Plan.Y * MathF.Sin(a)))];
        return Tube(Cloth, line, radii, 8, 0.55f, new Vector3(MathF.Cos(a), 0, MathF.Sin(a)));
    }

    /// <summary>How deep a fold's axis lies under the coat, against the fold's radius.</summary>
    private const float Sink = 0.55f;
}
