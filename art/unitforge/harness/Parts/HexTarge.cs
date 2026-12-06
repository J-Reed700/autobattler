using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A small hex targe strapped to the outside of a forearm, standing upright in the unit's stance with its face looking
/// along <see cref="Face"/>: a plain hex board, flat-topped or standing on a point, inside a raised rim of a contrasting
/// colour, and nothing at its centre (a boss in a hex reads as a nut). A thicker <see cref="Depth"/> makes the heavier
/// targe. It stays square however thick the forearm, and the hand behind it closes on the targe's grip.
/// </summary>
public sealed record HexTarge : IPart
{
    public string Arm { get; init; } = "forearm.L";

    /// <summary>Where the targe is strapped, in the forearm's bind space; the board stands off it along the face.</summary>
    public Vector3 Mount { get; init; } = new(0.6f, 1.441f, -0.068f);

    /// <summary>Where the face looks in the unit's stance.</summary>
    public Vector3 Face { get; init; } = new(0.3f, 0f, 1f);

    /// <summary>The hex's corner radius.</summary>
    public float Radius { get; init; } = 0.2f;

    public float Depth { get; init; } = 0.03f;

    /// <summary>How far the board stands out from the strap point.</summary>
    public float Standoff { get; init; } = 0.08f;

    public MaterialSlot Board { get; init; } = MaterialSlot.Plate;

    public MaterialSlot Rim { get; init; } = MaterialSlot.Trim;

    public float RimWidth { get; init; } = 0.035f;

    /// <summary>Stands the hex on a point, taller than wide like a heater shield, instead of on a flat side.</summary>
    public bool Pointy { get; init; }

    public void Attach(UnitBuild u)
    {
        Hands.Curl(u, Arm.Replace("forearm", "hand", StringComparison.Ordinal), 75f);
        Matrix4x4 board = At(0, 0, Standoff) * LimbFrame.Square(u, Arm, Mount, Face, Vector3.UnitY);
        Vector2[] outline = Polygons.Regular(6, Radius, Pointy ? 90f : 0f);
        u.Rigid(Arm, Shape.BladeSlab(Board, outline, Depth), board);
        foreach (Vector2[] quad in Polygons.Band(outline, RimWidth)) u.Rigid(Arm, Slab(Rim, Depth * 1.25f, 0.006f, quad), At(0, 0, Depth * 0.3f) * board);
    }
}
