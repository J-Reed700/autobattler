using System.Numerics;
using PixelForge.Sdf;

/// <summary>
/// Face sets for the Wave 6 Batch A enemy units: glowing toxic-green spitter eyes, industrial scrap-golem visor
/// optics, and crimson-magenta rift-phantom eyes, anchored symmetrically so every pixel lands on all tiers.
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

    /// <summary>
    /// For <c>enemy_scrap_golem</c>: twin glowing molten-orange furnace optics recessed inside a dark iron visor slit.
    /// </summary>
    public static FaceSet EnemyScrapGolem(Vector3 at, string glow = "#ff8a2a", string core = "#fff0cc")
    {
        var ink = Stamp.Palette(('G', core), ('g', glow));
        Stamp small = Stamp.Mirrored(ink, 0, "GG.");
        Stamp near = Stamp.Mirrored(ink, 0, "gGG.");
        Stamp close = Stamp.Mirrored(ink, 1, ",gGGg.", ",GGGG.", ",,,,,,");
        return new FaceSet([new FaceMark(at, Vector3.UnitZ, near, Small: small, Close: close,
            Skin: MaterialSlot.Abyss, Reach: 0.14f)]);
    }

    /// <summary>
    /// For <c>enemy_rift_phantom</c>: crimson-magenta rift-bleed eyes burning in the dark spectral cowl hollow.
    /// </summary>
    public static FaceSet EnemyRiftPhantom(Vector3 at, string glow = "#ff3a8a", string core = "#ffe6f2")
    {
        var ink = Stamp.Palette(('G', core), ('g', glow));
        Stamp small = Stamp.Mirrored(ink, 0, "G..");
        Stamp near = Stamp.Mirrored(ink, 0, "gG..");
        Stamp close = Stamp.Mirrored(ink, 1, ",gGG.", ",GG..", ",,,,,");
        return new FaceSet([new FaceMark(at, Vector3.UnitZ, near, Small: small, Close: close,
            Skin: MaterialSlot.Abyss, Reach: 0.14f)]);
    }
}
