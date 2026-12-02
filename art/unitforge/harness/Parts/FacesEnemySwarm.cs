using System.Numerics;
using PixelForge.Sdf;

/// <summary>
/// Face sets for the Wave 5 enemy swarm batch: crisp glowing eyes, furnace slits, and eclipse orbs anchored so every
/// ink pixel lands identically across all tiers and at board size.
/// </summary>
public static partial class Faces
{
    /// <summary>
    /// For <c>enemy_chitin_scuttler</c>: narrow glowing blight-lime predator eyes tucked high inside the dark mouth
    /// cavity recess beneath its overhanging bone brow plate.
    /// </summary>
    public static FaceSet ScuttlerEyes(Vector3 at, string glow = "#9cff4a", string core = "#eaffcc")
    {
        var ink = Stamp.Palette(('G', core), ('g', glow));
        Stamp small = Stamp.Mirrored(ink, 0, "GG.");
        Stamp near = Stamp.Mirrored(ink, 0, "gGG.");
        Stamp close = Stamp.Mirrored(ink, 1, ",gGGg.", ",GGGG.", ",,,,,,");
        return new FaceSet([new FaceMark(at, Vector3.UnitZ, near, Small: small, Close: close,
            Skin: MaterialSlot.Abyss, Reach: 0.14f)]);
    }

    /// <summary>
    /// For <c>enemy_swarm_mite</c>: fierce tight-set crimson-orange optic eyes recessed in the dark anterior visor slit
    /// beneath the spiky carapace brow.
    /// </summary>
    public static FaceSet MiteEyes(Vector3 at, string glow = "#ff5a2a", string core = "#ffe8c8")
    {
        var ink = Stamp.Palette(('G', core), ('g', glow));
        Stamp small = Stamp.Mirrored(ink, 0, "GG.");
        Stamp near = Stamp.Mirrored(ink, 0, "gGG.");
        Stamp close = Stamp.Mirrored(ink, 1, ",gGGg.", ",GGGG.", ",,,,,,");
        return new FaceSet([new FaceMark(at, Vector3.UnitZ, near, Small: small, Close: close,
            Skin: MaterialSlot.Abyss, Reach: 0.14f)]);
    }

    /// <summary>
    /// For <c>enemy_scrap_mender_drone</c>: a symmetrical glowing amber optic lens set inside a dark circular visor
    /// faceplate.
    /// </summary>
    public static FaceSet MenderOptic(Vector3 at, Vector3 normal, string glow = "#ff9a2e", string core = "#fff2cc")
    {
        var ink = Stamp.Palette(('k', "#0c0a14"), ('G', core), ('g', glow));
        Stamp small = Stamp.Mirrored(ink, 1, "kg", "GG", "kg");
        Stamp near = Stamp.Mirrored(ink, 1, "kgg", "gGG", "kgg");
        Stamp close = Stamp.Mirrored(ink, 1, "kggg", "kgGG", "kGGG", "kgGG");
        return new FaceSet([new FaceMark(at, normal, near, Small: small, Close: close,
            Skin: MaterialSlot.Abyss, Reach: 0.14f)]);
    }
}
