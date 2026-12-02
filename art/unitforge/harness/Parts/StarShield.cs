using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// The Forge's spiked star shield: an eight-point star, its four long points on the axes and four shorter ones between,
/// with an iron face set in a gold rim and a glowing four-point star nail on the base of each long point (a nail on every
/// point read as a ring of specks at token size). The off hand grips it
/// behind its centre. It is squared in the stance, not on the hand, so its long points stand straight up and down whatever
/// the arm does: <see cref="Facing"/> is the way its face looks. A <see cref="Boss"/> raises a domed boss in the middle,
/// <see cref="Inlay"/> sets a raised star in the middle of the face, and <see cref="Rays"/> stands a second rose behind the
/// shield, turned half a point, so its rays fan out between the shield's points: a champion's sunburst.
/// </summary>
public sealed record StarShield : IPart
{
    public string Hand { get; init; } = "hand.L";

    /// <summary>The way the shield's face looks in the stance. The default squares it to the house camera.</summary>
    public Vector3 Facing { get; init; } = new(0.43f, 0.25f, 0.87f);

    /// <summary>The shield's centre from the middle of the fist, along its own right, up and out from its face.</summary>
    public Vector3 Offset { get; init; } = new(0, 0.04f, 0.07f);

    /// <summary>How far the long points reach from the centre.</summary>
    public float Radius { get; init; } = 0.42f;

    public float Depth { get; init; } = 0.03f;

    public MaterialSlot Face { get; init; } = MaterialSlot.Plate;

    public MaterialSlot Rim { get; init; } = MaterialSlot.Gold;

    public MaterialSlot Nails { get; init; } = MaterialSlot.Energy;

    /// <summary>A domed boss in the middle of the face, when set.</summary>
    public MaterialSlot? Boss { get; init; }

    /// <summary>A raised eight-point star of this slot in the middle of the face, inside the nails, when set.</summary>
    public MaterialSlot? Inlay { get; init; }

    /// <summary>A rose of this slot behind the shield, its rays standing out between the shield's points, when set.</summary>
    public MaterialSlot? Rays { get; init; }

    private const float Minor = 0.74f, Waist = 0.5f;

    public void Attach(UnitBuild u)
    {
        Hands.Curl(u, Hand, 70f);
        Vector3 grip = Vector3.Lerp(u.Rig.Head[u.Rig[Hand]], u.Rig.Head[u.Rig[$"f_middle.01{Hand[^2..]}"]], 0.5f);
        Matrix4x4 at = StanceSpace.Unposed(u, Hand, Frame(StanceSpace.Posed(u, Hand, grip)));
        u.Rigid(Hand, Stars.Rose(Rim, 8, Radius, Depth, Minor, Waist), at);
        float front = Depth * 0.45f;
        u.Rigid(Hand, Stars.Rose(Face, 8, Radius - 0.04f, Depth, Minor, Waist - 0.02f), At(0, 0, front) * at);
        float proud = front + (Depth / 2f);
        for (int k = 0; k < 4; k++)
        {
            float a = (MathF.PI / 2f) - (k * MathF.PI / 2f), r = Radius * 0.56f;
            u.Rigid(Hand, Stars.FourPoint(Nails, 0.056f, 0.014f, 0.38f), At(r * MathF.Cos(a), r * MathF.Sin(a), proud) * at);
        }
        if (Inlay is { } inlay) u.Rigid(Hand, Stars.Rose(inlay, 8, Radius * 0.42f, Depth * 0.5f, 0.8f, 0.6f), At(0, 0, front + (Depth * 0.5f)) * at);
        if (Boss is { } boss) u.Rigid(Hand, Dome(boss, 0.1f, 0.06f, seg: 16).Moved(Rot(90)), At(0, 0, proud) * at);
        if (Rays is { } rays) u.Rigid(Hand, Stars.Rose(rays, 8, Radius * 0.9f, Depth * 0.6f, 0.8f, 0.42f).Moved(Rot(0, 0, 22.5f)), At(0, 0, -Depth * 0.5f) * at);
    }

    /// <summary>The shield's frame in the stance: its face along <see cref="Facing"/>, its top as near straight up as that allows.</summary>
    private Matrix4x4 Frame(Vector3 grip)
    {
        Vector3 n = Vector3.Normalize(Facing);
        Vector3 up = Vector3.Normalize(Vector3.UnitY - (n * n.Y));
        Vector3 side = Vector3.Cross(up, n);
        Vector3 c = grip + (side * Offset.X) + (up * Offset.Y) + (n * Offset.Z);
        return new Matrix4x4(side.X, side.Y, side.Z, 0, up.X, up.Y, up.Z, 0, n.X, n.Y, n.Z, 0, c.X, c.Y, c.Z, 1);
    }
}
