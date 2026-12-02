using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A slender lance held in two fists along <see cref="Aim"/> in the unit's stance: one dark shaft of one thickness, a
/// single piece on the front fist's frame running from the butt below the rear fist through both fists to a long
/// glowing taper, with a gilt vamplate (a round hand guard) before the front fist and floating rings turned round it.
/// Both hands close round the one shaft, so pose both fists on one line along <see cref="Aim"/>, <see cref="Span"/>
/// apart. A glowing <see cref="Blade"/> can swell the point into a leaf. Hands grip it (<see cref="Hands.Grip"/>).
/// </summary>
public sealed record NeedleLance : IPart
{
    /// <summary>The shaft's radius, thin enough to stay within the wrapped fingers.</summary>
    private const float Haft = 0.016f;

    public string Hand { get; init; } = "hand.R";

    /// <summary>
    /// The fist nearer the butt, which grips the same shaft a forearm's length behind <see cref="Hand"/>.
    /// </summary>
    public string Rear { get; init; } = "hand.L";

    /// <summary>The way the lance runs from the butt to the point, in the unit's stance.</summary>
    public Vector3 Aim { get; init; } = new(-0.5f, 1f, 0.1f);

    /// <summary>The shaft's length from the front fist to the point, and from that fist back to the butt.</summary>
    public float Above { get; init; } = 1.2f;

    public float Below { get; init; } = 0.45f;

    /// <summary>
    /// How far the front fist stands from the rear one along the shaft; the one shaft runs between them.
    /// </summary>
    public float Span { get; init; } = 0.3f;

    /// <summary>
    /// The distances along the shaft from the front fist at which a ring floats, and each ring's radius.
    /// </summary>
    public IReadOnlyList<float> Rings { get; init; } = [0.4f, 0.7f, 1f];

    public float RingSize { get; init; } = 0.06f;

    public MaterialSlot Shaft { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>The rings' metal and the butt cap.</summary>
    public MaterialSlot Fittings { get; init; } = MaterialSlot.Trim;

    /// <summary>The glowing point, and the glow inside each ring.</summary>
    public MaterialSlot Glow { get; init; } = MaterialSlot.Energy;

    /// <summary>When set, how wide the glowing point swells into a leaf, in metres.</summary>
    public float? Blade { get; init; }

    public void Attach(UnitBuild u)
    {
        Vector3 aim = Vector3.Normalize(Aim);
        Matrix4x4 front = Hands.Grip(u, Hand, aim);
        Hands.Grip(u, Rear, aim);
        float tip = Above - 0.3f, butt = -(Span + Below);
        u.Rigid(Hand, Tube(Shaft, [new(0, butt, 0), new(0, tip, 0)], [Haft, 0.02f], 8), front);
        u.Rigid(Hand, Tube(Glow, [new(0, tip - 0.2f, 0), new(0, Above, 0)], [0.024f, 0.003f], 6), front);
        u.Rigid(Hand, Tube(Fittings, [new(0, 0.07f, 0), new(0, 0.1f, 0), new(0, 0.2f, 0)], [0.07f, 0.06f, 0.026f], 10),
            front);
        u.Rigid(Hand, Cyl(Fittings, 0.026f, 0.04f, 8), At(0, butt, 0) * front);
        if (Blade is { } width) u.Rigid(Hand, Slab(Glow, 0.014f, 0.004f, V(0, tip - 0.2f), V(width / 2f, tip - 0.1f),
            V(0, Above), V(-width / 2f, tip - 0.1f)), front);
        foreach (float y in Rings)
        {
            u.Rigid(Hand, Torus.Of(Fittings, RingSize, 0.011f, 14, 6), At(0, y, 0) * front);
            u.Rigid(Hand, Torus.Of(Glow, RingSize * 0.74f, 0.006f, 12, 5), At(0, y, 0) * front);
        }
    }
}
