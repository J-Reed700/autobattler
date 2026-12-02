using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A curved sabre gripped in <see cref="Hand"/> and raised along <see cref="Aim"/>: a wrapped grip, a pommel, a knuckle
/// guard bar, and a broad blade that sweeps away from the viewer's line of the arm in one even crescent, its spine on
/// the outer curve and its cutting edge on the inner one, or the other way about when <see cref="EdgeOut"/> is set. A
/// <see cref="Edge"/> lights the cutting edge along its length, so the blade reads as a bright crescent, and a <see
/// cref="Fuller"/> adds a second lit line down the flat. Also a scimitar or a kukri, by <see cref="Length"/> and <see
/// cref="Bend"/>.
/// </summary>
public sealed record CrescentSabre : IPart
{
    private const int Steps = 9;

    public string Hand { get; init; } = "hand.R";

    public Vector3 Aim { get; init; } = new(-0.45f, 1f, 0.35f);

    /// <summary>
    /// Bows the blade toward the knuckles side instead, so the cutting edge sits on the outside of the curve.
    /// </summary>
    public bool EdgeOut { get; init; }

    /// <summary>The blade's length from the guard to the tip.</summary>
    public float Length { get; init; } = 0.7f;

    /// <summary>How far the tip sits to the spine side of the guard's line.</summary>
    public float Bend { get; init; } = 0.17f;

    /// <summary>The blade's half width at the guard.</summary>
    public float Width { get; init; } = 0.034f;

    public MaterialSlot Blade { get; init; } = MaterialSlot.Plate;

    public MaterialSlot Grip { get; init; } = MaterialSlot.Hide;

    /// <summary>The pommel and the guard.</summary>
    public MaterialSlot Fittings { get; init; } = MaterialSlot.Gold;

    /// <summary>The glowing cutting edge, when set.</summary>
    public MaterialSlot? Edge { get; init; }

    /// <summary>When set, a glowing groove down the middle of the blade.</summary>
    public MaterialSlot? Fuller { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 fist = Hands.Grip(u, Hand, Aim);
        u.Rigid(Hand, Tube(Grip, [new(0, -0.1f, 0), new(0, 0.085f, 0)], 0.016f, 7), fist);
        u.Rigid(Hand, Ball(Fittings, 0.027f, 0.027f, 0.016f, 10, 5), At(0, -0.118f, 0) * fist);
        Vector3[] guard = [new(-0.07f, 0.07f, 0), new(-0.03f, 0.092f, 0), new(0.03f, 0.092f, 0), new(0.075f, 0.1f, 0)];
        u.Rigid(Hand, Tube(Fittings, guard, [0.011f, 0.014f, 0.014f, 0.011f], 6), fist);
        Vector2[] spine = Side(1f, 0f), edge = Side(-1f, 0f);
        u.Rigid(Hand, Slab(Blade, 0.012f, 0.004f, [.. spine, .. edge.Reverse()]), fist);
        if (Edge is { } glow) u.Rigid(Hand, Slab(glow, 0.016f, 0.002f, [.. Side(-1f, 0.28f), .. edge.Reverse()]), fist);
        if (Fuller is { } groove) u.Rigid(Hand, Slab(groove, 0.016f, 0.002f, [.. Side(0.15f,
            0f).Skip(1).Take(Steps - 3), .. Side(-0.15f, 0f).Skip(1).Take(Steps - 3).Reverse()]), fist);
    }

    /// <summary>
    /// One edge of the blade from the guard to the tip: <paramref name="side"/> 1 is the spine, -1 the edge, shrunk by
    /// <paramref name="inset"/> of the half width.
    /// </summary>
    private Vector2[] Side(float side, float inset)
    {
        var points = new Vector2[Steps];
        for (int k = 0; k < Steps; k++)
        {
            float t = k / (Steps - 1f), half = Width * (1f - (0.85f * MathF.Pow(t, 2.2f))) * (1f - inset);
            float x = (Bend * t * t) + (side * half);
            points[k] = V(EdgeOut ? -x : x, 0.1f + (Length * t));
        }
        return points;
    }
}
