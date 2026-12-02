using PixelForge.Sdf;
using static Kit;

/// <summary>A pauldron on each shoulder of three overlapping curved lames, each wider and shorter than the one above.</summary>
public sealed record LamedPauldrons : IPart
{
    /// <summary>Each lame as (distance out along the arm, radius, depth down the arm).</summary>
    private static (float Out, float Radius, float Depth)[] Lames => [(0.17f, 0.078f, 0.07f), (0.225f, 0.087f, 0.06f), (0.275f, 0.095f, 0.05f)];

    public Seat Seat { get; init; } = Seat.On("upper_arm.L");

    public MaterialSlot Material { get; init; } = MaterialSlot.Trim;

    public void Attach(UnitBuild u)
    {
        foreach (var (x, r, len) in Lames)
        {
            Seat.Pair(u, Shell(Material, [V(r, 0), V(r + 0.008f, len)], 0.012f, 200f, null, 180f, 12).Moved(Rot(0, 0, -90)), At(x, 1.441f, -0.065f));
        }
    }
}
