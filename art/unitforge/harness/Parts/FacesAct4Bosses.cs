using System.Numerics;
using PixelForge.Sdf;

/// <summary>
/// Face sets for the Act 4 Mythic Colossal Bosses facing 3/4 southwest: fierce white-gold draconic eyes for Sol-Maw,
/// burning emerald-cyan skeletal sockets for Malakor, and abyssal magenta-cyan predator eyes for Charybdis. Each mark
/// uses asymmetric 3/4 southwest stamps so the foreshortened far eye (screen-left) and bold near eye (screen-right)
/// land identically across all tiers and board/token sizes without mirror-twin clipping.
/// </summary>
public static partial class Faces
{
    /// <summary>
    /// For <c>boss_sol_maw</c> (Sol-Maw, The Astral Dreadwyrm): angled fierce glowing white-gold 3/4 dragon eyes set
    /// inside an obsidian orbital recess beneath the horned brow, gazing southwest.
    /// </summary>
    public static FaceSet SolMawEyes(
        Vector3 at,
        Vector3 normal,
        string glow = "#ffaa2b",
        string core = "#fff8d6")
    {
        var ink = Stamp.Palette(('k', "#0c080a"), ('g', glow), ('G', core));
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
        return new FaceSet([
            new FaceMark(at, normal, near, Small: small, Close: close, Skin: MaterialSlot.Abyss, Reach: 0.42f),
        ]);
    }

    /// <summary>
    /// For <c>boss_malakor</c> (Malakor, The Ossuary Arch-Lich): sinister deeply sunken angular 3/4 skull sockets
    /// separated by a pale-bone nasal bridge and dark skeletal nasal cavity, burning with slanted piercing
    /// emerald-cyan necrotic flames gazing southwest.
    /// </summary>
    public static FaceSet MalakorEyes(
        Vector3 at,
        Vector3 normal,
        string glow = "#1ef0a8",
        string core = "#e6fff8")
    {
        var ink = Stamp.Palette(
            ('k', "#07050c"), ('g', glow), ('G', core), ('b', "#eee4cc"), ('p', "#c2b69c"));
        Stamp small = Stamp.Of(ink,
            ".kkbbkkk.",
            "kgGbpkkGg",
            "bggbpkGGg",
            ".bpkkpbb.");
        Stamp near = Stamp.Of(ink,
            ".bkkkbbkkkkb.",
            "kgggkbpkkgggk",
            "kgGGkbpkgGGGg",
            "kggGkbpkgGGGg",
            ".bggkppkgggb.",
            "..bpkkkkpbb..");
        Stamp close = Stamp.Of(ink,
            ".bbkkkkbbbkkkkkb.",
            "kkggggkbbpkkggggk",
            "kggGGGkbbpkgGGGGg",
            "kggGGGkbppkgGGGGg",
            "k.ggggkpppkkggggk",
            ".bbggkkpkkpkggbb.",
            "..bbppkkkkkppbb..");
        return new FaceSet([
            new FaceMark(at, normal, near, Small: small, Close: close, Skin: MaterialSlot.Abyss, Reach: 0.48f),
        ]);
    }

    /// <summary>
    /// For <c>boss_charybdis</c> (Charybdis, The Abyssal Void Leviathan): piercing 3/4 bioluminescent magenta-cyan
    /// abyssal predator eyes with upper cyan secondary optics burning inside a deep void brow trench.
    /// </summary>
    public static FaceSet CharybdisEyes(
        Vector3 at,
        Vector3 normal,
        string magenta = "#ff38c8",
        string cyan = "#2cf4ff",
        string core = "#ffffff")
    {
        var ink = Stamp.Palette(('k', "#060410"), ('m', magenta), ('c', cyan), ('W', core));
        Stamp small = Stamp.Of(ink,
            "ck..cW",
            "mWk.mW");
        Stamp near = Stamp.Of(ink,
            "cck..ccWck",
            "mWWk.mWWWm",
            ".mmk..mmm.");
        Stamp close = Stamp.Of(ink,
            "ccWk...ccWWck",
            "mWWmk..mWWWWm",
            ".mWWk..mWWWWm",
            "..mmk...mmmm.");
        return new FaceSet([
            new FaceMark(at, normal, near, Small: small, Close: close, Skin: MaterialSlot.Abyss, Reach: 0.42f),
        ]);
    }
}
