using System.Numerics;
using PixelForge.Sdf;

/// <summary>
/// The Abyssal Verdance (Ossuary) batch's face sets: gaunt reef symbiont faces, hooded fungal eyes, and lamprey
/// disc maws. Every face is one centred mark so both sides land symmetrically on every tier.
/// </summary>
public static partial class Faces
{
    /// <summary>
    /// For <see cref="HumanHead"/> worn by a reef symbiont: two bioluminescent lime eyes under dark brow hollows, a
    /// gaunt shaded nose ridge, and a stern dark mouth. Gill marks stay off the cheeks at board size so the head never
    /// reads as having extra eyes.
    /// </summary>
    public static FaceSet Symbiont(HumanHead head, string glow = "#9cff4a", string core = "#e6ffc4")
    {
        var ink = Stamp.Palette(('k', "#182018"), ('G', core), ('g', glow), ('m', "#2b202a"));
        Stamp small = Stamp.Mirrored(ink, 1, "-=-", "-G+", ",-+", ",-m");
        Stamp near = Stamp.Mirrored(ink, 1, ",,,=,", ",-gG+", ",,,-+", ",,,-+", ",,,mm", ",,,,+");
        Stamp close = Stamp.Mirrored(ink, 2, ",,,,,,,", ",====,,", ",-gGg-+", ",,===-+", ",,,,,-+", ",,,,,-+",
            ",,,,-=+", ",,,mmm,", ",,,,++,", ",,,,,,,");
        return new FaceSet([new FaceMark(HumanEyeLine, Vector3.UnitZ, near, Small: small, Close: close, Skin: head.Skin,
            Reach: CheekDepth)]) { Seat = head.Seat };
    }

    /// <summary>
    /// Two narrow lime eyes glaring out from the deep dark hollow beneath a fungal cap or hood, parted by dark shadow
    /// on the centre line so they never merge into one glowing bar.
    /// </summary>
    public static FaceSet FungalHood(Vector3 at, string glow = "#9cff4a", string core = "#e6ffc4")
    {
        var ink = Stamp.Palette(('G', core), ('g', glow));
        return new FaceSet([new(at, Vector3.UnitZ, Stamp.Mirrored(ink, 0, "gG."), Small: Stamp.Mirrored(ink, 0, "G."),
            Skin: MaterialSlot.Abyss, Reach: 0.12f)]);
    }

    /// <summary>
    /// For <see cref="LampreyHead"/>: a circular tooth-ringed oral disc around a dark recessed gullet and glowing
    /// bioluminescent throat, drawn as one mirrored stamp so the teeth never speckle at board size.
    /// </summary>
    public static FaceSet Lamprey(Vector3 at, string glow = "#9cff4a", string core = "#e6ffc4")
    {
        var ink = Stamp.Palette(('k', "#0d0a10"), ('T', "#e6dcc0"), ('G', core), ('g', glow));
        Stamp small = Stamp.Mirrored(ink, 2, ",kT", "kTk", "Tgk", "kTk", ",kT");
        Stamp near = Stamp.Mirrored(ink, 3, ",,kTk", ",TkTk", "kTkkk", "TkgGk", "kTkkk", ",TkTk", ",,kTk");
        Stamp close = Stamp.Mirrored(ink, 4, ",,,kTTk", ",,Tkkkk", ",kTkkTk", "Tkkkggk", "TkkggGk", "Tkkkggk",
            ",kTkkTk", ",,Tkkkk", ",,,kTTk");
        return new FaceSet([new(at, Vector3.UnitZ, near, Small: small, Close: close, Reach: 0.08f)]);
    }

    /// <summary>
    /// For <see cref="HumanHead"/> worn by Thalassa, Reef Sovereign: regal glowing lime eyes under dark brows,
    /// lit nose bridge, and dark plum lips.
    /// </summary>
    public static FaceSet Sovereign(HumanHead head, string glow = "#9cff4a", string core = "#e6ffc4")
    {
        var ink = Stamp.Palette(('G', core), ('g', glow), ('r', "#7a2c54"));
        Stamp small = Stamp.Mirrored(ink, 1, "-=-", "-G+", ",-+", ",rr");
        Stamp near = Stamp.Mirrored(ink, 1, ",,,=,", ",-gG+", ",,,-+", ",,,-+", ",,,rr", ",,,,+");
        Stamp close = Stamp.Mirrored(ink, 2, ",,,,,,,", ",====,,", ",-gGg-+", ",,===-+", ",,,,,-+", ",,,,,-+",
            ",,,,-=+", ",,,rrr,", ",,,,rr,", ",,,,,,,");
        return new FaceSet([new FaceMark(HumanEyeLine, Vector3.UnitZ, near, Small: small, Close: close, Skin: head.Skin,
            Reach: CheekDepth)]) { Seat = head.Seat };
    }

    /// <summary>
    /// For <see cref="BoneHelm"/>: two crisp horizontal glowing visor slits parted by a dark midline bridge inside
    /// the helm's dark recess, rendering identically across all tiers.
    /// </summary>
    public static FaceSet BoneVisor(Vector3 at, string glow = "#9cff4a", string core = "#e6ffc4")
    {
        var ink = Stamp.Palette(('G', core), ('g', glow));
        Stamp near = Stamp.Mirrored(ink, 0, "gGG.");
        Stamp small = Stamp.Mirrored(ink, 0, "GG.");
        Stamp close = Stamp.Mirrored(ink, 1, ",gGGg.", ",GGGG.", ",,,,,,");
        return new FaceSet([new(at, Vector3.UnitZ, near, Small: small, Close: close, Skin: MaterialSlot.Abyss,
            Reach: 0.14f)]);
    }

    /// <summary>
    /// For <see cref="MorayHead"/>: sunken glowing lime predator eyes set along the brow flanks of the eel skull.
    /// </summary>
    public static FaceSet Moray(string glow = "#9cff4a", string core = "#e6ffc4")
    {
        var ink = Stamp.Palette(('k', "#0b0a10"), ('G', core), ('g', glow));
        return new FaceSet([new(new Vector3(0.056f, 1.018f, 0.735f), new Vector3(0.75f, 0.15f, 0.65f),
            Stamp.Of(ink, "kkk", "kGk", "kkk"), Small: Stamp.Of(ink, "kk", "Gk"),
            Close: Stamp.Of(ink, "kkkk", "kgGk", "kkkk"), Paired: true, Reach: 0.08f)]);
    }

    /// <summary>
    /// For <see cref="MantisHead"/>: angled razor-slanted glowing lime predator eye gleams set inside the upper
    /// cranium corners of the triangular mantis head.
    /// </summary>
    public static FaceSet Mantis(Vector3 at, string glow = "#9cff4a", string core = "#e6ffc4")
    {
        var ink = Stamp.Palette(('G', core), ('g', glow));
        Stamp small = Stamp.Mirrored(ink, 1, "g....", ",gG..");
        Stamp near = Stamp.Mirrored(ink, 1, "gG...", ",gGG.");
        Stamp close = Stamp.Mirrored(ink, 1, "gG....", ",gGG..", ",,gG..");
        return new FaceSet([new(at, Vector3.UnitZ, near, Small: small, Close: close,
            Skin: MaterialSlot.Abyss, Reach: 0.14f)]);
    }

    /// <summary>
    /// For the Ossuary Acid Stalker's arachnid mask: menacing glowing lime predator slit eyes parted by a dark
    /// midline bridge inside a dark <see cref="MaterialSlot.Abyss"/> recess.
    /// </summary>
    public static FaceSet Scorpion(Vector3 at, string glow = "#9cff4a", string core = "#e6ffc4")
    {
        var ink = Stamp.Palette(('G', core), ('g', glow));
        Stamp small = Stamp.Mirrored(ink, 0, "GG.");
        Stamp near = Stamp.Mirrored(ink, 0, "gGG.");
        Stamp close = Stamp.Mirrored(ink, 1, ",gGGg.", ",GGGG.", ",,,,,,");
        return new FaceSet([new(at, Vector3.UnitZ, near, Small: small, Close: close,
            Skin: MaterialSlot.Abyss, Reach: 0.14f)]);
    }
}
