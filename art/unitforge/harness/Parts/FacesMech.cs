using System.Numerics;
using PixelForge.Sdf;

/// <summary>
/// The Mech-n1 batch's face sets: crisp glowing furnace slits inside dark recesses, anchored on the midline with
/// <see cref="Stamp.Mirrored"/> so all three tiers draw identical eye pixels.
/// </summary>
public static partial class Faces
{
    /// <summary>
    /// For a radiator grille head: glowing furnace slits burning behind vertical dark iron grille bars, symmetric about
    /// the face midline so it never reads as goofy dots.
    /// </summary>
    public static FaceSet RadiatorSlit(
        Vector3 at,
        string glow = "#ff8a2a",
        string core = "#ffe2a8",
        MaterialSlot? skin = MaterialSlot.Abyss)
    {
        var ink = Stamp.Palette(('k', "#0d090a"), ('g', glow), ('G', core));
        Stamp near = Stamp.Mirrored(ink, 0, "kGGkG");
        Stamp small = Stamp.Mirrored(ink, 0, "kGkG");
        return new FaceSet([new FaceMark(at, Vector3.UnitZ, near, Small: small, Skin: skin, Reach: 0.14f)]);
    }
}
