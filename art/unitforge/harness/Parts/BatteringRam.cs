using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A heavy two-handed hydraulic battering ram carried forward of the torso in two fists along <see cref="Aim"/>: twin
/// top carry U-handles gripped cleanly from above by <see cref="Hand"/> and <see cref="Fore"/>, a stout gunmetal
/// cylinder banded in trim, twin steel hydraulic pistons, and a broad flat steel ram head. <see cref="Collar"/>
/// sleeves the waist in steel; <see cref="HeadGlow"/> wraps the head.
/// </summary>
public sealed record BatteringRam : IPart
{
    /// <summary>The rear top-handle grip fist.</summary>
    public string Hand { get; init; } = "hand.L";

    /// <summary>The front top-handle grip fist.</summary>
    public string Fore { get; init; } = "hand.R";

    /// <summary>Direction the ram head points in the stance.</summary>
    public Vector3 Aim { get; init; } = Vector3.UnitX;

    /// <summary>Length of the ram cylinder from the rear grip plane to the ram face, in metres.</summary>
    public float Length { get; init; } = 0.82f;

    public MaterialSlot Body { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>Material for both top carry U-handles.</summary>
    public MaterialSlot Grip { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Head { get; init; } = MaterialSlot.Plate;

    public MaterialSlot Trim { get; init; } = MaterialSlot.Trim;

    /// <summary>Heavy steel collar sleeved over the ram's waist, when set (elite upgrade).</summary>
    public MaterialSlot? Collar { get; init; }

    /// <summary>Glowing perimeter rim around the ram head, when set (champion upgrade).</summary>
    public MaterialSlot? HeadGlow { get; init; }

    /// <summary>Armored gauntlet material wrapping both fists cleanly over the top handles when set.</summary>
    public MaterialSlot? FistShell { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 rear = Hands.Grip(u, Hand, Aim);
        Matrix4x4 at = StanceSpace.TurnedToward(u, Hand, rear, Vector3.UnitY);
        u.Rigid(Hand, Tube(Grip,
            [new(0f, -0.095f, 0f), new(0f, -0.072f, 0f), new(0f, -0.064f, 0f), new(0f, 0.064f, 0f), new(0f, 0.072f, 0f), new(0f, 0.095f, 0f)],
            [0.018f, 0.018f, 0.012f, 0.012f, 0.018f, 0.018f], 7), at);
        u.Rigid(Hand, Cyl(Grip, 0.020f, 0.115f, 8), Rot(90f, 0f, 0f) * At(0f, -0.092f, -0.072f) * at);
        u.Rigid(Hand, Cyl(Grip, 0.020f, 0.115f, 8), Rot(90f, 0f, 0f) * At(0f, 0.092f, -0.072f) * at);
        if (FistShell is { } fist)
        {
            u.Rigid(Hand, Box(fist, 0.076f, 0.094f, 0.072f, 0.018f), At(0f, 0f, 0.010f) * at);
        }

        Matrix4x4 ram = At(0f, 0f, -0.125f) * at;
        float rearEnd = -0.22f, bodyLen = Length - rearEnd;
        u.Rigid(Hand, Cyl(Body, 0.075f, bodyLen, 12), At(0f, (rearEnd + Length) * 0.5f, 0f) * ram);
        u.Rigid(Hand, Cyl(Trim, 0.082f, 0.045f, 12), At(0f, rearEnd + 0.05f, 0f) * ram);
        u.Rigid(Hand, Cyl(Trim, 0.082f, 0.045f, 12), At(0f, Length - 0.14f, 0f) * ram);

        AttachPistonsAndHead(u, ram, rearEnd, bodyLen);
        AttachFrontTopHandle(u, ram);
    }

    private void AttachFrontTopHandle(UnitBuild u, Matrix4x4 ram)
    {
        Matrix4x4 foreGrip = StanceSpace.TurnedToward(u, Fore, Hands.Grip(u, Fore, Aim), Vector3.UnitY);
        u.Rigid(Fore, Tube(Grip,
            [new(0f, -0.095f, 0f), new(0f, -0.072f, 0f), new(0f, -0.064f, 0f), new(0f, 0.064f, 0f), new(0f, 0.072f, 0f), new(0f, 0.095f, 0f)],
            [0.018f, 0.018f, 0.012f, 0.012f, 0.018f, 0.018f], 7), foreGrip);
        if (FistShell is { } fist)
        {
            u.Rigid(Fore, Box(fist, 0.076f, 0.094f, 0.072f, 0.018f), At(0f, 0f, 0.010f) * foreGrip);
        }
        Vector3 line = Vector3.Normalize(Aim);
        Vector3 ramOrigin = StanceSpace.Posed(u, Hand, Vector3.Transform(Vector3.Zero, ram));
        foreach (float y in new[] { -0.092f, 0.092f })
        {
            Vector3 bar = StanceSpace.Posed(u, Fore, Vector3.Transform(new(0f, y, 0f), foreGrip));
            Vector3 hit = ramOrigin + (Vector3.Dot(bar - ramOrigin, line) * line);
            u.Rigid(Hand, Tube(Grip, StanceSpace.Unposed(u, Hand, [bar, hit]), 0.020f, 8), Id);
        }
    }

    private void AttachPistonsAndHead(UnitBuild u, Matrix4x4 ram, float rearEnd, float bodyLen)
    {
        foreach (float side in new[] { -1f, 1f })
        {
            u.Rigid(Hand, Cyl(Head, 0.024f, bodyLen * 0.82f, 8),
                At(side * 0.092f, (rearEnd + Length) * 0.48f, 0f) * ram);
            u.Rigid(Hand, Cyl(Body, 0.032f, bodyLen * 0.38f, 8), At(side * 0.092f, 0.15f, 0f) * ram);
        }
        if (Collar is { } collar)
        {
            u.Rigid(Hand, Cyl(collar, 0.104f, 0.25f, 12), At(0f, Length * 0.48f, 0f) * ram);
            u.Rigid(Hand, Cyl(Trim, 0.11f, 0.038f, 12), At(0f, Length * 0.48f, 0f) * ram);
        }
        Matrix4x4 headAt = At(0f, Length + 0.045f, 0f) * ram;
        u.Rigid(Hand, Box(Head, 0.21f, 0.12f, 0.21f, 0.016f), headAt);
        u.Rigid(Hand, Box(Trim, 0.22f, 0.038f, 0.22f, 0.008f), At(0f, -0.04f, 0f) * headAt);
        if (HeadGlow is { } glow)
        {
            u.Rigid(Hand, Box(glow, 0.226f, 0.042f, 0.226f, 0.008f), At(0f, 0.015f, 0f) * headAt);
            u.Rigid(Hand, Box(glow, 0.17f, 0.034f, 0.17f, 0.006f), At(0f, 0.064f, 0f) * headAt);
        }
    }
}
