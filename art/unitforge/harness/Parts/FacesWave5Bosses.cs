using System.Numerics;
using PixelForge.Sdf;

/// <summary>
/// Face sets for the Wave 5 bosses: mirrored toxic-green eyes for the Blight Brood Mother, divided fiery-orange visor
/// optics for the Kinetic Dreadnought, and cold violet void eyes for the Void Harvester. Each mark sits on the viewer
/// midline so every tier and board token lands identical eye pixels.
/// </summary>
public static partial class Faces
{
    /// <summary>
    /// For <c>boss_chitin_brood_queen</c> (Blight Brood Mother): fierce toxic-green slit eyes glaring from inside her
    /// deep dark brow recess, parted on the midline so both eyes read crisply across all tiers and at board size.
    /// </summary>
    public static FaceSet BroodQueenEyes(Vector3 at, Vector3 normal, string glow = "#7cff3a", string core = "#eaffc8")
    {
        var ink = Stamp.Palette(('k', "#0a0810"), ('g', glow), ('G', core));
        Stamp near = Stamp.Mirrored(ink, 0, "gGGk");
        Stamp small = Stamp.Mirrored(ink, 0, "GGk");
        return new FaceSet([new FaceMark(at, normal, near, Small: small, Skin: MaterialSlot.Abyss, Reach: 0.16f)]);
    }

    /// <summary>
    /// For <c>boss_kinetic_dreadnought</c> (Kinetic Dreadnought): a crisp burning fiery-orange visor slit parted by a
    /// dark central bridge inside the heavy steel-and-crimson siege cowl recess.
    /// </summary>
    public static FaceSet KineticDreadnoughtVisor(
        Vector3 at,
        Vector3 normal,
        string glow = "#ff6a3a",
        string core = "#fff0d8")
    {
        var ink = Stamp.Palette(('k', "#0a0810"), ('g', glow), ('G', core));
        Stamp near = Stamp.Mirrored(ink, 1, "kkkk.", "gGGk.", "kkkk.");
        Stamp small = Stamp.Mirrored(ink, 0, "gGk");
        return new FaceSet([new FaceMark(at, normal, near, Small: small, Skin: MaterialSlot.Abyss, Reach: 0.14f)]);
    }

    /// <summary>
    /// For <c>boss_void_harvester</c> (Void Harvester): two narrow glowing void-violet eyes burning inside the dark
    /// obsidian hollow beneath the reaper cowl and eclipse crown.
    /// </summary>
    public static FaceSet VoidHarvesterEyes(
        Vector3 at,
        Vector3 normal,
        string glow = "#d47aff",
        string core = "#f8ebff")
    {
        var ink = Stamp.Palette(('k', "#08060e"), ('g', glow), ('G', core));
        Stamp near = Stamp.Mirrored(ink, 1, "kkkk.", "gGkk.", "kkkk.");
        Stamp small = Stamp.Mirrored(ink, 0, "GGk.");
        return new FaceSet([new FaceMark(at, normal, near, Small: small, Skin: MaterialSlot.Abyss, Reach: 0.14f)]);
    }
}
