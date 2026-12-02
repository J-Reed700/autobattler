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

    public void Attach(UnitBuild u)
    {
        Vector3 z = Vector3.Normalize(Facing), x = Vector3.Normalize(Vector3.Cross(Vector3.UnitY, z)), y = Vector3.Cross(z, x);
        var place = new Matrix4x4(x.X, x.Y, x.Z, 0, y.X, y.Y, y.Z, 0, z.X, z.Y, z.Z, 0, Centre.X, Centre.Y, Centre.Z, 1);
        Seat.Rigid(u, Cyl(Face, Radius, 0.014f, 20).Moved(Rot(90)), place);
        Seat.Rigid(u, Shell(Rim, [V(Radius + 0.004f, -0.01f), V(Radius + 0.004f, 0.012f)], Radius * 0.22f, 360f, null, 90f, 20).Moved(Rot(-90)), place);
        if (Ticks) Quarters(u, place);
        if (Hour is { } hour) Seat.Rigid(u, Hand(0.55f, 0.16f), Turned(hour) * place);
        Seat.Rigid(u, Hand(0.85f, 0.13f), Turned(Minute) * place);
        Seat.Rigid(u, Cyl(Rim, Radius * Hub, 0.02f, 8).Moved(Rot(90)), place);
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
