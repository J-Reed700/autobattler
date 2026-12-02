using System.Numerics;
using PixelForge.Sdf;

/// <summary>
/// Face set for the Act 1 boss (<c>boss_scrapyard_sovereign</c>), anchored symmetrically on the midline so all tiers
/// and board tokens land identical eye pixels.
/// </summary>
public static partial class Faces
{
    /// <summary>
    /// For <c>boss_scrapyard_sovereign</c>: a menacing twin-slit molten furnace visor burning inside the dark
    /// iron helm recess, separated by a solid dark nose bridge so it reads as two glaring furnace eyes at every size.
    /// </summary>
    public static FaceSet ScrapyardVisor(string glow = "#ff8a2a", string core = "#ffe2a8")
    {
        var ink = Stamp.Palette(('k', "#120e12"), ('G', core), ('g', glow));
        Stamp near = Stamp.Mirrored(ink, 0, "gGGk");
        Stamp small = Stamp.Mirrored(ink, 0, "gGk");
        return new FaceSet([
            new FaceMark(new Vector3(0f, 1.714f, 0.132f), Vector3.UnitZ, near, Small: small,
                Skin: MaterialSlot.Abyss, Reach: 0.14f),
        ]);
    }
}
