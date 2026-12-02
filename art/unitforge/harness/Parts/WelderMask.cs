using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A welder's mask worn over a <see cref="HumanHead"/>: a curved iron shield over the face from chin to hairline, with a
/// flat front, hinged at the temples to a strap round the back of the head. Pin no face to the head under it: pin
/// <see cref="Faces.Welder"/>, which draws the visor's dark glass and lenses on the flat front as one mirrored stamp. It
/// stays plain: bars bolted across the brow and chin read as tape at board size and made the mask look taller.
/// </summary>
public sealed record WelderMask : IPart
{
    /// <summary>The shield's fall as (radius, height), chin to hairline, round the head's middle.</summary>
    private static Vector2[] Shield => [V(0.066f, 1.572f), V(0.084f, 1.61f), V(0.09f, 1.68f), V(0.088f, 1.75f), V(0.074f, 1.808f)];

    /// <summary>The shield is deeper than it is wide, so its face stands well clear of the nose.</summary>
    private static readonly Vector2 Plan = new(1f, 1.34f);

    /// <summary>The middle of the head the shield wraps, from the head's axis toward the face.</summary>
    private const float Centre = 0.012f;

    /// <summary>The height of the visor's middle.</summary>
    private const float Eyes = 1.722f;

    /// <summary>The middle of the visor on the mask's flat front, where <see cref="Faces.Welder"/> pins it.</summary>
    public static Vector3 Glass => new(0, Eyes, Front + 0.008f);

    /// <summary>How far the flat front stands out from the head's axis.</summary>
    private static float Front => Centre + (0.089f * Plan.Y);

    public Seat Seat { get; init; } = Seat.On("head");

    public MaterialSlot Iron { get; init; } = MaterialSlot.Plate;

    /// <summary>The hinges and the strap.</summary>
    public MaterialSlot Strap { get; init; } = MaterialSlot.Hide;

    public void Attach(UnitBuild u)
    {
        Matrix4x4 round = At(0, 0, Centre);
        Seat.Rigid(u, Shell(Iron, Shield, 0.014f, 196f, Plan, 90f, 18), round);
        Seat.Rigid(u, Box(Iron, 0.13f, 0.17f, 0.024f, 0.008f), At(0, 1.69f, Front - 0.006f));
        Seat.Pair(u, Cyl(Strap, 0.022f, 0.014f, 10).Moved(Rot(0, 0, 90)), At(0.093f, 1.735f, 0.004f));
        Seat.Rigid(u, Shell(Strap, [V(0.077f, 1.728f), V(0.075f, 1.752f)], 0.01f, 170f, new(1f, 1.04f), 270f, 14), At(0, 0, -0.004f));
    }
}
