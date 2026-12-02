using System.Numerics;
using PixelForge.Sdf;

/// <summary>
/// Face sets for Void and Breach units: respirator goggles/monoeye, cowl/mask eyes, ronin eyes, cyber V-visor, and
/// wraith mask eyes. Each is pinned to the head's centre line with mirrored pixels so all tiers match.
/// </summary>
public static partial class Faces
{
    /// <summary>
    /// For <see cref="RespiratorHelm"/>: a crisp pale-blue/white visor line parted by a 1px dark bridge inside the
    /// dark goggle recess, identical across every tier and board scale.
    /// </summary>
    public static FaceSet LegionGoggles(string glow = "#7ac8ff", string core = "#e6f6ff")
    {
        var ink = Stamp.Palette(('k', "#0a0c12"), ('G', core), ('g', glow));
        Stamp near = Stamp.Mirrored(ink, 1, "kkkk.", "kgGk.", "kkkk.");
        Stamp small = Stamp.Mirrored(ink, 0, "kGk.");
        return new FaceSet([new FaceMark(RespiratorHelm.VisorPoint, Vector3.UnitZ, near, Small: small, Reach: 0.12f)]);
    }

    /// <summary>
    /// For <see cref="RespiratorHelm"/> with <see cref="RespiratorHelm.Monoeye"/>: one large glowing circular lens
    /// centred inside its dark bezel ring, rendered as a symmetric stamp so its size never drifts across tiers.
    /// </summary>
    public static FaceSet LegionMonoeye(string glow = "#7ac8ff", string core = "#e6f6ff")
    {
        var ink = Stamp.Palette(('k', "#0a0c12"), ('G', core), ('g', glow));
        Stamp near = Stamp.Mirrored(ink, 1, "kkk", "kgG", "kGG", "kkk");
        Stamp small = Stamp.Mirrored(ink, 1, "kk", "kG", "kk");
        return new FaceSet([new FaceMark(RespiratorHelm.MonoeyePoint, Vector3.UnitZ, near, Small: small,
            Reach: 0.12f)]);
    }

    /// <summary>
    /// For <see cref="DeepCowl"/> on Void units: two narrow glowing magenta eyes burning inside the dark shadow hollow,
    /// parted by a dark bridge so they never merge into one bar.
    /// </summary>
    public static FaceSet VoidCowl(string glow = "#ff3a8a", string core = "#ffd8ea")
    {
        var ink = Stamp.Palette(('G', core), ('g', glow));
        const float y = 1.675f;
        Stamp near = Stamp.Mirrored(ink, 0, "gG..");
        Stamp small = Stamp.Mirrored(ink, 0, "G..");
        return new FaceSet(
        [
            new FaceMark(new Vector3(0, y, DeepCowl.EyeDepth(0, y)), Vector3.UnitZ, near, Small: small,
                Skin: MaterialSlot.Abyss, Reach: 0.1f),
        ]);
    }

    /// <summary>
    /// For <see cref="FacelessMask"/>: one vertical glowing magenta eye-slit centred in the dark mask recess,
    /// identical across every tier and board scale.
    /// </summary>
    public static FaceSet InquisitorSlit(string glow = "#ff3a8a", string core = "#ffd8ea")
    {
        var ink = Stamp.Palette(('k', "#0c0a14"), ('G', core), ('g', glow));
        Stamp near = Stamp.Mirrored(ink, 2, "kg", "kG", "kG", "kG", "kg");
        Stamp small = Stamp.Mirrored(ink, 1, "kg", "kG", "kg");
        return new FaceSet(
        [
            new FaceMark(FacelessMask.SlitPoint, Vector3.UnitZ, near, Small: small,
                Skin: MaterialSlot.Plate, Reach: 0.08f),
        ]);
    }

    /// <summary>
    /// For <see cref="KasaHat"/>: two narrow burning eyes in the shadow hollow just above the menpo mask.
    /// </summary>
    public static FaceSet Ronin(string glow = "#ff3a8a", string core = "#fff0f7")
    {
        var ink = Stamp.Palette(('k', "#08060e"), ('G', core), ('g', glow));
        Stamp near = Stamp.Mirrored(ink, 1, "kkkkk", "gGGkk");
        Stamp small = Stamp.Mirrored(ink, 0, "gGk");
        return new FaceSet([new(new Vector3(0, 1.682f, 0.105f), Vector3.UnitZ, near, Small: small,
            Skin: MaterialSlot.Abyss, Reach: 0.12f)]);
    }

    /// <summary>
    /// For VEX-9's sleek cyber helmet: a cohesive symmetric V-visor slit in white-cored magenta inside a dark recess.
    /// </summary>
    public static FaceSet Phantom(string glow = "#ff3a8a", string core = "#fff0f7")
    {
        var ink = Stamp.Palette(('k', "#0a0710"), ('G', core), ('g', glow));
        Stamp visor = Stamp.Mirrored(ink, 1, ".kkkk", "gGGkk", ".kggk");
        return new FaceSet([new(new Vector3(0, 1.695f, 0.12f), Vector3.UnitZ, visor, Small: visor,
            Skin: MaterialSlot.Armor, Reach: 0.12f)]);
    }

    /// <summary>
    /// For Horizon Wraith's hooded bone mask: a dark recess with two sharp glowing eyes, no nose or mouth.
    /// </summary>
    public static FaceSet Wraith(string glow = "#ff3a8a", string core = "#fff0f7")
    {
        var ink = Stamp.Palette(('k', "#0a0710"), ('G', core), ('g', glow));
        Stamp near = Stamp.Mirrored(ink, 1, "kkkkk", "gGkkk", "kkkkk");
        Stamp small = Stamp.Mirrored(ink, 0, "Gkk");
        return new FaceSet([new(new Vector3(0, 1.675f, 0.104f), Vector3.UnitZ, near, Small: small,
            Skin: MaterialSlot.Bone, Reach: 0.11f)]);
    }
}
