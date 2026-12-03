using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A stiff flared fan collar rising from the upper back behind the head, edged along its rim in trim. Mounted on
/// <c>spine.003</c> so it frames the head and shoulders cleanly.
/// </summary>
public sealed record FanCollar : IPart
{
    public MaterialSlot Cloth { get; init; } = MaterialSlot.Armor;

    public MaterialSlot Trim { get; init; } = MaterialSlot.Trim;

    /// <summary>Scales the collar's height and flare above the shoulders.</summary>
    public float Scale { get; init; } = 1f;

    /// <summary>Wall thickness of the stiff collar shell.</summary>
    public float Thickness { get; init; } = 0.022f;

    public void Attach(UnitBuild u)
    {
        float h = 1.48f + (0.28f * Scale), r = 0.165f + (0.115f * Scale);
        Vector2[] profile = [V(0.165f, 1.44f), V(0.19f, 1.54f), V(r - 0.02f, h - 0.06f), V(r, h)];
        Matrix4x4 at = At(0, 0, -0.03f);
        u.Rigid("spine.003", Shell(Cloth, profile, Thickness, 148f, new(1.1f, 0.78f), 270f, 18), at);
        u.Rigid("spine.003", Shell(Trim, [V(r - 0.006f, h - 0.03f), V(r + 0.004f, h + 0.006f)],
            Thickness + 0.006f, 152f, new(1.1f, 0.78f), 270f, 18), at);
    }
}
