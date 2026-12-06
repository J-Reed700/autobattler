using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A ragged, fin-scalloped membrane skirt hanging from the waist over the legs: a full closed upper tunic covering
/// the hips down to mid-thigh so no bare groin gap shows, and long fin-scalloped side and rear panels draping to the
/// lower calves while leaving the plated shins visible in front.
/// </summary>
public sealed record ScallopedSkirt : IPart
{
    private static string[] Hang => ["hips", "thigh.L", "thigh.R", "shin.L", "shin.R"];

    public MaterialSlot Cloth { get; init; } = MaterialSlot.Cloth;

    public MaterialSlot Belt { get; init; } = MaterialSlot.Armor;

    /// <summary>Optional coral/shell buckle on the waist belt.</summary>
    public MaterialSlot? Buckle { get; init; }

    /// <summary>Height of the side/rear scalloped skirt hem above the floor, in metres.</summary>
    public float Hem { get; init; } = 0.28f;

    /// <summary>Height of the upper closed skirt over the hips/thighs, in metres.</summary>
    public float Apron { get; init; } = 0.56f;

    /// <summary>Outward flare of the lower skirt hem relative to the waist.</summary>
    public float Flare { get; init; } = 1.25f;

    public void Attach(UnitBuild u)
    {
        Vector2 plan = new(1f, 0.86f);
        Vector2 beltPlan = new(1.02f, 0.92f);
        float midR = float.Lerp(0.185f, 0.24f * Flare, 0.45f);
        float rim = float.Lerp(0.185f, 0.275f * Flare, (1.00f - Hem) / 0.72f);
        u.Soft(Shell(Cloth, [V(midR, Apron), V(0.2f, (1.00f + Apron) * 0.5f), V(0.185f, 1.00f)], 0.013f, 360f, plan,
            90f, 20), Id, Hang);
        Vector2[] tail = [V(rim, Hem + 0.06f), V(float.Lerp(midR, rim, 0.5f), (Apron + Hem + 0.06f) * 0.5f), V(midR,
            Apron + 0.02f)];
        u.Soft(Shell(Cloth, tail, 0.013f, 276f, plan, 270f, 18), Id, Hang);
        Scallops(u, rim, 276f, plan);
        u.Rigid("hips", Shell(Belt, [V(0.194f, 0.986f), V(0.204f, 0.996f), V(0.204f, 1.036f), V(0.194f, 1.046f)], 0.024f, 360f, beltPlan, 90f, 20), Id);
        if (Buckle is { } buckle) u.Rigid("hips", Box(buckle, 0.056f, 0.052f, 0.022f, 0.008f), At(0, 1.014f, 0.186f));
    }

    /// <summary>Ragged fin-like scallops hanging below the hem around the skirt's arc.</summary>
    private void Scallops(UnitBuild u, float rim, float sweep, Vector2 plan)
    {
        const int count = 7;
        float start = 270f - (sweep * 0.5f);
        for (int k = 0; k < count; k++)
        {
            float a = (start + ((k + 0.5f) * sweep / count)) * MathF.PI / 180f;
            float drop = 0.08f + (0.045f * ((k * 3) % 2));
            Shape tooth = Slab(Cloth, 0.012f, 0.003f, V(-0.048f, 0.02f), V(0.048f, 0.02f), V(0.016f, -drop), V(-0.018f,
                -drop * 0.85f));
            Matrix4x4 at = Matrix4x4.CreateRotationY((MathF.PI / 2f) - a) * At(rim * MathF.Cos(a), Hem + 0.055f,
                rim * plan.Y * MathF.Sin(a));
            u.Soft(tooth, at, Hang);
        }
    }
}
