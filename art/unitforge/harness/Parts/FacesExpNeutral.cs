using System.Numerics;
using PixelForge.Sdf;

/// <summary>
/// Face sets for the Neutral expansion player units and Ironclad Crucible enemies. Every stamp is mirrored about
/// the head's centre line and constrained to its visor, mask, or cowl hollow so all ink pixels land identically
/// across Standard, Elite, Champion, and board sizes.
/// </summary>
public static partial class Faces
{
    /// <summary>
    /// Twin glowing tactical eyes inside a closed <see cref="Greathelm"/> dark visor slit, parted by a dark bridge
    /// on the centre line so both eyes read cleanly at ladder and board sizes.
    /// </summary>
    public static FaceSet MercenaryVisor(
        float height = 1.714f,
        string glow = "#38d8c8",
        string core = "#dcfffa")
    {
        var ink = Stamp.Palette(('g', glow), ('G', core));
        Stamp near = Stamp.Mirrored(ink, 0, "gG.");
        Stamp small = Stamp.Mirrored(ink, 0, "G.");
        return new FaceSet([new FaceMark(new Vector3(0f, height, 0.132f), Vector3.UnitZ, near, Small: small,
            Skin: MaterialSlot.Abyss, Reach: 0.14f)]);
    }

    /// <summary>
    /// Dual-lens glowing tactical visor goggles inside a <see cref="RespiratorHelm"/> dark recess for
    /// <c>neutral_field_medic</c>.
    /// </summary>
    public static FaceSet MedicGoggles(string glow = "#2cd8c8", string core = "#e0fffa")
    {
        var ink = Stamp.Palette(('k', "#0b1418"), ('g', glow), ('G', core));
        Stamp near = Stamp.Mirrored(ink, 0, "gG.");
        Stamp small = Stamp.Mirrored(ink, 0, "G.");
        return new FaceSet([new FaceMark(RespiratorHelm.VisorPoint, Vector3.UnitZ, near, Small: small,
            Skin: MaterialSlot.Abyss, Reach: 0.12f)]);
    }

    /// <summary>
    /// Dual glowing visor lenses on the flat front of a <see cref="WelderMask"/>, separated by a dark bridge so the
    /// mask reads as two lenses at every tier and board size.
    /// </summary>
    public static FaceSet SapperVisor(
        string glow = "#ff9a2e",
        string core = "#ffebb8",
        MaterialSlot mask = MaterialSlot.Plate)
    {
        var ink = Stamp.Palette(('k', "#100c0e"), ('g', glow), ('G', core));
        Stamp near = Stamp.Mirrored(ink, 1, "kkkk", "kGGk", "kggk", "kkkk");
        Stamp small = Stamp.Mirrored(ink, 1, "kkk", "kGk", "kkk");
        return new FaceSet([new FaceMark(WelderMask.Glass, Vector3.UnitZ, near, Small: small,
            Skin: mask, Reach: 0.12f)]);
    }

    /// <summary>
    /// Twin luminous eyes set inside a <see cref="DeepCowl"/> dark hollow, symmetric about the cowl centre line
    /// for <c>neutral_mana_siphon_adept</c> and <c>neutral_aether_duelist</c>.
    /// </summary>
    public static FaceSet CowlArcEyes(
        string glow = "#5ce8ff",
        string core = "#e8fdff",
        Seat? seat = null)
    {
        var ink = Stamp.Palette(('g', glow), ('G', core));
        const float y = 1.694f;
        Stamp near = Stamp.Mirrored(ink, 0, "gG.");
        Stamp small = Stamp.Mirrored(ink, 0, "G.");
        return new FaceSet([new FaceMark(new Vector3(0f, y, DeepCowl.EyeDepth(0f, y)), Vector3.UnitZ, near,
            Small: small, Skin: MaterialSlot.Abyss, Reach: 0.12f)])
        {
            Seat = seat ?? Seat.On("head"),
        };
    }

    /// <summary>
    /// Radiant starlight visor slit across a closed <see cref="Greathelm"/> for <c>neutral_astral_paragon</c>,
    /// drawing identical crisp glowing pixels on every tier and at board size.
    /// </summary>
    public static FaceSet AstralParagonVisor(
        float height = 1.714f,
        string glow = "#6edcff",
        string core = "#f2fdff")
    {
        var ink = Stamp.Palette(('g', glow), ('G', core));
        Stamp near = Stamp.Mirrored(ink, 0, "gGGG");
        Stamp small = Stamp.Mirrored(ink, 0, "gGG");
        return new FaceSet([new FaceMark(new Vector3(0f, height, 0.132f), Vector3.UnitZ, near, Small: small,
            Skin: MaterialSlot.Abyss, Reach: 0.14f)]);
    }

    /// <summary>
    /// Molten amber-orange furnace visor slit inside a dark forged-iron <see cref="Greathelm"/> for the Ironclad
    /// Crucible constructs.
    /// </summary>
    public static FaceSet CrucibleVisor(
        float height = 1.714f,
        string glow = "#ff7c1c",
        string core = "#ffe8a4")
    {
        var ink = Stamp.Palette(('g', glow), ('G', core));
        Stamp near = Stamp.Mirrored(ink, 0, "gGGG");
        Stamp small = Stamp.Mirrored(ink, 0, "gGG");
        return new FaceSet([new FaceMark(new Vector3(0f, height, 0.132f), Vector3.UnitZ, near, Small: small,
            Skin: MaterialSlot.Abyss, Reach: 0.14f)]);
    }
}
