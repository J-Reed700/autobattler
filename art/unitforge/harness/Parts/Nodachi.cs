using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A curved nodachi gripped in <see cref="Hand"/> along <see cref="Aim"/>, optionally paired with its long curved
/// scabbard gripped in <see cref="ScabbardHand"/> along <see cref="ScabbardAim"/> for an iaido draw pose.
/// </summary>
public sealed record Nodachi : IPart
{
    private const int Steps = 9;

    public string Hand { get; init; } = "hand.R";

    public Vector3 Aim { get; init; } = new(-0.75f, 0.55f, 0.3f);

    /// <summary>When set, a long curved scabbard is gripped in this hand at the hip.</summary>
    public string? ScabbardHand { get; init; } = "hand.L";

    public Vector3 ScabbardAim { get; init; } = new(-0.6f, 0.25f, 0.55f);

    public float Length { get; init; } = 0.78f;

    public float Width { get; init; } = 0.036f;

    public float Curve { get; init; } = 0.1f;

    public float ScabbardLength { get; init; } = 0.85f;

    public MaterialSlot Blade { get; init; } = MaterialSlot.Plate;

    public MaterialSlot Grip { get; init; } = MaterialSlot.Cloth;

    public MaterialSlot Fittings { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Sheath { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>Optional glowing cutting edge along the curved blade.</summary>
    public MaterialSlot? Edge { get; init; }

    /// <summary>Optional glowing fuller/spine inlay down the blade.</summary>
    public MaterialSlot? Fuller { get; init; }

    /// <summary>Optional glowing collar (habaki) at the blade's base above the guard.</summary>
    public MaterialSlot? Collar { get; init; }

    /// <summary>Radius of the circular tsuba handguard.</summary>
    public float Guard { get; init; } = 0.044f;

    public void Attach(UnitBuild u)
    {
        Matrix4x4 fist = Hands.Grip(u, Hand, Aim);
        u.Rigid(Hand, Tube(Grip, [new(0, -0.13f, 0), new(0, 0.085f, 0)], 0.016f, 7), fist);
        u.Rigid(Hand, Ball(Fittings, 0.024f, 0.022f, 0.016f, 10, 5), At(0, -0.145f, 0) * fist);
        u.Rigid(Hand, Cyl(Fittings, Guard, 0.015f, 12), At(0, 0.092f, 0) * fist);
        if (Collar is { } collar) u.Rigid(Hand, Box(collar, Width * 1.15f, 0.04f, 0.02f, 0.004f), At(0, 0.118f,
            0) * fist);
        Vector2[] spine = Side(1f, 0f), edge = Side(-1f, 0f);
        u.Rigid(Hand, Slab(Blade, 0.012f, 0.004f, [.. spine, .. edge.Reverse()]), fist);
        if (Edge is { } glow) u.Rigid(Hand, Slab(glow, 0.016f, 0.002f, [.. Side(-1f, 0.55f), .. edge.Reverse()]), fist);
        if (Fuller is { } groove)
        {
            u.Rigid(Hand, Slab(groove, 0.016f, 0.002f, [.. Side(0.22f, 0f).Skip(1).Take(Steps - 3), .. Side(-0.18f,
                0f).Skip(1).Take(Steps - 3).Reverse()]), fist);
        }
        if (ScabbardHand is { } sh) AttachScabbard(u, sh);
    }

    private void AttachScabbard(UnitBuild u, string hand)
    {
        Matrix4x4 fist = Hands.Grip(u, hand, ScabbardAim);
        float len = ScabbardLength;
        Vector3[] path = Enumerable.Range(0, 6).Select(k =>
        {
            float t = k / 5f, y = 0.08f - (len * t), x = Curve * 0.7f * t * t;
            return new Vector3(x, y, 0);
        }).ToArray();
        u.Rigid(hand, Tube(Sheath, path, 0.016f, 8, 0.65f, Vector3.UnitZ), fist);
        u.Rigid(hand, Cyl(Fittings, 0.022f, 0.026f, 8), At(0, 0.06f, 0) * fist);
        u.Rigid(hand, Cyl(Fittings, 0.02f, 0.045f, 8), At(0, -0.05f, 0) * fist);
        u.Rigid(hand, Ball(Fittings, 0.02f, 0.03f, 0.015f, 8, 5), At(path[^1]) * fist);
    }

    private Vector2[] Side(float side, float inset)
    {
        var pts = new Vector2[Steps];
        for (int k = 0; k < Steps; k++)
        {
            float t = k / (Steps - 1f), half = Width * 0.5f * (1f - (0.72f * MathF.Pow(t, 2.5f))) * (1f - inset);
            float x = -(Curve * t * t) + (side * half);
            pts[k] = V(x, 0.1f + (Length * t));
        }
        return pts;
    }
}
