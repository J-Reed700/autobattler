using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A dual-toned closed robe split down the midline into solar and umbral halves, enveloping the torso cleanly from the
/// collarbones to above the ankles with a split hem, gilt waist sash, and optional proud armoured over-panels.
/// </summary>
public sealed record SplitRobe : IPart
{
    private static string[] Legs => ["spine.003", "spine.002", "spine.001", "hips", "thigh.L", "thigh.R", "shin.L",
        "shin.R"];

    private static readonly Vector2 Plan = new(1f, 0.9f);

    private static Vector2[] Coat =>
    [
        V(0.198f, 1.46f), V(0.218f, 1.34f), V(0.198f, 1.15f), V(0.184f, 0.98f),
        V(0.218f, 0.66f), V(0.268f, 0.3f), V(0.295f, 0.14f),
    ];

    /// <summary>The solar side (unit's right, screen-left).</summary>
    public MaterialSlot Solar { get; init; } = MaterialSlot.Plate;

    /// <summary>The umbral side (unit's left, screen-right).</summary>
    public MaterialSlot Umbral { get; init; } = MaterialSlot.Cloth;

    /// <summary>Hem trim on the solar half and sash buckle.</summary>
    public MaterialSlot SolarTrim { get; init; } = MaterialSlot.Trim;

    /// <summary>Hem trim on the umbral half.</summary>
    public MaterialSlot UmbralTrim { get; init; } = MaterialSlot.Armor;

    /// <summary>Waist sash material.</summary>
    public MaterialSlot Sash { get; init; } = MaterialSlot.Trim;

    /// <summary>
    /// Top height of the robe; defaults to full collarbones (<c>1.46f</c>), set lower (e.g. <c>1.05f</c>) under a
    /// separate cuirass.
    /// </summary>
    public float Top { get; init; } = 1.46f;

    /// <summary>Optional proud armoured over-panels on chest and hips for upgraded tiers.</summary>
    public bool Armoured { get; init; }

    public void Attach(UnitBuild u)
    {
        Vector2[] coat = Top >= 1.46f ? Coat : [.. Coat.Where(p => p.Y <= Top)];
        u.Soft(Shell(Solar, coat, 0.014f, 180f, Plan, 180f, 12), Id, Legs);
        u.Soft(Shell(Umbral, coat, 0.014f, 180f, Plan, 0f, 12), Id, Legs);
        u.Soft(Shell(SolarTrim, [V(0.296f, 0.125f), V(0.296f, 0.158f)], 0.016f, 180f, Plan, 180f, 12), Id, Legs);
        u.Soft(Shell(UmbralTrim, [V(0.296f, 0.125f), V(0.296f, 0.158f)], 0.016f, 180f, Plan, 0f, 12), Id, Legs);
        u.Rigid("hips", Shell(Sash, [V(0.194f, 0.976f), V(0.200f, 0.986f), V(0.208f, 0.996f), V(0.208f, 1.036f), V(0.200f, 1.046f), V(0.192f, 1.056f)], 0.024f, 360f, new(1f, 0.92f), 90f, 18), Id);
        u.Rigid("hips", Cyl(SolarTrim, 0.036f, 0.014f, 10).Moved(Rot(90)), At(0, 1.015f, 0.188f));
        if (!Armoured) return;
        Vector2[] chest = [V(0.206f, 1.05f), V(0.222f, 1.23f), V(0.234f, 1.36f)];
        Vector2[] hip = [V(0.256f, 0.55f), V(0.236f, 0.72f), V(0.214f, 0.98f)];
        u.Soft(Shell(SolarTrim, chest, 0.014f, 68f, Plan, 136f, 8), Id, "spine.003", "spine.002", "spine.001", "hips");
        u.Soft(Shell(UmbralTrim, chest, 0.014f, 68f, Plan, 44f, 8), Id, "spine.003", "spine.002", "spine.001", "hips");
        u.Soft(Shell(SolarTrim, hip, 0.015f, 74f, Plan, 140f, 8), Id, Legs);
        u.Soft(Shell(UmbralTrim, hip, 0.015f, 74f, Plan, 40f, 8), Id, Legs);
    }
}
