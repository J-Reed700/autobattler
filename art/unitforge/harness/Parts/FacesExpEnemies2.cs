using System.Numerics;
using PixelForge.Sdf;

/// <summary>
/// Face sets for Expansion Batch 4 (Swarm-Flux Brood and Null-Reaper Concord enemies).
/// Every stamp is mirrored about the head's centre line inside a dark <see cref="MaterialSlot.Abyss"/> recess
/// or onto its mask faceplate so every ink pixel lands identically across Standard, Elite, Champion, and board sizes.
/// </summary>
public static partial class Faces
{
    /// <summary>
    /// Luminous electric-cyan insectoid predator eyes tucked inside a dark <see cref="MaterialSlot.Abyss"/> brow
    /// recess for <c>enemy_brood_spark</c> and <c>enemy_brood_matron</c>.
    /// </summary>
    public static FaceSet BroodInsectEyes(
        Vector3 at,
        string glow = "#3ce8ff",
        string core = "#e4fcff")
    {
        var ink = Stamp.Palette(('G', core), ('g', glow));
        Stamp small = Stamp.Mirrored(ink, 0, "GG.");
        Stamp near = Stamp.Mirrored(ink, 0, "gGG.");
        Stamp close = Stamp.Mirrored(ink, 1, ",gGGg.", ",GGGG.", ",,,,,,");
        return new FaceSet([new FaceMark(at, Vector3.UnitZ, near, Small: small, Close: close,
            Skin: MaterialSlot.Abyss, Reach: 0.16f)]);
    }

    /// <summary>
    /// Angled luminous electric-cyan compound eyes for <c>enemy_brood_mantis</c> on <see cref="MantisHead"/>.
    /// </summary>
    public static FaceSet BroodMantisEyes(
        Vector3 at,
        string glow = "#3ce8ff",
        string core = "#e4fcff")
    {
        var ink = Stamp.Palette(('G', core), ('g', glow));
        Stamp small = Stamp.Mirrored(ink, 1, "g....", ",gG..");
        Stamp near = Stamp.Mirrored(ink, 1, "gG...", ",gGG.");
        Stamp close = Stamp.Mirrored(ink, 1, "gG....", ",gGG..", ",,gG..");
        return new FaceSet([new FaceMark(at, Vector3.UnitZ, near, Small: small, Close: close,
            Skin: MaterialSlot.Abyss, Reach: 0.14f)]);
    }

    /// <summary>
    /// Sharp bio-electric cyan-violet insectoid visor eyes recessed in an <see cref="MaterialSlot.Abyss"/> face
    /// hollow for <c>enemy_brood_conduit</c> and <c>enemy_brood_overmind</c>.
    /// </summary>
    public static FaceSet BroodVisorEyes(
        Vector3 at,
        Vector3 normal,
        string glow = "#3ce8ff",
        string core = "#e4fcff")
    {
        var ink = Stamp.Palette(('G', core), ('g', glow));
        Stamp small = Stamp.Mirrored(ink, 0, "GG.");
        Stamp near = Stamp.Mirrored(ink, 0, "gGG.");
        Stamp close = Stamp.Mirrored(ink, 1, ",gGGg.", ",GGGG.", ",,,,,,");
        return new FaceSet([new FaceMark(at, normal, near, Small: small, Close: close,
            Skin: MaterialSlot.Abyss, Reach: 0.16f)]);
    }

    /// <summary>
    /// Harsh crimson-violet vertical void-slit stamped cleanly onto a silver <see cref="FacelessMask"/> for
    /// <c>enemy_null_zealot</c> and <c>enemy_null_inquisitor</c>.
    /// </summary>
    public static FaceSet NullMaskSlit(
        string glow = "#ff2e7a",
        string core = "#ffd6e8")
    {
        var ink = Stamp.Palette(('k', "#07050c"), ('G', core), ('g', glow));
        Stamp near = Stamp.Mirrored(ink, 2, "kg", "kG", "kG", "kG", "kg");
        Stamp small = Stamp.Mirrored(ink, 1, "kg", "kG", "kg");
        return new FaceSet([new FaceMark(FacelessMask.SlitPoint, Vector3.UnitZ, near, Small: small,
            Skin: MaterialSlot.Plate, Reach: 0.09f)]);
    }

    /// <summary>
    /// Piercing crimson-violet visor eyes burning inside a dark <see cref="DeepCowl"/> hollow for
    /// <c>enemy_null_siphon</c> and <c>enemy_null_reaver</c>.
    /// </summary>
    public static FaceSet NullCowlEyes(
        string glow = "#ff2e7a",
        string core = "#ffd6e8")
    {
        var ink = Stamp.Palette(('G', core), ('g', glow));
        const float y = 1.675f;
        Stamp near = Stamp.Mirrored(ink, 0, "gG..");
        Stamp small = Stamp.Mirrored(ink, 0, "G..");
        return new FaceSet([new FaceMark(new Vector3(0f, y, DeepCowl.EyeDepth(0f, y)), Vector3.UnitZ, near,
            Small: small, Skin: MaterialSlot.Abyss, Reach: 0.11f)]);
    }
}
