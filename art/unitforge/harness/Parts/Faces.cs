using System.Numerics;
using PixelForge.Sdf;

/// <summary>The named face sets. Each is drawn for one head part and pinned to that part's seat.</summary>
public static partial class Faces
{
    /// <summary>
    /// For <see cref="SkullHead"/>: two dark sockets either side of a bone bridge, a nose hole, and two rows of teeth
    /// split by a dark gap. The sockets are one mirrored stamp, so they match on every tier: at token size each is lit
    /// by a single ember pixel of <paramref name="ember"/> on its inner side, where it lands even when a hood covers
    /// all but a pixel of the skull's far side; close up, by an ember round a <paramref name="core"/> highlight. Drawn
    /// as two paired marks, the sockets touched three-quarter on, and the dark band with a glow in each end read as
    /// spectacles. At board size the whole face is one mirrored stamp on the nose: two near-black sockets each with one
    /// ember pixel on its inner side over a nasal notch, above the dark gap the skull's own jaw leaves. A lone
    /// ember pixel on the pale bone, without its socket, reads as a blank skull; a drawn mouth over the jaw's gap reads
    /// as a scream.
    /// </summary>
    public static FaceSet Skull(string ember = "#5fe04a", string core = "#d8ffb0")
    {
        var ink = Stamp.Palette(('k', "#0b0a10"), ('G', core), ('g', ember), ('T', "#f4ecd6"), ('s', "#8c7e62"));
        return new FaceSet(
        [
            new(new Vector3(0, 1.683f, 0.085f), Vector3.UnitZ, Stamp.Mirrored(ink, 1, "kk,", "kg,", "kk,"),
                Close: Stamp.Mirrored(ink, 1, ",kkk,,", "kgGgk,", "kkgkk,", ",kkk,,"), Reach: 0.08f),
            new(new Vector3(0, 1.657f, 0.083f), Vector3.UnitZ, Stamp.Of(ink, ".k.", "kkk", "k.k"),
                Stamp.Of(ink, "k", "k"), Stamp.Mirrored(ink, 2, "kk.", "kg.", "..k"), Reach: 0.08f),
            new(new Vector3(0, 1.603f, 0.08f), Vector3.UnitZ, Stamp.Of(ink, "TsTsT", "kkkkk", ".TsT."),
                Stamp.Of(ink, "TsT", "kkk", "TsT"), Reach: 0.08f),
        ]);
    }

    /// <summary>
    /// For <see cref="GoblinHead"/>: one whole face, symmetric by construction. Red eyes with a hot core under brows
    /// angled down into a scowl and shadowed by dark bags; a big hooked nose narrowing to a one-pixel bridge, its lit
    /// bulb ringed with a dark outline over two nostrils; a row of skin, then a wide snarl with a fang at each end. Red
    /// rather than yellow, so a gold crown or brass helm above them never reads as more eyes. It reaches as deep as the
    /// nose stands out.
    /// </summary>
    public static FaceSet Goblin()
    {
        var ink = Stamp.Palette(
            ('d', "#22301a"), ('R', "#ff4f2e"), ('Y', "#ffd8c0"),
            ('k', "#140c08"), ('T', "#f2e8c8"), ('m', "#2a0f0c"));
        Stamp small = Stamp.Mirrored(ink, 2, "d,,", ",d,", ",R,", ",,-", ",TT");
        Stamp near = Stamp.Mirrored(ink, 2,
            ",d,,,", ",,dd,", ",RR-+", ",,,-+", ",,d-+", ",,dk-", ",,,,,", ",,Tmm", ",,,,,", ",,,,,", ",,,,,");
        Stamp close = Stamp.Mirrored(ink, 2,
            ",dd,,,,,", ",,,dd,,,", ",-RYR-,+", ",,===,-+", ",,,,,,-+", ",,,,,d-+", ",,,,d-++",
            ",,,,dk=-", ",,,,T,,,", ",,,dTmmm", ",,,,,,,,", ",,,,,,,,", ",,,,,,,,");
        return new FaceSet([new FaceMark(new Vector3(0, 1.694f, 0.075f), Vector3.UnitZ, near,
            Small: small, Close: close, Skin: MaterialSlot.Skin, Reach: CheekDepth)]);
    }

    /// <summary>
    /// For <see cref="SageHead"/>: one whole face, symmetric by construction: dark eyes under bushy grey-white brows,
    /// the hawk nose drawn with a lit ridge between them, and a drooping white moustache over the beard. At token size
    /// the eyes sit a pixel either side of the nose, where the far one still lands beside the hood's shadow, and only
    /// one pixel of mouth shows under the moustache: a wider dark mouth between its white ends read as a grimace with
    /// teeth. Pinned where the eyes sit.
    /// </summary>
    public static FaceSet Sage()
    {
        var ink = Stamp.Palette(('W', "#f6f1e6"), ('B', "#d8d1c4"), ('k', "#24121a"), ('m', "#3a1a1c"));
        Stamp small = Stamp.Mirrored(ink, 0, ",k,", ",-+", "WWm");
        Stamp near = Stamp.Mirrored(ink, 1, ",,,B,", ",,-k+", ",,,-+", ",,,-+", ",,WWW", ",W,,m");
        Stamp close = Stamp.Mirrored(ink, 2,
            ",,,,,,,", ",BBBBB,", ",,-kk-+", ",,,--,+", ",,,,,-+",
            ",,,,,-+", ",,,,-=+", ",,,WWW=", ",WWWWmm", ",,WW,,,");
        return new FaceSet([new FaceMark(new Vector3(0, 1.708f, 0.07f), Vector3.UnitZ, near,
            Small: small, Close: close, Skin: MaterialSlot.Skin, Reach: CheekDepth, Hair: MaterialSlot.Hair)]);
    }

    /// <summary>For <see cref="HoundHead"/>: ember eyes under a dark brow, either side of the brow ridge.</summary>
    public static FaceSet Hound()
    {
        var ink = Stamp.Palette(('k', "#0a0608"), ('Y', "#ffe066"), ('O', "#ff8a1a"));
        return new FaceSet([new(new Vector3(0.060f, 1.024f, 0.728f), new Vector3(0.68f, 0.14f, 0.72f),
            Stamp.Of(ink, "kkk", "OYk"), Stamp.Of(ink, "kk", "Yk"), Stamp.Of(ink, "Y"), Paired: true, Reach: 0.11f)]);
    }
}
