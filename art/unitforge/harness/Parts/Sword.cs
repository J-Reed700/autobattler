using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A raider's sword raised from <see cref="Hand"/> along <see cref="Aim"/> in the unit's stance: wrapped grip, round pommel,
/// down-swept crossguard and a long tapering blade with a nick in each edge. A <see cref="Fuller"/> lights a groove down the blade.
/// The hand grips it (<see cref="Hands.Grip"/>).
/// </summary>
public sealed record Sword : IPart
{
    public string Hand { get; init; } = "hand.R";

    public Vector3 Aim { get; init; } = new(-0.45f, 1f, 0.35f);

    public float Size { get; init; } = 1f;

    public MaterialSlot Blade { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Grip { get; init; } = MaterialSlot.Hide;

    /// <summary>The pommel and the crossguard.</summary>
    public MaterialSlot Fittings { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>When set, a glowing groove down the blade.</summary>
    public MaterialSlot? Fuller { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 fist = Matrix4x4.CreateScale(Size) * Hands.Grip(u, Hand, Aim);
        u.Rigid(Hand, Tube(Grip, [new(0, -0.1f, 0), new(0, 0.085f, 0)], 0.016f, 7), fist);
        u.Rigid(Hand, Ball(Fittings, 0.027f, 0.027f, 0.016f, 10, 5), At(0, -0.118f, 0) * fist);
        Vector3[] guard = [new(-0.1f, 0.072f, 0), new(-0.05f, 0.092f, 0), new(0, 0.098f, 0), new(0.05f, 0.092f, 0), new(0.1f, 0.072f, 0)];
        u.Rigid(Hand, Tube(Fittings, guard, [0.011f, 0.013f, 0.017f, 0.013f, 0.011f], 6), fist);
        Vector2[] blade = [V(-0.03f, 0.1f), V(0.03f, 0.1f), V(0.027f, 0.43f), V(0.012f, 0.455f), V(0.025f, 0.48f), V(0.021f, 0.72f), V(0, 0.87f), V(-0.021f, 0.72f), V(-0.026f, 0.34f), V(-0.011f, 0.315f), V(-0.027f, 0.29f)];
        u.Rigid(Hand, Slab(Blade, 0.012f, 0.004f, blade), fist);
        if (Fuller is { } glow) u.Rigid(Hand, Slab(glow, 0.016f, 0.002f, V(-0.009f, 0.14f), V(0.009f, 0.14f), V(0.006f, 0.6f), V(0, 0.64f), V(-0.006f, 0.6f)), fist);
    }
}
