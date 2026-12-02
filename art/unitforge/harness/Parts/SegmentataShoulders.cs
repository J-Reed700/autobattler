using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A legionary's shoulder guards, the shoulder half of a <see cref="Lorica"/>: curved plates arched over each shoulder
/// from front to back, lapped one over the next from the top of the shoulder down the upper arm, each a little wider
/// than the one above, and only the lowest edged in trim. Stacked bands read as Roman plate from any side, where one
/// closed dome reads as a ball. They ride the upper arm, so they follow it however it hangs.
/// </summary>
public sealed record SegmentataShoulders : IPart
{
    /// <summary>The shoulder end of the upper arm, in its bind space.</summary>
    private static readonly Vector3 Shoulder = new(0.2f, 1.441f, -0.065f);

    /// <summary>
    /// The top plate's radius round the arm and how much wider each plate below it is; how far each plate reaches down
    /// the arm, and so where the next one starts; and how far each plate's lower edge splays out over the next.
    /// </summary>
    private const float Radius = 0.092f, Flare = 0.012f, Step = 0.05f, Splay = 0.02f;

    public Seat Seat { get; init; } = Seat.On("upper_arm.L");

    public Sides Sides { get; init; } = Sides.Both;

    /// <summary>How many plates step down each arm.</summary>
    public int Lames { get; init; } = 3;

    public MaterialSlot Plate { get; init; } = MaterialSlot.Plate;

    /// <summary>The lowest plate's edge.</summary>
    public MaterialSlot Trim { get; init; } = MaterialSlot.Trim;

    public void Attach(UnitBuild u)
    {
        const float top = -0.06f,
            lap = 0.012f; // the top plate starts inboard of the joint, over the shoulder; each laps the next
        for (int k = 0; k < Lames; k++)
        {
            float r = Radius + (k * Flare);
            Vector2[] band = k == 0 ? [V(r * 0.45f, -0.035f), V(r * 0.85f, -0.012f), V(r, 0.008f), V(r + Splay,
                Step + lap)] : [V(r, 0), V(r + Splay, Step + lap)];
            Matrix4x4 lame = Rot(0, 0, -90) * At(Shoulder.X + top + (k * Step), Shoulder.Y, Shoulder.Z);
            Sided.Put(u, Seat, Sides, Shell(Plate, band, 0.013f, 230f, null, 180f, 16), lame);
            if (k == Lames - 1) Sided.Put(u, Seat, Sides, Shell(Trim, [V(r + Splay, Step), V(r + Splay + 0.003f,
                Step + lap + 0.004f)], 0.014f, 230f, null, 180f, 16), lame);
        }
    }
}
