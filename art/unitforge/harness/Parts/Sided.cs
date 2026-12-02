using System.Numerics;
using PixelForge.Sdf;

/// <summary>
/// Puts a limb part's shape on one or both sides: the drawing is made once for the left limb, and the right gets its
/// mirror image, as <see cref="Seat.Pair"/> does for a full pair.
/// </summary>
public static class Sided
{
    /// <summary>Adds <paramref name="shape"/>, drawn for the left limb on <paramref name="seat"/>, to each of <paramref name="sides"/>.</summary>
    public static void Put(UnitBuild u, Seat seat, Sides sides, Shape shape, Matrix4x4 place)
    {
        if (sides.HasFlag(Sides.Left)) seat.Rigid(u, shape, place);
        if (sides.HasFlag(Sides.Right)) seat.Beside(seat.Bone.Replace(".L", ".R", StringComparison.Ordinal)).Rigid(u, shape, place * Kit.Mirror);
    }
}
