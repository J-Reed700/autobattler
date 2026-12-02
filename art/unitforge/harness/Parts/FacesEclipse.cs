using System.Numerics;
using PixelForge.Sdf;

/// <summary>
/// The Eclipse batch's face sets: mirrored visor slits for masked archons and twin-faced oracles, pinned to the mask's
/// centre line so both eyes land identically on every tier.
/// </summary>
public static partial class Faces
{
    /// <summary>
    /// A dark visor slit across a smooth mask with two glowing eyes parted by dark pixels on the centre line so they
    /// never merge into one bar at token or board size.
    /// </summary>
    public static FaceSet MaskVisor(Vector3 eyeLine, string glow = "#d47aff", string core = "#f5e6ff",
        MaterialSlot? skin = null)
    {
        var ink = Stamp.Palette(('k', "#0c0a14"), ('G', core), ('g', glow));
        Stamp near = Stamp.Mirrored(ink, 2, "....", "kkkk", "kGgk");
        return new FaceSet([new(eyeLine, Vector3.UnitZ, near, Small: near, Skin: skin, Reach: 0.08f)]);
    }
}
