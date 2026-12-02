using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A lorica segmentata over the torso: girth hoops lapped one over the next from the waist up to the ribs, the lowest
/// gilded along the waist, under a breastplate across the upper chest edged at the collar. Only the waist and the collar
/// are gilded: a gilt edge on every hoop stripes the torso at board size. It bends with the standard rig's spine. Lay
/// <see cref="SegmentataShoulders"/> over the shoulders to finish it. The collar stands wide of the neck: over a bare neck,
/// wrap a <see cref="Scarf"/> in the gap, or the dark ring where the rig's neck joins its chest shows there as a
/// jagged patch under the chin.
/// </summary>
public sealed record Lorica : IPart
{
    private static string[] Torso => ["spine.001", "spine.002", "spine.003"];

    private static readonly Vector2 Plan = new(1f, 0.96f);

    /// <summary>The torso's girth as (radius, height), waist to collar, in the bind pose.</summary>
    private static Vector2[] Girth => [V(0.162f, 1.0f), V(0.162f, 1.04f), V(0.186f, 1.14f), V(0.194f, 1.27f), V(0.2f, 1.39f), V(0.176f, 1.47f)];

    public int Hoops { get; init; } = 3;

    /// <summary>The lowest hoop's lower edge.</summary>
    public float Waist { get; init; } = 1.0f;

    /// <summary>Where the hoops stop and the breastplate starts.</summary>
    public float Ribs { get; init; } = 1.34f;

    public MaterialSlot Plate { get; init; } = MaterialSlot.Armor;

    public MaterialSlot Edge { get; init; } = MaterialSlot.Trim;

    /// <summary>When set, a soldier's scarf of this material bunched round the neck inside the collar.</summary>
    public MaterialSlot? Scarf { get; init; }

    public void Attach(UnitBuild u)
    {
        float step = (Ribs - Waist) / Hoops;
        for (int k = 0; k < Hoops; k++)
        {
            float lo = Waist + (k * step), hi = lo + step + 0.01f, r = RadiusAt(lo) + 0.024f;
            u.Soft(Shell(Plate, [V(r, lo), V(RadiusAt(hi) + 0.016f, hi)], 0.016f, 360f, Plan, 90f, 18), Id, Torso);
        }
        float waist = RadiusAt(Waist) + 0.024f;
        u.Soft(Shell(Edge, [V(waist + 0.003f, Waist - 0.002f), V(waist + 0.002f, Waist + 0.016f)], 0.012f, 360f, Plan, 90f, 18), Id, Torso);
        u.Soft(Shell(Plate, [V(RadiusAt(Ribs) + 0.022f, Ribs), V(0.218f, 1.4f), V(0.19f, 1.47f)], 0.018f, 360f, Plan, 90f, 18), Id, Torso);
        u.Soft(Shell(Edge, [V(0.193f, 1.462f), V(0.183f, 1.482f)], 0.012f, 360f, Plan, 90f, 18), Id, Torso);
        if (Scarf is { } scarf) u.Soft(Shell(scarf, [V(0.17f, 1.46f), V(0.125f, 1.5f), V(0.085f, 1.53f)], 0.024f, 360f, new(1f, 0.92f), 90f, 18), Id, "spine.003", "neck");
    }

    /// <summary>The torso's radius at a height, between the rows of <see cref="Girth"/>.</summary>
    private static float RadiusAt(float y)
    {
        int k = 0;
        while (k < Girth.Length - 2 && Girth[k + 1].Y < y) k++;
        float t = Math.Clamp((y - Girth[k].Y) / (Girth[k + 1].Y - Girth[k].Y), 0f, 1f);
        return float.Lerp(Girth[k].X, Girth[k + 1].X, t);
    }
}
