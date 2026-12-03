using System.Numerics;
using PixelForge.Sdf;

/// <summary>
/// The Chrono batch's face sets: glowing visors, cowled faces and masks, each drawn for one head part. Every symmetric
/// face is one mark on the head's centre line with a <see cref="Stamp.Mirrored"/> stamp, so both eyes land as mirror
/// images of each other and the render is framed on that centre line, which keeps a helm's keel or a mask's seam
/// between them.
/// </summary>
public static partial class Faces
{
    /// <summary>
    /// For <see cref="GearCrestHelm"/>: two eye slits burning <paramref name="glow"/> in the dark visor band under the
    /// brow ridge, parted by a dark pixel. A closed helm shows eyes and nothing else: breathing holes drawn below read
    /// as a mouth on the steel. Each eye is two pixels: a third, outer pixel lands on the band's turned edge only when
    /// the head draws large enough, so the champion's eyes came out wider than the standard's on one camera.
    /// </summary>
    public static FaceSet Visor(string glow = "#5fffd0", string core = "#e6fff6")
    {
        var ink = Stamp.Palette(('k', "#081214"), ('G', core), ('g', glow));
        Vector3 slit = GearCrestHelm.Slit + new Vector3(0, 0, -0.008f);
        return new FaceSet([new(slit, Vector3.UnitZ, Stamp.Mirrored(ink, 0, "kkk.", "kGg."), Small: Stamp.Mirrored(ink,
            0, "G.."))]);
    }

    /// <summary>
    /// For <see cref="DeepCowl"/>: two narrow eyes burning <paramref name="glow"/> in the hood's hollow, each with a
    /// <paramref name="core"/> inner corner, parted by one dark pixel on the centre line. At board size each eye is one
    /// core pixel. They land only on the hollow, and as deep into it as the hood shows it with the head turned
    /// three-quarter on; set a pixel wider, they fell on the hood's side walls at board size and vanished.
    /// </summary>
    public static FaceSet Executioner(string glow = "#5fffd0", string core = "#e6fff6")
    {
        var ink = Stamp.Palette(('G', core), ('g', glow));
        const float y = 1.69f;
        return new FaceSet([new(new Vector3(0, y, DeepCowl.EyeDepth(0, y)), Vector3.UnitZ, Stamp.Mirrored(ink, 0,
            "gG."), Small: Stamp.Mirrored(ink, 0, "G."), Skin: MaterialSlot.Abyss, Reach: 0.1f)]);
    }

    /// <summary>
    /// For <see cref="DeepCowl"/> with a pale mask in the hollow: a dark recess across the mask under the brow with two
    /// eyes in it, each a <paramref name="core"/> pixel with a <paramref name="glow"/> pixel on its inner side, three
    /// dark pixels apart so they read as two eyes and never one bar. The mark sits on the mask's centre line: the head
    /// is turned square to the viewer, so the face's front centre is the hood's own. Two pixels each on every tier, and
    /// the same stamp at board size, where the tiers straddle the small-feature size. A mask shows eyes and nothing
    /// else: a mouth seam drawn on it reads as a face painted on the mask.
    /// </summary>
    public static FaceSet Stalker(string glow = "#5fffd0", string core = "#e6fff6")
    {
        Stamp eyes = Stamp.Mirrored(Stamp.Palette(('k', "#081214"), ('G', core), ('g', glow)), 2, ".....", "kkkkk",
            "kGgkk");
        const float x = 0f, y = 1.665f;
        return new FaceSet(
        [
            new(new Vector3(x, y, DeepCowl.EyeDepth(x, y)), Vector3.UnitZ, eyes, Small: eyes, Reach: 0.06f),
        ]);
    }

    /// <summary>
    /// For <see cref="KeelHelm"/>: two eyes in the dark slit under the brow band, each a <paramref name="core"/> pixel
    /// with a <paramref name="glow"/> pixel on its inner side, either side of the gilt keel, set wide enough that the
    /// keel and the dark beside it part them on the smallest helm, so they never run together into one glowing bar. Two
    /// pixels each at token size, never three: a third, outer pixel landed on the larger tiers' helms only, so their
    /// eyes grew. The reach runs back into the slit, where a nearer one dropped the core pixel on one tier and not the
    /// next. At board size each eye is one core pixel: the core landed only on the largest head there.
    /// </summary>
    public static FaceSet Keel(string glow = "#5fffd0", string core = "#e6fff6")
    {
        var ink = Stamp.Palette(('G', core), ('g', glow));
        return new FaceSet([new(KeelHelm.Eyes, Vector3.UnitZ, Stamp.Mirrored(ink, 0, "Gg.."), Small: Stamp.Mirrored(ink,
            0, "G.."), Reach: 0.06f)]);
    }

    /// <summary>
    /// For a straight-on closed helm or porcelain mask (<see cref="Greathelm"/> with <c>headOn: true</c>): two crisp
    /// horizontal glowing visor slits in a dark recess, mirrored cleanly about the centre line so both eyes match pixel
    /// for pixel on every tier and at board size.
    /// </summary>
    public static FaceSet StraightVisor(float y = 1.709f, float z = 0.133f, string glow = "#5fffd0",
        string core = "#e6fff6")
    {
        var ink = Stamp.Palette(('k', "#081214"), ('G', core), ('g', glow));
        Stamp near = Stamp.Mirrored(ink, 1, "kkkk", "gGGk", "kkkk");
        Stamp small = Stamp.Mirrored(ink, 0, "kGk");
        return new FaceSet([new(new Vector3(0, y, z), Vector3.UnitZ, near, Small: small, Reach: 0.08f)]);
    }
}
