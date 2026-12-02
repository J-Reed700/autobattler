using System.Numerics;
using PixelForge.Imaging;
using PixelForge.Palette;

/// <summary>The Forge batch's face sets.</summary>
public static partial class Faces
{
    /// <summary>Where a <see cref="HumanHead"/>'s face is pinned: the middle of its eye line, on the skin.</summary>
    private static Vector3 HumanEyeLine => new(0, 1.702f, 0.082f);

    /// <summary>
    /// How deep a whole face reaches behind its eye line: back to the edges of the cheeks, where the rim light falls,
    /// so the face is smoothed out to its outline on both sides.
    /// </summary>
    private const float CheekDepth = 0.08f;

    /// <summary>
    /// For <see cref="HumanHead"/>: one whole face, symmetric by construction, drawn at board, token and close-up
    /// size. Brows a shade darker than <paramref name="hair"/>, dark eyes in shaded sockets, a lit nose ridge between
    /// shaded flanks, and a mouth drawn for the head: a drooping moustache of <paramref name="hair"/> over a mouth
    /// parted in the beard, a woman's rosy lips, or a closed mouth over a lit lower lip. Creases across the skin
    /// under the face are smoothed away. Pinned to the head's own seat.
    ///
    /// At board and token size the eyes sit a pixel either side of the nose, each under its own brow. Three-quarter
    /// on, the far side of a head is two or three pixels wide inside its outline, so an eye set two pixels out lands on
    /// the outline or on a helm's cheek guard; and since a pixel lands only with its twin, both eyes went, on the
    /// smaller standard though not on the bigger elite and champion. Set a pixel out, they land on every tier. The
    /// close-up face has room for wider eyes and slanted brows. Set <paramref name="compact"/> on bearded
    /// three-quarter or board-scale heads whose outer moustache/brow pixels fall off the cheek edge.
    /// </summary>
    public static FaceSet Human(HumanHead head, string hair, bool compact = false)
    {
        var palette = Stamp.Palette(('h', hair), ('k', "#1c100c"), ('m', "#4a1e1a"), ('r', "#b05a50"));
        var ink = new Dictionary<char, Rgba32>(palette)
        {
            ['H'] = Rgb.FromHex(hair).Lerp(default, 0.18f).ToRgba32(),
        };
        var (smallMouth, nearMouth, closeMouth) = HumanMouth(head, compact);
        Stamp small = Stamp.Mirrored(ink, 1, compact ? ",H," : "HH,", "-k+", ",-+", smallMouth);
        Stamp near = Stamp.Mirrored(ink, 1, [",,,H,", ",,-k+", ",,,-+", ",,,-+", .. nearMouth]);
        string[] closeRows =
        [
            ",HHH,,,", ",,,,HH,", ",,-kk-+", ",,,--,+", ",,,,,-+", ",,,,,-+", ",,,,-=+", .. closeMouth,
        ];
        Stamp close = Stamp.Mirrored(ink, 2, closeRows);
        return new FaceSet([new FaceMark(HumanEyeLine, Vector3.UnitZ, near, Small: small, Close: close,
            Skin: head.Skin, Reach: CheekDepth, Hair: head.Whiskers ?? head.Hair)]) { Seat = head.Seat };
    }

    /// <summary>
    /// For <see cref="WelderMask"/>: the visor, symmetric by construction. Dark glass across the mask's flat front,
    /// with two lenses burning <paramref name="glow"/> in it round a <paramref name="core"/> centre and a dark bridge
    /// between them, so the mask reads as two eyes, not one slot. At board size each lens is one core pixel.
    /// </summary>
    public static FaceSet Welder(string glow = "#f08a3c", string core = "#ffe6b8")
    {
        var ink = Stamp.Palette(('k', "#160e0c"), ('G', core), ('g', glow));
        Stamp near = Stamp.Mirrored(ink, 1, "kkkkk", "kgGgk", "kgggk", "kkkkk");
        Stamp small = Stamp.Mirrored(ink, 1, "kkk", "kGk", "kkk");
        return new FaceSet([new FaceMark(WelderMask.Glass, Vector3.UnitZ, near, Small: small)]);
    }

    /// <summary>
    /// The rows below a <see cref="Human"/> face's nose at board, token and close-up size. A beard gets a drooping
    /// moustache over a mouth parted in it and the beard's shadow under the lip; a woman rosy lips, and a man a closed
    /// mouth over a lit lower lip, both under a shaded nose tip and a clean upper lip.
    /// </summary>
    private static (string Small, string[] Near, string[] Close) HumanMouth(HumanHead head, bool compact) =>
        head.Beard != BeardCut.None
            ? (compact ? ",hm" : "hhm",
                compact ? [",,hh-", ",,Hmm", ",,,,H"] : [",hhh-", ",H,mm", ",,,,H"],
                [",,hhhh-", ",Hh,mmm", ",H,,,,H"])
        : head.Female ? (",rr", [",,,,-", ",,,,,", ",,,rr", ",,,,r"], [",,,,,,,", ",,,,rrr", ",,,,,rr"])
        : (",==", [",,,-=", ",,,,,", ",,,mm", ",,,,+"], [",,,,,,,", ",,,,mmm", ",,,,,++"]);
}
