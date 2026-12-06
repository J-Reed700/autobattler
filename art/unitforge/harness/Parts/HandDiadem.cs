using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A diadem of clock hands worn low round a hood or helm: a gilt band circling the head at brow height, and a ring of
/// spade hands standing from it, leaning a little outward, each turned to face outward so the ones on the viewer's side
/// show their spades whole. One band and a few broad hands read as a crown where a small row of tiny points reads as a
/// scribble; it sits tight to the head, not stacked over it, so it never shrinks the body the camera fits around it.
/// </summary>
public sealed record HandDiadem : IPart
{
    public Seat Seat { get; init; } = Seat.On("head");

    /// <summary>The band's height above the floor in the head's bind space, and its radii across and front to back.</summary>
    public Vector3 Band { get; init; } = new(0.118f, 1.77f, 0.13f);

    /// <summary>How many hands stand round the band.</summary>
    public int Count { get; init; } = 7;

    /// <summary>The longest hand's length; the hands behind the head are shorter, so the crown dips at the back.</summary>
    public float Length { get; init; } = 0.12f;

    /// <summary>Degrees each hand leans outward from upright.</summary>
    public float Lean { get; init; } = 14f;

    public MaterialSlot Metal { get; init; } = MaterialSlot.Trim;

    public void Attach(UnitBuild u)
    {
        Vector3[] ring = Enumerable.Range(0, 25).Select(k => new Vector3(Band.X * MathF.Cos(MathF.Tau * k / 24), 0, Band.Z * MathF.Sin(MathF.Tau * k / 24))).ToArray();
        Seat.Rigid(u, Tube(Metal, ring, 0.014f, 6), At(0, Band.Y, 0));
        for (int k = 0; k < Count; k++)
        {
            float a = (MathF.PI * 0.5f) + (MathF.Tau * k / Count), front = 0.5f + (0.5f * MathF.Sin(a));
            float length = Length * (0.65f + (0.35f * front));
            Matrix4x4 stand = Matrix4x4.CreateRotationX(Lean * MathF.PI / 180f) * Matrix4x4.CreateRotationY((MathF.PI / 2f) - a) * At(Band.X * MathF.Cos(a), Band.Y, Band.Z * MathF.Sin(a));
            Seat.Rigid(u, Clockwork.Hand(Metal, length, length * 0.2f, 0.014f), stand);
        }
    }
}
