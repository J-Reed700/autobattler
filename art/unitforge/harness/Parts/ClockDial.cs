using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A clock face: a disc in a raised rim with quarter ticks (or none) and two hands, standing on <see cref="Seat"/> at
/// <see cref="Centre"/> and facing <see cref="Facing"/> (both in the seat bone's bind space). A sigil on a chest or a
/// shield, a dial on a breastplate, or a disc crowning a frame.
/// </summary>
public sealed record ClockDial : IPart
{
    public Seat Seat { get; init; } = Seat.On("spine.003");

    public required Vector3 Centre { get; init; }

    public Vector3 Facing { get; init; } = Vector3.UnitZ;

    public float Radius { get; init; } = 0.07f;

    /// <summary>The hands' angles in degrees clockwise from twelve; no hour hand leaves the minute hand as a lone needle.</summary>
    public float? Hour { get; init; } = 300f;

    public float Minute { get; init; } = 60f;

    /// <summary>Plain needles instead of spade hands, for a dial seen small, where a spade's shoulders read as a cross-guard.</summary>
    public bool Needles { get; init; }

    /// <summary>The hub pin's radius against the dial's.</summary>
    public float Hub { get; init; } = 0.12f;

    /// <summary>Whether the quarter ticks are drawn; a disc seen small reads better bare than speckled.</summary>
    public bool Ticks { get; init; } = true;

    public MaterialSlot Face { get; init; } = MaterialSlot.Plate;

    /// <summary>The rim and the ticks.</summary>
    public MaterialSlot Rim { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Hands { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>When true, horizontally centres the dial on <see cref="Symmetry.ChestFrame"/> rather than raw bone space.</summary>
    public bool Centered { get; init; }

    public void Attach(UnitBuild u)
    {
        bool squareToCamera = Vector3.DistanceSquared(Facing, Vector3.UnitZ) < 1e-4f;
        Matrix4x4 place;
        if (Centered && u.Rig.Index.ContainsKey("upper_arm.L") && u.Rig.Index.ContainsKey("upper_arm.R"))
        {
            place = Symmetry.ChestFrame(u, Centre.Y, Centre.Z, Seat.Bone);
        }
        else if (squareToCamera)
        {
            place = ViewerFrame.On(u, Seat.Bone, Centre, behind: 0f);
        }
        else
        {
            Vector3 z = Vector3.Normalize(Facing), x = Vector3.Normalize(Vector3.Cross(Vector3.UnitY, z)), y = Vector3.Cross(z, x);
            place = new Matrix4x4(x.X, x.Y, x.Z, 0, y.X, y.Y, y.Z, 0, z.X, z.Y, z.Z, 0, Centre.X, Centre.Y, Centre.Z, 1);
        }
        Seat.Rigid(u, Cyl(Rim, Radius + 0.022f, 0.018f, 32, bevel: 0.002f).Moved(Rot(90)), At(0, 0, -0.002f) * place);
        Vector2[] faceDisc = Enumerable.Range(0, 32).Select(k => k * MathF.Tau / 32f)
            .Select(a => V(Radius * MathF.Cos(a), Radius * MathF.Sin(a))).ToArray();
        Seat.Rigid(u, Shape.Inlay(Face, faceDisc, 0.004f), At(0, 0, 0.011f) * place);
        if (Ticks) Quarters(u, place);
        float hw = MathF.Max(0.011f, Radius * 0.085f), tw = hw * 0.84f;
        if (Hour is { } hour)
        {
            Seat.Rigid(u, Needles
                ? Shape.Inlay(Hands, [V(-hw, 0f), V(hw, 0f), V(tw, Radius * 0.54f), V(-tw, Radius * 0.54f)], 0.004f)
                : Clockwork.Hand(Hands, Radius * 0.55f, Radius * 0.16f, 0.008f),
                At(0, 0, 0.015f) * Matrix4x4.CreateRotationZ(-hour * MathF.PI / 180f) * place);
        }
        Seat.Rigid(u, Needles
            ? Shape.Inlay(Hands, [V(-hw, 0f), V(hw, 0f), V(tw, Radius * 0.72f), V(-tw, Radius * 0.72f)], 0.004f)
            : Clockwork.Hand(Hands, Radius * 0.85f, Radius * 0.13f, 0.008f),
            At(0, 0, 0.015f) * Matrix4x4.CreateRotationZ(-Minute * MathF.PI / 180f) * place);
        Seat.Rigid(u, Cyl(Rim, MathF.Max(0.018f, Radius * Hub), 0.008f, 12, bevel: 0.002f).Moved(Rot(90)),
            At(0, 0, 0.018f) * place);
    }

    /// <summary>The four quarter ticks inside the rim.</summary>
    private void Quarters(UnitBuild u, Matrix4x4 place)
    {
        for (int k = 0; k < 4; k++)
        {
            Matrix4x4 tick = At(0, Radius * 0.66f, 0.008f) * Matrix4x4.CreateRotationZ(k * MathF.PI / 2);
            Seat.Rigid(u, Box(Rim, Radius * 0.14f, Radius * 0.26f, 0.008f, 0.002f), tick * place);
        }
    }

    /// <summary>
    /// A hand <paramref name="length"/> and <paramref name="width"/> of the radius long and wide; a needle twice that wide,
    /// since a lone needle seen small thins to a one-pixel stroke that reads as a mark on the disc, not a hand.
    /// </summary>
    private Shape Hand(float length, float width) => Needles
        ? Clockwork.Needle(Hands, Radius * length, Radius * width * 2f, 0.008f)
        : Clockwork.Hand(Hands, Radius * length, Radius * width, 0.008f);

    private static Matrix4x4 Turned(float degrees) => At(0, 0, 0.011f) * Matrix4x4.CreateRotationZ(-degrees * MathF.PI / 180f);
}
