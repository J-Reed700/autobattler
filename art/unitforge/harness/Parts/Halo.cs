using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A plain ring hung behind the head on the head's bone, so it stays centred on the face as the head turns. The default
/// centre sits behind a hooded head; the camera's downward tilt lifts it to frame the hood. A ring set behind a head that
/// is turned three-quarter on projects off to one side, so <see cref="Frontal"/> stands it square to the viewer instead.
/// </summary>
public sealed record Halo : IPart
{
    public Seat Seat { get; init; } = Seat.On("head");

    public MaterialSlot Material { get; init; } = MaterialSlot.Trim;

    public Vector3 Centre { get; init; } = new(0, 1.69f, -0.2f);

    public float Radius { get; init; } = 0.2f;

    /// <summary>
    /// Stands the ring square to the viewer, as far behind the head's middle as <see cref="Centre"/> is, so it is centred
    /// behind the head on screen however the head turns.
    /// </summary>
    public bool Frontal { get; init; }

    /// <summary>Where the ring's local frame (its plane is XY, centred on the origin) stands in the bone's bind space.</summary>
    public Matrix4x4 Frame(UnitBuild u)
    {
        if (!Frontal) return At(Centre) * Seat.Move;
        return ViewerFrame.On(u, Seat.Bone, Centre with { Z = 0 }, -Centre.Z);
    }

    public void Attach(UnitBuild u)
    {
        Vector3[] ring = Enumerable.Range(0, 33).Select(k => new Vector3(Radius * MathF.Cos(MathF.Tau * k / 32), Radius * MathF.Sin(MathF.Tau * k / 32), 0)).ToArray();
        u.Rigid(Seat.Bone, Tube(Material, ring, 0.014f, 6), Frame(u));
    }
}
