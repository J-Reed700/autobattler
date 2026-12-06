using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A military field poncho draped from the collar over the shoulders and tapering to a V-pointed hem at the hips,
/// leaving the arms free. Supports an optional ballistic chest plate strapped over the front for elite variants and a
/// waist belt with power cells.
/// </summary>
public sealed record Poncho : IPart
{
    private static string[] MantleBones => ["spine.003", "spine.002", "spine.001", "hips", "thigh.R"];

    private static Vector2[] Cape =>
        [V(0.228f, 1.0f), V(0.214f, 1.12f), V(0.205f, 1.26f), V(0.198f, 1.4f), V(0.136f, 1.51f)];

    private static readonly Vector2 Plan = new(0.96f, 0.9f);

    public MaterialSlot Cloth { get; init; } = MaterialSlot.Cloth;

    /// <summary>A subtle trim along the poncho's hem, when set.</summary>
    public MaterialSlot? Hem { get; init; }

    public MaterialSlot Belt { get; init; } = MaterialSlot.Hide;

    /// <summary>An optional ballistic chest plate strapped over the poncho front.</summary>
    public MaterialSlot? Armor { get; init; }

    /// <summary>Power cells clipped to the belt, when set.</summary>
    public MaterialSlot? Cells { get; init; }

    /// <summary>Scales the poncho's width and depth round the torso.</summary>
    public float Girth { get; init; } = 1f;

    public void Attach(UnitBuild u)
    {
        Matrix4x4 wide = Matrix4x4.CreateScale(Girth, 1f, Girth) * At(0, 0, -0.01f);
        u.Soft(Shell(Cloth, [V(0.212f, 1.37f), V(0.196f, 1.45f), V(0.136f, 1.51f), V(0.12f, 1.555f)],
            0.014f, 360f, Plan, 90f, 20), wide, "spine.003", "neck");
        float halfSpanRad = 48f * MathF.PI / 180f;
        float DipAt(float ang)
        {
            float d = MathF.Abs(MathF.Atan2(MathF.Sin(ang - (MathF.PI / 2f)), MathF.Cos(ang - (MathF.PI / 2f))));
            return d < halfSpanRad ? 0.15f * (1f - (d / halfSpanRad)) : 0f;
        }
        var cInner = Cape.Select(p => V(p.X - 0.014f, p.Y)).Reverse().ToList();
        var cLoop = new List<Vector2>(Cape);
        cLoop.AddRange(cInner);
        cLoop.Add(Cape[0]);
        u.Soft(Shape.Lathe(Cloth, cLoop, 28, radii: Plan, sweepDegrees: 360f, startDegrees: -90f,
            dipY: (idx, ang) => (idx == 0 || idx == 9 || idx == 10) ? DipAt(ang) : 0f), wide, MantleBones);
        if (Hem is { } hem)
        {
            Vector2[] hemProf = [V(0.23f, 0.99f), V(0.23f, 1.016f)];
            var hInner = hemProf.Select(p => V(p.X - 0.014f, p.Y)).Reverse().ToList();
            var hLoop = new List<Vector2>(hemProf);
            hLoop.AddRange(hInner);
            hLoop.Add(hemProf[0]);
            u.Soft(Shape.Lathe(hem, hLoop, 28, radii: Plan, sweepDegrees: 360f, startDegrees: -90f,
                dipY: (_, ang) => DipAt(ang)), wide, MantleBones);
        }
        u.Rigid("hips", Shell(Belt, [V(0.230f, 1.008f), V(0.238f, 1.018f), V(0.238f, 1.066f), V(0.230f, 1.076f)],
            0.022f, 360f, Plan, 90f, 20), wide);
        if (Cells is { } cell)
        {
            u.Pair("hips", Box(Belt, 0.052f, 0.076f, 0.042f, 0.008f), At(0.115f, 1.04f, 0.208f) * wide);
            u.Pair("hips", Box(cell, 0.032f, 0.054f, 0.028f, 0.006f), At(0.115f, 1.04f, 0.222f) * wide);
        }
        if (Armor is { } plate)
        {
            u.Rigid("spine.002", Box(plate, 0.23f, 0.22f, 0.056f, 0.014f), At(0, 1.31f, 0.202f) * wide);
        }
    }
}
