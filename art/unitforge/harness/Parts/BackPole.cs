using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A standard on a pole carried on the back: a slim pole standing upright in the unit's stance from a clamp on the
/// back, a collar where it clears the shoulders, a spear finial on its tip, and a <see cref="Banner"/> hung from a
/// crossbar just below the finial. A war banner, a battle standard, a signal flag.
/// </summary>
public sealed record BackPole : IPart
{
    public string Bone { get; init; } = "spine.003";

    /// <summary>The clamp on the back, in the bone's bind space.</summary>
    public Vector3 Mount { get; init; } = new(0.12f, 1.3f, -0.2f);

    /// <summary>Where the pole points in the unit's stance.</summary>
    public Vector3 Lean { get; init; } = Vector3.UnitY;

    /// <summary>The pole from the clamp to the finial.</summary>
    public float Length { get; init; } = 1f;

    /// <summary>The collar's height up the pole from the clamp.</summary>
    public float Collar { get; init; } = 0.2f;

    public MaterialSlot Pole { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>The clamp, the collar and the finial.</summary>
    public MaterialSlot Fittings { get; init; } = MaterialSlot.Trim;

    /// <summary>The banner hung under the finial; its pole, lean and anchor are filled in from the pole.</summary>
    public PoleBanner Banner { get; init; } = new();

    public void Attach(UnitBuild u)
    {
        Matrix4x4 frame = LimbFrame.Square(u, Bone, Mount, Vector3.UnitZ, Lean);
        u.Rigid(Bone, Box(Fittings, 0.07f, 0.1f, 0.05f, 0.01f), frame);
        u.Rigid(Bone, Tube(Pole, [new(0, -0.05f, 0), new(0, Length, 0)], 0.016f, 8), frame);
        u.Rigid(Bone, Cyl(Fittings, 0.03f, 0.05f, 8), At(0, Collar, 0) * frame);
        u.Rigid(Bone, Spike(Fittings, 0.026f, 0.16f, 6), At(0, Length, 0) * frame);
        Vector3 hang = Vector3.Transform(new Vector3(0, Length - 0.03f, 0), frame);
        (Banner with { Bone = Bone, Hang = hang, Lean = Lean }).Attach(u);
    }
}
