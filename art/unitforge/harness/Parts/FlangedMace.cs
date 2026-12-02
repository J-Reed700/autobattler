using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A flanged mace in <see cref="Hand"/>, aimed along <see cref="Aim"/> in the unit's stance: a wrapped grip and pommel, a
/// plain haft (a <see cref="Shaft"/> thickens it past a collar), and a head of flanges radiating round a collar, capped
/// with a short spike. A <see cref="Core"/> fills the head between the flanges. The hand grips it (<see cref="Hands.Grip"/>).
/// </summary>
public sealed record FlangedMace : IPart
{
    public string Hand { get; init; } = "hand.R";

    public Vector3 Aim { get; init; } = new(-0.35f, 1f, 0.3f);

    /// <summary>Turns the head about the haft, in degrees.</summary>
    public float Roll { get; init; }

    public float Size { get; init; } = 1f;

    /// <summary>Lengthens the haft; the head rides out at its end.</summary>
    public float Reach { get; init; } = 1f;

    /// <summary>Swells the head about its collar, leaving the grip and the haft alone.</summary>
    public float Heft { get; init; } = 1f;

    /// <summary>Thickens the haft past the grip, collared where it leaves the fist: above 1 for a heavy shaft.</summary>
    public float Shaft { get; init; } = 1f;

    public MaterialSlot Haft { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Grip { get; init; } = MaterialSlot.Hide;

    /// <summary>The flanges, the collar, the pommel and the spike.</summary>
    public MaterialSlot Head { get; init; } = MaterialSlot.Trim;

    /// <summary>When set, a core in this slot fills the head between the flanges: a glow burns there, rust corrodes it.</summary>
    public MaterialSlot? Core { get; init; }

    public int Flanges { get; init; } = 6;

    public void Attach(UnitBuild u)
    {
        Matrix4x4 fist = Rot(0, Roll) * Matrix4x4.CreateScale(Size) * Hands.Grip(u, Hand, Aim);
        u.Rigid(Hand, Tube(Grip, [new(0, -0.095f, 0), new(0, 0.09f, 0)], 0.016f, 7), fist);
        u.Rigid(Hand, Ball(Head, 0.026f, 0.022f, 0.026f, 8, 5), At(0, -0.11f, 0) * fist);
        float stretch = 0.37f * (Reach - 1f);
        u.Rigid(Hand, Tube(Haft, [new(0, 0.09f, 0), new(0, 0.46f + stretch, 0)], [0.016f * Shaft, 0.014f * Shaft], 7), fist);
        if (Shaft > 1f) u.Rigid(Hand, Cyl(Head, 0.02f * Shaft, 0.03f, 8), At(0, 0.105f, 0) * fist);
        Matrix4x4 head = Matrix4x4.CreateScale(Heft, new Vector3(0, 0.43f, 0)) * At(0, stretch, 0) * fist;
        u.Rigid(Hand, Cyl(Head, 0.024f, 0.03f, 8), At(0, 0.43f, 0) * head);
        u.Rigid(Hand, Cyl(Core ?? Haft, 0.03f, 0.15f, 8), At(0, 0.52f, 0) * head);
        Vector2[] flange = [V(0.012f, 0f), V(0.068f, 0.035f), V(0.074f, 0.105f), V(0.05f, 0.15f), V(0.012f, 0.155f)];
        for (int k = 0; k < Flanges; k++) u.Rigid(Hand, Slab(Head, 0.016f, 0.004f, flange).Moved(Rot(0, (k * 360f / Flanges) + 15f)), At(0, 0.445f, 0) * head);
        u.Rigid(Hand, Spike(Head, 0.024f, 0.055f, 6), At(0, 0.598f, 0) * head);
    }
}
