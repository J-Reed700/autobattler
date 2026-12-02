using System.Numerics;
using PixelForge.Sdf;

/// <summary>
/// Face sets for the <c>bosses-n1</c> batch: the Obsidian Warden's single blazing magenta beam eye and the Forge
/// Colossus's industrial furnace-slit visor, pinned to the head's midline so all tiers render identically.
/// </summary>
public static partial class Faces
{
    /// <summary>
    /// For <c>obsidian_warden</c>: a single blazing white-cored magenta cyclopean beam eye centred inside the dark
    /// recessed visor cavity of the faceted obsidian wedge helm.
    /// </summary>
    public static FaceSet ObsidianBeamEye(
        Vector3 at,
        string glow = "#ff3a8a",
        string core = "#fff0f8")
    {
        var ink = Stamp.Palette(('k', "#07050c"), ('g', glow), ('G', core));
        Stamp near = Stamp.Mirrored(ink, 1, "kkkkk", "kgGGG", "kkkkk");
        Stamp small = Stamp.Mirrored(ink, 1, "kkkk", "kgGG", "kkkk");
        return new FaceSet(
        [
            new FaceMark(at, Vector3.UnitZ, near, Small: small, Skin: MaterialSlot.Abyss, Reach: 0.14f),
        ]);
    }

    /// <summary>
    /// For <c>forge_colossus</c>: a molten orange furnace visor slit glowing behind dark riveted iron bars inside
    /// the furnace helm recess.
    /// </summary>
    public static FaceSet FurnaceVisor(
        Vector3 at,
        string glow = "#ff7a1a",
        string core = "#ffe29a")
    {
        var ink = Stamp.Palette(('k', "#0d090a"), ('g', glow), ('G', core));
        Stamp near = Stamp.Mirrored(ink, 1, "kkkkk", "kGGkG", "kggkg", "kkkkk");
        Stamp small = Stamp.Mirrored(ink, 1, "kkkk", "kGkG", "kkkk");
        return new FaceSet(
        [
            new FaceMark(at, Vector3.UnitZ, near, Small: small, Skin: MaterialSlot.Abyss, Reach: 0.14f),
        ]);
    }
}
