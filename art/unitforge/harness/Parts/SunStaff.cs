using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A dark staff bound in gilt bands, held along <see cref="Aim"/> in the unit's stance, whose crescent head cradles a
/// captive sun. <see cref="Head"/> picks the crescent, a ring round a bigger sun for a higher rank, or a claw.
/// </summary>
public sealed record SunStaff : IPart
{
    public string Hand { get; init; } = "hand.L";

    public Vector3 Aim { get; init; } = new(0.12f, 1f, 0.1f);

    public MaterialSlot Shaft { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>The bands, the crescent and the sun's spikes.</summary>
    public MaterialSlot Gilt { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Sun { get; init; } = MaterialSlot.Energy;

    /// <summary>
    /// The staff's head: a crescent, a sun-wheel ring (a different head at a glance) or a three-pronged claw.
    /// </summary>
    public StaffHead Head { get; init; } = StaffHead.Crescent;

    /// <summary>Whether gilt bands wrap the shaft; turn off for a plain shaft on lower ranks.</summary>
    public bool Banded { get; init; } = true;

    /// <summary>How far the shaft extends below the fist, in metres.</summary>
    public float Bottom { get; init; } = -1.4f;

    /// <summary>When set, turns the staff head about the grip so its flat faces this direction in the stance.</summary>
    public Vector3? Face { get; init; }

    /// <summary>Radius of the crescent sun ball.</summary>
    public float SunRadius { get; init; } = 0.065f;

    /// <summary>Number of gilt rays round the crescent sun ball.</summary>
    public int Rays { get; init; } = 8;

    /// <summary>Number of gilt rays round the ring sun ball.</summary>
    public int RingRays { get; init; } = 12;

    /// <summary>Radius of the ring sun ball.</summary>
    public float RingSunRadius { get; init; } = 0.07f;

    /// <summary>Radius of the crescent arc around the sun.</summary>
    public float ArcRadius { get; init; } = 0.13f;

    /// <summary>When true, plants the shaft's bottom cleanly on the stance floor.</summary>
    public bool Grounded { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 fist = Hands.Grip(u, Hand, Aim);
        float bottom = Bottom;
        if (Grounded)
        {
            Vector3 aim = Vector3.Normalize(Aim), grip = StanceSpace.Posed(u, Hand, fist.Translation);
            Vector3 foot = grip - (aim * (grip.Y / aim.Y));
            Matrix4x4.Invert(fist, out Matrix4x4 toFist);
            bottom = Vector3.Transform(StanceSpace.Unposed(u, Hand, foot), toFist).Y;
        }
        u.Rigid(Hand, Tube(Shaft, [new(0, bottom, 0), new(0, 0.48f, 0)], 0.016f, 7), fist);
        if (Banded)
        {
            foreach (float y in new[] { bottom + 0.02f, -0.8f, -0.48f, 0.3f, 0.45f })
            {
                if (y >= bottom) u.Rigid(Hand, Cyl(Gilt, 0.024f, 0.04f, 8), At(0, y, 0) * fist);
            }
        }
        Matrix4x4 head = Face is { } facing ? StanceSpace.TurnedToward(u, Hand, fist, facing) : fist;
        switch (Head)
        {
            case StaffHead.Ring: Ring(u, head); break;
            case StaffHead.Claw: Claw(u, head); break;
            default: Crescent(u, head); break;
        }
    }

    /// <summary>
    /// Three prongs rising from the shaft's top, the middle one straight and the side ones bowed out and back in, the
    /// sun held between them.
    /// </summary>
    private void Claw(UnitBuild u, Matrix4x4 fist)
    {
        u.Rigid(Hand, Tube(Gilt, [new(0, 0.4f, 0), new(0, 0.82f, 0)], [0.02f, 0.006f], 6), fist);
        foreach (float side in new[] { -1f, 1f })
        {
            Vector3[] prong = [new(0, 0.43f, 0), new(side * 0.07f, 0.5f, 0), new(side * 0.115f, 0.62f, 0),
                new(side * 0.1f, 0.74f, 0), new(side * 0.055f, 0.8f, 0)];
            u.Rigid(Hand, Tube(Gilt, prong, [0.022f, 0.02f, 0.018f, 0.013f, 0.005f], 6), fist);
        }
        u.Rigid(Hand, Ball(Sun, 0.058f, 12), At(0, 0.6f, 0) * fist);
    }

    /// <summary>The crescent, open at the top, with the sun sitting in its cup.</summary>
    private void Crescent(UnitBuild u, Matrix4x4 fist)
    {
        u.Rigid(Hand, Tube(Gilt, Arc(-0.1f, 1.2f, 12), [0.008f, 0.014f, 0.018f, 0.02f, 0.021f, 0.022f, 0.022f, 0.022f,
            0.021f, 0.02f, 0.018f, 0.014f, 0.008f], 6, 0.6f), fist);
        Blaze(u, fist, 0.52f, SunRadius, Rays, 0.045f);
    }

    /// <summary>
    /// The ring, closed all round, with the sun in its middle and its rays reaching out toward the ring.
    /// </summary>
    private void Ring(UnitBuild u, Matrix4x4 fist)
    {
        u.Rigid(Hand, Tube(Gilt, Arc(0f, 2f, 24), 0.021f, 6, 0.6f), fist);
        Blaze(u, fist, 0.61f, RingSunRadius, RingRays, 0.05f);
    }

    /// <summary>
    /// Points on the head's circle from <paramref name="from"/> through <paramref name="sweep"/> half-turns, clockwise
    /// from the right.
    /// </summary>
    private Vector3[] Arc(float from, float sweep, int steps) =>
        [.. Enumerable.Range(0, steps + 1).Select(k => MathF.PI * (from + (sweep * k / steps)))
            .Select(a => new Vector3(ArcRadius * MathF.Cos(a), 0.61f - (ArcRadius * MathF.Sin(a)), 0))];

    /// <summary>
    /// The sun at height <paramref name="y"/> on the staff, ringed by <paramref name="rays"/> gilt spikes.
    /// </summary>
    private void Blaze(UnitBuild u, Matrix4x4 fist, float y, float radius, int rays, float length)
    {
        u.Rigid(Hand, Ball(Sun, radius, 12), At(0, y, 0) * fist);
        for (int k = 0; k < rays; k++)
        {
            float a = MathF.Tau * k / rays, r = radius + 0.005f;
            u.Rigid(Hand, Spike(Gilt, 0.014f, length,
                4).Moved(Matrix4x4.CreateRotationZ(a - (MathF.PI / 2)) * At(r * MathF.Cos(a), y + (r * MathF.Sin(a)),
                0)), fist);
        }
    }
}
