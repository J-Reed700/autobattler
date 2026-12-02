using System.Numerics;
using PixelForge.Palette;
using PixelForge.Sdf;

/// <summary>The Forge-n2 batch's face sets.</summary>
public static partial class Faces
{
    /// <summary>
    /// For <see cref="WelderMask"/> on narrow or standard-scale units: a dark visor slit with two crisp glowing eye
    /// bars separated by a dark bridge, narrow enough that all ink pixels land inside the mask's flat front on every
    /// tier including Standard and board size.
    /// </summary>
    public static FaceSet BrawlerVisor(string glow = "#ff9a3a", string core = "#ffe6b8")
    {
        var ink = Stamp.Palette(('k', "#0e0a0c"), ('G', core), ('g', glow));
        return new FaceSet([
            new FaceMark(
                WelderMask.Glass,
                Vector3.UnitZ,
                Stamp.Mirrored(ink, 1, "kkkk", "kGGk", "kggk", "kkkk"),
                Small: Stamp.Mirrored(ink, 1, "kkk", "kGk", "kkk"),
                Skin: MaterialSlot.Plate,
                Reach: 0.12f),
        ]);
    }

    /// <summary>
    /// For a closed knight or dreadnought helm: a crisp full-width glowing visor line across the dark eye slot,
    /// drawing identical pixels across all three tiers and board size without reading as a single central dot.
    /// </summary>
    public static FaceSet StarVisor(string glow = "#ff9a3a", string core = "#ffffff")
    {
        var ink = Stamp.Palette(('G', core), ('g', glow));
        return new FaceSet([
            new FaceMark(
                new Vector3(0, 1.714f, 0.131f),
                Vector3.UnitZ,
                Stamp.Mirrored(ink, 0, "gGGG"),
                Small: Stamp.Mirrored(ink, 0, "gGG"),
                Skin: MaterialSlot.Abyss,
                Reach: 0.14f),
        ]);
    }
}
