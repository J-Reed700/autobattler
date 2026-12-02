using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// The Forge's star crown: a plain gold circlet round the head with four-point stars set into its top edge across its
/// front, the middle star tallest and the rest stepping down toward the temples, each leaning out so none cuts into what
/// it rings. The circlet hides each star's lower half, so only their upper points rise above one clean band: stars
/// raised on posts over a low circlet left an opening under each pair of neighbours, and the dark head seen through the
/// pair read as a second set of brows. Fitted to a <see cref="HumanHead"/>; <see cref="Tall"/> sets how high the stars
/// reach above the circlet.
/// </summary>
public sealed record StarCrown : IPart
{
    /// <summary>How far above the circlet's centre the stars' heights are measured from.</summary>
    private const float Foot = 0.01f;

    /// <summary>The circlet's top edge, where the stars' middles sit, as a share of the middle star's height.</summary>
    private const float Band = 0.25f;

    /// <summary>How far each star sits inside the circlet's outer face, so the circlet hides its lower half.</summary>
    private const float Sink = 0.008f;

    /// <summary>How many stars stand across the front, spread evenly between the temples.</summary>
    private const int Count = 5;

    /// <summary>Degrees either side of the face's centre line that the outermost stars stand at.</summary>
    private const float Spread = 70f;

    /// <summary>The middle of the head the circlet rings, in the seat's bind space.</summary>
    private static readonly Vector3 Centre = new(0, 1.76f, -0.004f);

    /// <summary>The circlet's half widths, across and front to back.</summary>
    private static readonly Vector2 Radii = new(0.078f, 0.083f);

    public Seat Seat { get; init; } = Seat.On("head");

    /// <summary>How far the middle star's top reaches above the circlet.</summary>
    public float Tall { get; init; } = 0.12f;

    public MaterialSlot Gold { get; init; } = MaterialSlot.Gold;

    public void Attach(UnitBuild u)
    {
        float top = Band * (Foot + Tall);
        Seat.Rigid(u, Shell(Gold, [V(Radii.X, -0.012f), V(Radii.X + 0.003f, top)], 0.01f, 360f, new(1f, Radii.Y / Radii.X), 90f, 22), At(Centre));
        for (int k = 0; k < Count; k++)
        {
            float t = (2f * k / (Count - 1)) - 1f;
            float a = t * Spread * MathF.PI / 180f, r = Foot + (Tall * (1f - (0.35f * MathF.Abs(t)))) - top;
            Vector3 at = Centre + new Vector3((Radii.X - Sink) * MathF.Sin(a), top, (Radii.Y - Sink) * MathF.Cos(a));
            Seat.Rigid(u, Stars.FourPoint(Gold, r, 0.014f, 0.34f).Moved(Rot(12) * Matrix4x4.CreateRotationY(a) * At(at)), Id);
        }
    }
}
