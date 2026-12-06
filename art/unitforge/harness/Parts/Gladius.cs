using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A legionary's gladius in <see cref="Hand"/> along <see cref="Aim"/> in the unit's stance: a short, broad blade with a
/// slight waist and a long tapering point, an oval guard, a short grip and a big round pommel, gilded by default. The
/// hand grips it (<see cref="Hands.Grip"/>), turned about the grip so the blade's flat faces <see cref="Facing"/>. A
/// <see cref="Ridge"/> stands proud down the middle of the blade when set.
/// </summary>
public sealed record Gladius : IPart
{
    public string Hand { get; init; } = "hand.R";

    public Vector3 Aim { get; init; } = new(-0.35f, -0.25f, 1f);

    /// <summary>The way the blade's flat turns to, about the grip, in the stance: the viewer, by default.</summary>
    public Vector3 Facing { get; init; } = new(0.43f, 0.25f, 0.87f);

    /// <summary>The blade from the guard to the point.</summary>
    public float Length { get; init; } = 0.5f;

    public MaterialSlot Blade { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Grip { get; init; } = MaterialSlot.Hide;

    public MaterialSlot Guard { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Pommel { get; init; } = MaterialSlot.Gold;

    /// <summary>A ridge down the middle of the blade, standing proud of both flats, when set.</summary>
    public MaterialSlot? Ridge { get; init; }

    /// <summary>A plate mitt of this slot closed over the fingers, when set, so the fist reads as one clean block round the hilt.</summary>
    public MaterialSlot? Mitt { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 fist = StanceSpace.TurnedToward(u, Hand, Hands.Grip(u, Hand, Aim), Facing);
        if (Mitt is { } mitt) u.Rigid(Hand, Ball(mitt, 0.064f, 0.072f, 0.064f, 14, 7), fist);
        u.Rigid(Hand, Tube(Grip, [new(0, -0.09f, 0), new(0, 0.075f, 0)], 0.016f, 8), fist);
        u.Rigid(Hand, Ball(Guard, 0.054f, 0.02f, 0.034f, 12, 5), At(0, 0.088f, 0) * fist);
        u.Rigid(Hand, Ball(Pommel, 0.036f, 0.03f, 0.036f, 12, 6), At(0, -0.112f, 0) * fist);
        float root = 0.1f, tip = root + Length, waist = root + (Length * 0.42f), shoulder = root + (Length * 0.7f);
        Vector2[] blade = [V(-0.035f, root), V(0.035f, root), V(0.03f, waist), V(0.033f, shoulder), V(0, tip), V(-0.033f, shoulder), V(-0.03f, waist)];
        u.Rigid(Hand, Slab(Blade, 0.012f, 0.004f, blade), fist);
        if (Ridge is { } ridge) u.Rigid(Hand, Slab(ridge, 0.016f, 0.003f, V(-0.008f, root), V(0.008f, root), V(0.006f, shoulder), V(0, root + (Length * 0.84f)), V(-0.006f, shoulder)), fist);
    }
}
