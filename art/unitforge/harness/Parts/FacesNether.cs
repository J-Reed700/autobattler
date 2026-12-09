using System.Numerics;
using PixelForge.Sdf;

/// <summary>
/// Face sets for the Act 5 Void Dimension Nether Beings: fierce magenta V-slit eyes, the massive Lovecraftian
/// vertical-slit Eldritch Gaze iris, Chasm Hound predator eyes, Void Herald eldritch mask eyes, and Monolith Husk
/// geometric crystal optics. Every mark lands 100% identically across Standard, Elite, Champion, and board sizes.
/// </summary>
public static partial class Faces
{
    /// <summary>
    /// Fierce slanted glowing magenta V-slit eyes recessed inside a dark <see cref="MaterialSlot.Abyss"/> shadow
    /// hollow for <c>nether_void_stalker</c>, <c>nether_rift_acolyte</c>, and <c>nether_abyssal_hulker</c>.
    /// </summary>
    public static FaceSet NetherSlitEyes(
        Vector3 at,
        Vector3 normal,
        string glow = "#ff2e93",
        string core = "#ffe2f6")
    {
        var ink = Stamp.Palette(('G', core), ('g', glow));
        Stamp small = Stamp.Mirrored(ink, 0,
            "gG.",
            ".G.");
        Stamp near = Stamp.Mirrored(ink, 1,
            "ggG.",
            ".gG.");
        Stamp close = Stamp.Mirrored(ink, 1,
            "ggG..",
            ".gGG.",
            "..gg.");
        return new FaceSet([new FaceMark(at, normal, near, Small: small, Close: close,
            Skin: MaterialSlot.Abyss, Reach: 0.20f)]);
    }

    /// <summary>
    /// Massive glaring Lovecraftian magenta-amethyst iris with a razor vertical pitch-black slit pupil and haunting
    /// cyan highlight, filling the fierce almond sclera of <c>nether_eye_watcher</c>.
    /// </summary>
    public static FaceSet NetherEldritchEye(Vector3 at, Vector3 normal)
    {
        var ink = Stamp.Palette(
            ('k', "#07040d"), ('v', "#5a1e96"), ('m', "#ff2e93"), ('G', "#ffe6f8"), ('c', "#4ef2ff"));
        Stamp small = Stamp.Mirrored(ink, 4,
            "...kkvv", "..vmmmv", ".vmGGmk", "vmmGGmk", "vmmmmmk", "vmmccmk", ".vmmmmk", "..vmmmv", "...kkvv");
        Stamp near = Stamp.Mirrored(ink, 5,
            "....kkvvv", "..kvmmmmv", ".vmmmGGmk", ".vmmGGGmk", "vmmmGGmmk", "vmmmmmmmk",
            "vmmmmmmmk", "vmmmccmmk", ".vmmmmmmk", "..vmmmmmv", "....kkvvv");
        Stamp close = Stamp.Mirrored(ink, 6,
            ".....kkvvvv", "...kvmmmmmv", "..vmmmmGGmk", ".vmmmGGGGmk", ".vmmGGGGmmk", "vmmmmGGmmmk",
            "vmmmmmmmmmk", "vmmmmmmmmmk", "vmmmmccmmmk", ".vmmmmmmmmk", "..vmmmmmmmk", "...kvmmmmmv", ".....kkvvvv");
        return new FaceSet([new FaceMark(at, normal, near, Small: small, Close: close,
            Skin: MaterialSlot.Bone, Reach: 0.30f)]);
    }

    /// <summary>
    /// Piercing glowing magenta predator eyes paired on either side of the armored brow ridge of
    /// <c>nether_maw_hound</c> on <see cref="BeastRig"/>.
    /// </summary>
    public static FaceSet NetherMawHoundEyes(
        string glow = "#ff2e93",
        string core = "#ffe2f6")
    {
        var ink = Stamp.Palette(('k', "#0a0612"), ('g', glow), ('G', core));
        return new FaceSet(
        [
            new(new Vector3(0.064f, 1.032f, 0.728f), new Vector3(0.68f, 0.14f, 0.72f),
                Stamp.Of(ink, "kkk", "gGk"),
                Stamp.Of(ink, "kk", "Gk"),
                Stamp.Of(ink, "G"),
                Paired: true, Reach: 0.14f),
        ]);
    }

    /// <summary>
    /// Blazing cyan-magenta geometric vertical rune-optic slit recessed into the obsidian prism face of
    /// <c>nether_shard_sentinel</c>.
    /// </summary>
    public static FaceSet NetherSentinelOptic(Vector3 at, Vector3 normal)
    {
        var ink = Stamp.Palette(('c', "#4ef2ff"), ('m', "#ff2e93"), ('G', "#e8ffff"));
        Stamp small = Stamp.Mirrored(ink, 1,
            ".m",
            "cG",
            ".m");
        Stamp near = Stamp.Mirrored(ink, 2,
            "..m",
            ".cG",
            "mcG",
            ".cG",
            "..m");
        Stamp close = Stamp.Mirrored(ink, 3,
            "...m",
            "..cG",
            ".mcG",
            "mmcG",
            ".mcG",
            "..cG",
            "...m");
        return new FaceSet([new FaceMark(at, normal, near, Small: small, Close: close,
            Skin: MaterialSlot.Abyss, Reach: 0.20f)]);
    }
}
