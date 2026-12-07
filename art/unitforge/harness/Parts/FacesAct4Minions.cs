using System.Numerics;
using PixelForge.Sdf;

/// <summary>
/// Face sets for the Act 4 Mythic Minions across Dreadwyrm Brood, Arch-Lich Court, and Leviathan Abyss.
/// Every stamp is mirrored about the head's centre line inside a dark <see cref="MaterialSlot.Abyss"/> recess
/// (or on the head's skin) so all ink pixels land identically across Standard, Elite, Champion, and board sizes.
/// </summary>
public static partial class Faces
{
    /// <summary>
    /// Fierce slanted fiery-gold draconic reptile eyes inside a dark brow recess for Dreadwyrm Brood minions
    /// (<c>mythic_ember_whelp</c>, <c>mythic_dragonspawn</c>, <c>mythic_wyrmkin</c>). Angled downward toward the
    /// nasal bridge for an unmistakable predatory dragon scowl across all sizes.
    /// </summary>
    public static FaceSet DreadwyrmEyes(
        Vector3 at,
        Vector3 normal,
        string glow = "#ff9a1a",
        string core = "#fff4b0")
    {
        var ink = Stamp.Palette(('G', core), ('g', glow));
        Stamp small = Stamp.Mirrored(ink, 1,
            "gG..",
            ".GG.");
        Stamp near = Stamp.Mirrored(ink, 1,
            "ggG..",
            ".gGG.");
        Stamp close = Stamp.Mirrored(ink, 1,
            "ggG...",
            ".gGGG.",
            "..ggG.");
        return new FaceSet([new FaceMark(at, normal, near, Small: small, Close: close,
            Skin: MaterialSlot.Abyss, Reach: 0.22f)]);
    }

    /// <summary>
    /// Fierce slanted fiery-gold 3/4 southwest dragon eyes inside a dark <see cref="MaterialSlot.Abyss"/> orbital
    /// trench for <c>mythic_ember_whelp</c>. Asymmetric 3/4 layout gives a bold near eye (screen-right) and
    /// foreshortened far eye (screen-left) beneath the draconic brow ridge across all tiers and sizes.
    /// </summary>
    public static FaceSet EmberWhelpEyes(
        Vector3 at,
        Vector3 normal,
        string glow = "#ff9a1a",
        string core = "#fff6c2")
    {
        var ink = Stamp.Palette(('k', "#0e0812"), ('g', glow), ('G', core));
        Stamp small = Stamp.Of(ink,
            "gGk.gG",
            ".g..g.");
        Stamp near = Stamp.Of(ink,
            "gGkk.ggGGk",
            ".ggk.gGGGg",
            ".....gggg.");
        Stamp close = Stamp.Of(ink,
            "ggGkk..ggGGGk",
            ".gGGk..gGGGGg",
            "..ggk...ggGGg",
            ".........ggg.");
        return new FaceSet([new FaceMark(at, normal, near, Small: small, Close: close,
            Skin: MaterialSlot.Abyss, Reach: 0.30f)]);
    }

    /// <summary>
    /// Horrific unhinged undead ghoul face for <c>mythic_risen_ghoul</c>: huge hollow sunken black skull sockets
    /// with tiny manic staring toxic-green pinprick eyes and a dark skeletal nasal cleft, seated directly above
    /// the sculpted 3D gaping fanged jaw (no duplicate pixel mouth).
    /// </summary>
    public static FaceSet RisenGhoul(
        Vector3 at,
        string glow = "#5eff72",
        string core = "#ecffd6")
    {
        var ink = Stamp.Palette(
            ('k', "#08070d"), ('G', core), ('g', glow), ('d', "#283226"));
        Stamp small = Stamp.Mirrored(ink, 1,
            ".kkk.",
            "kkGk.",
            "kkgk.",
            ".kkk.",
            "...dk");
        Stamp near = Stamp.Mirrored(ink, 1,
            ".kkkk.",
            "kkGgk.",
            "kkgkk.",
            ".kkkk.",
            "d..kk.");
        Stamp close = Stamp.Mirrored(ink, 2,
            ".kkkkk.",
            "kkGGgk.",
            "kkgGgk.",
            "kkkkkk.",
            ".kkkk..",
            "d...kk.");
        return new FaceSet([new FaceMark(at, Vector3.UnitZ, near, Small: small, Close: close,
            Skin: MaterialSlot.Skin, Reach: 0.18f)]);
    }

    /// <summary>
    /// Burning necrotic-emerald cowl eyes inside a dark <see cref="MaterialSlot.Abyss"/> hood hollow for
    /// <c>mythic_ritual_acolyte</c> and <c>mythic_flesh_abomination</c>.
    /// </summary>
    public static FaceSet NecroticEyes(
        Vector3 at,
        string glow = "#5eff72",
        string core = "#e2ffd8")
    {
        var ink = Stamp.Palette(('G', core), ('g', glow));
        Stamp small = Stamp.Mirrored(ink, 0, "GG.");
        Stamp near = Stamp.Mirrored(ink, 0, "gGG.");
        Stamp close = Stamp.Mirrored(ink, 1, ",gGGg.", ",GGGG.", ",,,,,,");
        return new FaceSet([new FaceMark(at, Vector3.UnitZ, near, Small: small, Close: close,
            Skin: MaterialSlot.Abyss, Reach: 0.15f)]);
    }

    /// <summary>
    /// Bioluminescent cyan-teal abyssal predator eyes recessed inside a dark <see cref="MaterialSlot.Abyss"/>
    /// brow hollow for Leviathan Abyss minions (<c>mythic_tide_spawn</c> and <c>mythic_deep_caller</c>).
    /// </summary>
    public static FaceSet AbyssalEyes(
        Vector3 at,
        string glow = "#28f0e8",
        string core = "#d8ffff")
    {
        var ink = Stamp.Palette(('G', core), ('g', glow));
        Stamp small = Stamp.Mirrored(ink, 0, "GG.");
        Stamp near = Stamp.Mirrored(ink, 0, "gGG.");
        Stamp close = Stamp.Mirrored(ink, 1, ",gGGg.", ",GGGG.", ",,,,,,");
        return new FaceSet([new FaceMark(at, Vector3.UnitZ, near, Small: small, Close: close,
            Skin: MaterialSlot.Abyss, Reach: 0.15f)]);
    }
}
