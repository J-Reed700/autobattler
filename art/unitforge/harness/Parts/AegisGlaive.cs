using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A giant glaive gripped in <see cref="Hand"/> and held upright along <see cref="Aim"/>, planted point-down beside the
/// wielder: a slim shaft running well below the fist to a grounded butt spike and up to a hex guard under a great
/// single-edged blade. The blade's cutting edge bows out toward the enemy and burns with a hardlight <see
/// cref="Edge"/>; a <see cref="Blade"/> of hardlight makes it a blade of light throughout. <see cref="Reach"/> sets the
/// blade's length and <see cref="Breadth"/> its width, and a <see cref="Banner"/> hangs from the shaft just under the
/// guard. An Aegis greatsword on a pole, a bladed standard.
/// </summary>
public sealed record AegisGlaive : IPart
{
    public string Hand { get; init; } = "hand.R";

    /// <summary>The way the glaive runs from the butt toward the point, in the unit's stance.</summary>
    public Vector3 Aim { get; init; } = Vector3.UnitY;

    /// <summary>The shaft above the fist, up to the foot of the blade.</summary>
    public float Length { get; init; } = 0.5f;

    /// <summary>The shaft below the fist, down to the butt.</summary>
    public float Butt { get; init; } = 1.05f;

    /// <summary>The blade's length from guard to point.</summary>
    public float Reach { get; init; } = 0.55f;

    /// <summary>The blade's half width at its belly.</summary>
    public float Breadth { get; init; } = 0.06f;

    /// <summary>The hex guard's radius under the blade.</summary>
    public float Guard { get; init; } = 0.07f;

    public MaterialSlot Blade { get; init; } = MaterialSlot.Plate;

    public MaterialSlot Shaft { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>The guard, the shaft's bands and the butt.</summary>
    public MaterialSlot Trim { get; init; } = MaterialSlot.Trim;

    /// <summary>The hardlight cutting edge and the glowing seams on the shaft.</summary>
    public MaterialSlot Edge { get; init; } = MaterialSlot.Energy;

    /// <summary>
    /// A banner hung just under the guard, when set; its pole, lean and anchor are filled in from the glaive.
    /// </summary>
    public PoleBanner? Banner { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 fist = Hands.Grip(u, Hand, Aim);
        u.Rigid(Hand, Tube(Shaft, [new(0, -Butt, 0), new(0, -0.12f, 0), new(0, -0.08f, 0), new(0, 0.1f, 0), new(0,
            0.14f, 0), new(0, Length, 0)], [0.02f, 0.02f, 0.015f, 0.015f, 0.02f, 0.02f], 8), fist);
        u.Rigid(Hand, Spike(Trim, 0.022f, 0.1f, 6), Rot(0, 0, 180) * At(0, -Butt, 0) * fist);
        u.Rigid(Hand, Cyl(Trim, 0.038f, 0.03f, 8), At(0, 0.14f, 0) * fist);
        u.Rigid(Hand, Cyl(Trim, 0.038f, 0.03f, 8), At(0, Length * 0.45f, 0) * fist);
        u.Rigid(Hand, Cyl(Trim, 0.038f, 0.03f, 8), At(0, Length * 0.74f, 0) * fist);
        u.Rigid(Hand, Cyl(Trim, Guard, 0.03f, 6), At(0, Length, 0) * fist);
        u.Rigid(Hand, Cyl(Shaft, 0.03f, 0.06f, 8), At(0, Length + 0.04f, 0) * fist);
        BladeAt(u, At(0, Length + 0.05f, 0) * fist);
        if (Banner is { } banner) Hung(u, fist, banner);
    }

    /// <summary>
    /// The blade in its own frame (+Y toward the point, +X toward the cutting edge): a straight spine, a belly bowing
    /// out on the edge side and a point swept forward, with a hardlight edge laid along the belly.
    /// </summary>
    private void BladeAt(UnitBuild u, Matrix4x4 at)
    {
        float w = Breadth, h = Reach;
        Vector2[] outline = [V(-0.3f * w, 0), V(-0.36f * w, 0.3f * h), V(-0.26f * w, 0.66f * h), V(0f, 0.93f * h),
            V(0.5f * w, h), V(1.02f * w, 0.74f * h), V(1.16f * w, 0.42f * h), V(0.92f * w, 0.13f * h),
            V(0.4f * w, 0)];
        Vector2[] edge = [V(0.52f * w, h * 0.99f), V(1.02f * w, 0.74f * h), V(1.16f * w, 0.42f * h),
            V(0.92f * w, 0.13f * h), V(0.55f * w, 0.1f * h), V(0.82f * w, 0.42f * h), V(0.8f * w, 0.74f * h)];
        u.Rigid(Hand, Slab(Blade, 0.014f, 0.004f, outline), at);
        u.Rigid(Hand, Slab(Edge, 0.018f, 0.002f, edge), at);
    }

    /// <summary>The banner, hung from the shaft just under the guard.</summary>
    private void Hung(UnitBuild u, Matrix4x4 fist, PoleBanner banner)
    {
        Vector3 hang = Vector3.Transform(new Vector3(0, Length - 0.08f, 0), fist);
        (banner with { Bone = Hand, Hang = hang, Lean = Aim }).Attach(u);
    }
}
