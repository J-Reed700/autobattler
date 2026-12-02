using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A sighting lens riding a forearm: a short drum of housing strapped to the arm's outer face, standing off it toward
/// the viewer, ringed in trim and capped by a glowing lens. It stays square in the stance however thick the forearm. A
/// fire-control gauntlet, a rangefinder, a targeting eyepiece.
/// </summary>
public sealed record SightLens : IPart
{
    public string Arm { get; init; } = "forearm.L";

    /// <summary>Where the drum is strapped, in the forearm's bind space.</summary>
    public Vector3 Mount { get; init; } = new(0.62f, 1.441f, -0.068f);

    /// <summary>The way the lens looks, in the unit's stance.</summary>
    public Vector3 Face { get; init; } = new(0.2f, 0f, 1f);

    public float Radius { get; init; } = 0.055f;

    /// <summary>How far the drum stands out from the strap point.</summary>
    public float Standoff { get; init; } = 0.06f;

    public MaterialSlot Housing { get; init; } = MaterialSlot.Armor;

    public MaterialSlot Rim { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Lens { get; init; } = MaterialSlot.Energy;

    public void Attach(UnitBuild u)
    {
        Matrix4x4 frame = LimbFrame.Square(u, Arm, Mount, Face, Vector3.UnitY), face = Rot(90) * At(0, 0,
            Standoff) * frame;
        u.Rigid(Arm, Cyl(Housing, Radius, 0.07f, 10), face);
        u.Rigid(Arm, Cyl(Rim, Radius * 1.12f, 0.02f, 10), At(0, 0.02f, 0) * face);
        u.Rigid(Arm, Ball(Lens, Radius * 0.62f, 10), At(0, 0.05f, 0) * face);
    }
}
