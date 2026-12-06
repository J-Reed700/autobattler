using System.Numerics;
using PixelForge.Sdf;

/// <summary>
/// Face sets for the Expansion Enemies Batch 1 (Blighted Eclipse and Chrono-Vector Syndicate): cracked eclipse masks,
/// toxic cowl eyes, swept cyber-visors, dual-hue syndicate visors, and chrono mono-optic scope lenses. Every stamp is
/// mirrored on the head's centre line so every ink pixel lands identically across Standard, Elite, Champion and board.
/// </summary>
public static partial class Faces
{
    /// <summary>
    /// Cracked eclipse mask eyes for Blighted Eclipse cultists and archons (<see cref="LunarMask"/> or
    /// <see cref="CrescentHeaddress"/>): burning emerald-gold eyes inside a darkened mask crack recess.
    /// </summary>
    public static FaceSet BlightEclipseMask(
        Vector3 eyeLine,
        string glow = "#74ff4a",
        string core = "#e8ffbe",
        MaterialSlot? skin = MaterialSlot.Bone)
    {
        var ink = Stamp.Palette(('k', "#0a100c"), ('G', core), ('g', glow));
        Stamp near = Stamp.Mirrored(ink, 1, "kkkk", "kGgk", "kkkk");
        Stamp small = Stamp.Mirrored(ink, 0, "kGk");
        return new FaceSet([new FaceMark(eyeLine, Vector3.UnitZ, near, Small: small, Skin: skin, Reach: 0.11f)]);
    }

    /// <summary>
    /// Fierce toxic-emerald eyes burning inside a <see cref="DeepCowl"/> hollow for Blighted Eclipse assassins.
    /// </summary>
    public static FaceSet BlightCowlEyes(string glow = "#74ff4a", string core = "#e8ffbe")
    {
        var ink = Stamp.Palette(('G', core), ('g', glow));
        const float y = 1.685f;
        Stamp near = Stamp.Mirrored(ink, 0, "gG.");
        Stamp small = Stamp.Mirrored(ink, 0, "G.");
        return new FaceSet([new FaceMark(new Vector3(0f, y, DeepCowl.EyeDepth(0f, y)), Vector3.UnitZ, near,
            Small: small, Skin: MaterialSlot.Abyss, Reach: 0.12f)]);
    }

    /// <summary>
    /// Swept angular electric-cyan cyber-visor on <see cref="CyberHelm"/> for Chrono-Vector Syndicate raiders and
    /// executioners, parted by a dark bridge on the midline so the slit stays sharp at every scale.
    /// </summary>
    public static FaceSet VectorCyberVisor(string glow = "#38f2ff", string core = "#d8ffff")
    {
        var ink = Stamp.Palette(('k', "#080e14"), ('G', core), ('g', glow));
        Stamp near = Stamp.Mirrored(ink, 1, ".kkkk", "gGGkk", ".kggk");
        Stamp small = Stamp.Mirrored(ink, 0, "gGk");
        return new FaceSet([new FaceMark(new Vector3(0f, 1.695f, 0.12f), Vector3.UnitZ, near, Small: small,
            Skin: MaterialSlot.Armor, Reach: 0.12f)]);
    }

    /// <summary>
    /// Sharp horizontal electric-cyan visor slit inside the dark visor band of <see cref="GearCrestHelm"/> for
    /// Chrono-Vector Syndicate blinkers and lancers.
    /// </summary>
    public static FaceSet VectorSlashVisor(string glow = "#38f2ff", string core = "#d8ffff")
    {
        var ink = Stamp.Palette(('k', "#080e14"), ('G', core), ('g', glow));
        Vector3 slit = GearCrestHelm.Slit + new Vector3(0f, 0f, -0.008f);
        Stamp near = Stamp.Mirrored(ink, 1, "kkkk.", "gGGk.", "kkkk.");
        Stamp small = Stamp.Mirrored(ink, 0, "kGk");
        return new FaceSet([new FaceMark(slit, Vector3.UnitZ, near, Small: small, Reach: 0.12f)]);
    }

    /// <summary>
    /// Glowing electric-cyan chrono-scope monoeye lens centred inside the circular bezel of
    /// <see cref="RespiratorHelm"/> with <see cref="RespiratorHelm.Monoeye"/> for Chrono-Vector Syndicate snipers.
    /// </summary>
    public static FaceSet VectorMonoOptic(string glow = "#38f2ff", string core = "#e6ffff")
    {
        var ink = Stamp.Palette(('k', "#080e14"), ('G', core), ('g', glow));
        Stamp near = Stamp.Mirrored(ink, 1, "kkk", "kgG", "kGG", "kkk");
        Stamp small = Stamp.Mirrored(ink, 1, "kk", "kG", "kk");
        return new FaceSet([new FaceMark(RespiratorHelm.MonoeyePoint, Vector3.UnitZ, near, Small: small,
            Reach: 0.12f)]);
    }
}
