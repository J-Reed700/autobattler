using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A gilt crescent standing over the head with its horns up, a bead resting in the bowl: a bold, simple crown that
/// reads at token size where a ring of small points breaks into a blob. It lies in the plane of the face and rides the
/// head's bone, so it stays centred over the face. The bead sits clear of the horns, so the bowl stays open.
/// </summary>
public sealed record CrescentTiara : IPart
{
    public Seat Seat { get; init; } = Seat.On("head");

    /// <summary>The centre of the circle the bowl is cut from, in the head's bind space.</summary>
    public Vector3 Centre { get; init; } = new(0, 1.993f, -0.02f);

    public float Radius { get; init; } = 0.18f;

    /// <summary>
    /// How much of the circle's lower half the crescent covers, in degrees: 180 runs the horns level with the centre.
    /// </summary>
    public float Span { get; init; } = 160f;

    public MaterialSlot Metal { get; init; } = MaterialSlot.Trim;

    /// <summary>Optional circlet band around the brow; when null, only the crescent is drawn.</summary>
    public MaterialSlot? Band { get; init; }

    /// <summary>Whether a bead rests inside the crescent's bowl.</summary>
    public bool Bead { get; init; } = true;

    /// <summary>Scales the crescent's tube thickness; 1 keeps the default thickness.</summary>
    public float TubeScale { get; init; } = 1f;

    public void Attach(UnitBuild u)
    {
        if (Band is { } band)
        {
            Seat.Rigid(u, Shell(band, [V(0.078f, 1.746f), V(0.081f, 1.768f)], 0.008f, 360f, new(1f, 1.07f), 90f, 22),
                Id);
        }
        float start = (270f - (Span / 2f)) * MathF.PI / 180f, step = Span * MathF.PI / 180f / 16f;
        Vector3[] arc = Enumerable.Range(0, 17).Select(k => new Vector3(Radius * MathF.Cos(start + (k * step)),
            Radius * MathF.Sin(start + (k * step)), 0)).ToArray();
        float[] radii = Enumerable.Range(0,
            17).Select(k => (0.016f + (0.018f * MathF.Sin(MathF.PI * k / 16f))) * TubeScale).ToArray();
        Seat.Rigid(u, Tube(Metal, arc, radii, 8), At(Centre));
        if (Bead) Seat.Rigid(u, Ball(Metal, 0.045f, 0.045f, 0.04f, 10, 6), At(Centre + new Vector3(0, -Radius * 0.28f,
            0)));
    }
}
