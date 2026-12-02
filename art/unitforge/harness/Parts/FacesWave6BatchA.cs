using System.Numerics;
using PixelForge.Sdf;

/// <summary>
/// Face set for the Wave 6 Batch A enemy unit <c>enemy_blight_spitter</c>: glowing toxic-green predator eyes anchored
/// symmetrically so every pixel lands on all tiers.
/// </summary>
public static partial class Faces
{
    /// <summary>
    /// For <c>enemy_blight_spitter</c>: toxic-green predator eyes set inside a dark <see cref="MaterialSlot.Abyss"/>
    /// brow recess above the gaping corrosive maw.
    /// </summary>
    public static FaceSet EnemyBlightSpitter(Vector3 at, string glow = "#9cff4a", string core = "#eaffcc")
    {
        var ink = Stamp.Palette(('G', core), ('g', glow));
        Stamp small = Stamp.Mirrored(ink, 0, "GG.");
        Stamp near = Stamp.Mirrored(ink, 0, "gGG.");
        Stamp close = Stamp.Mirrored(ink, 1, ",gGGg.", ",GGGG.", ",,,,,,");
        return new FaceSet([new FaceMark(at, Vector3.UnitZ, near, Small: small, Close: close,
            Skin: MaterialSlot.Abyss, Reach: 0.14f)]);
    }
}
