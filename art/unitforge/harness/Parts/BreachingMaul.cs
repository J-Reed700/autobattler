using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A piston-headed breaching maul held across the body in two hands (<see cref="Hand"/> near the butt, <see
/// cref="Fore"/> near the hammer head): a steel shaft with a pommel, a hydraulic piston collar, a heavy hammer head,
/// and a glowing piston vent slot between the rear housing and the striking ram.
/// </summary>
public sealed record BreachingMaul : IPart
{
    private const float HaftRadius = 0.016f, ShaftRadius = 0.022f;

    public string Hand { get; init; } = "hand.L";

    public string? Fore { get; init; } = "hand.R";

    /// <summary>The way the shaft runs from the rear fist toward the hammer head, in the unit's stance.</summary>
    public Vector3 Aim { get; init; } = new(-0.82f, 0.56f, 0.12f);

    /// <summary>Total length from the rear fist to the hammer head's centre.</summary>
    public float Length { get; init; } = 0.96f;

    /// <summary>Width of the hammer head from striking face to piston rear.</summary>
    public float HeadWidth { get; init; } = 0.26f;

    /// <summary>Cross-section depth and height of the hammer block.</summary>
    public float BlockSize { get; init; } = 0.145f;

    public MaterialSlot Shaft { get; init; } = MaterialSlot.Bone;

    public MaterialSlot Head { get; init; } = MaterialSlot.Plate;

    public MaterialSlot Piston { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Vent { get; init; } = MaterialSlot.Energy;

    /// <summary>Adds a heavy striking face flange, for elite and champion variants.</summary>
    public MaterialSlot? Collar { get; init; }

    /// <summary>Adds a trim sleeve on the shaft below the hammer head, for champion variants.</summary>
    public MaterialSlot? Band { get; init; }

    public void Attach(UnitBuild u)
    {
        Vector3 aim = Vector3.Normalize(Aim);
        Matrix4x4 rear = Hands.Grip(u, Hand, aim);
        float along = Length;
        if (Fore is { } foreHand)
        {
            Matrix4x4 fore = Hands.Grip(u, foreHand, aim);
            Vector3 pRear = StanceSpace.Posed(u, Hand, rear.Translation);
            Vector3 pFore = StanceSpace.Posed(u, foreHand, fore.Translation);
            float span = Vector3.Dot(pFore - pRear, aim);
            u.Rigid(foreHand, Tube(Shaft, [new(0, -0.055f, 0), new(0, 0.055f, 0)], HaftRadius, 7), fore);
            along = MathF.Max(Length, span + 0.24f);
        }
        Vector3[] pts =
        [
            new(0, -0.14f, 0), new(0, -0.055f, 0), new(0, -0.045f, 0),
            new(0, 0.045f, 0), new(0, 0.06f, 0), new(0, along, 0),
        ];
        float[] radii = [ShaftRadius, ShaftRadius, HaftRadius, HaftRadius, ShaftRadius, ShaftRadius];
        u.Rigid(Hand, Tube(Shaft, pts, radii, 8), rear);
        u.Rigid(Hand, Ball(Piston, 0.032f, 8), At(0, -0.15f, 0) * rear);
        AttachHead(u, rear, aim, along);
    }

    private void AttachHead(UnitBuild u, Matrix4x4 rear, Vector3 aim, float along)
    {
        Vector3 strike = Vector3.Normalize(Vector3.Cross(aim, Vector3.UnitZ));
        if (strike.X > 0f) strike = -strike;
        Vector3 localStrike = LimbFrame.InFrame(u, Hand, rear, strike) with { Y = 0 };
        localStrike = Vector3.Normalize(localStrike);
        Matrix4x4 head = new Matrix4x4(
            localStrike.X, 0, localStrike.Z, 0,
            0, 1, 0, 0,
            -localStrike.Z, 0, localStrike.X, 0,
            0, along, 0, 1) * rear;
        float b = BlockSize;
        u.Rigid(Hand, Cyl(Band ?? Piston, ShaftRadius + 0.016f, 0.1f, 10), At(0, along - 0.1f, 0) * rear);
        u.Rigid(Hand, Box(Head, HeadWidth * 0.52f, b * 1.15f, b, b * 0.14f), At(HeadWidth * 0.19f, 0, 0) * head);
        u.Rigid(Hand, Box(Vent, HeadWidth * 0.18f, b * 0.84f, b * 0.82f, 0.008f), At(-HeadWidth * 0.08f, 0, 0) * head);
        u.Rigid(Hand, Box(Piston, HeadWidth * 0.36f, b * 0.96f, b * 0.92f, b * 0.14f), At(-HeadWidth * 0.28f, 0,
            0) * head);
        if (Collar is { } collar)
        {
            u.Rigid(Hand, Box(collar, 0.056f, b * 1.26f, b * 1.14f, 0.01f), At(HeadWidth * 0.43f, 0, 0) * head);
        }
        u.Rigid(Hand, Spike(Piston, 0.026f, 0.06f, 6), At(0, b * 0.56f, 0) * head);
    }
}
