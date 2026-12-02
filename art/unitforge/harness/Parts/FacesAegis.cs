using System.Numerics;
using PixelForge.Sdf;

/// <summary>The Aegis-n2 batch's face sets: crisp glowing eyes and visors inside cowls, masks and helms.</summary>
public static partial class Faces
{
    /// <summary>
    /// For <see cref="DeepCowl"/> over a <see cref="RebreatherMask"/>: two crisp cyan eyes burning inside the dark
    /// hollow above the respirator, symmetric about the face centre line.
    /// </summary>
    public static FaceSet Siphon(string glow = "#5ff2ff", string core = "#e6fcff")
    {
        var ink = Stamp.Palette(('k', "#080c14"), ('g', glow), ('G', core));
        const float y = 1.698f;
        Stamp near = Stamp.Mirrored(ink, 0, "kGg.", "kkk.");
        Stamp small = Stamp.Mirrored(ink, 0, "G.");
        return new FaceSet([new(new Vector3(0f, y, DeepCowl.EyeDepth(0f, y)), Vector3.UnitZ, near, Small: small,
            Skin: MaterialSlot.Abyss, Reach: 0.1f)]);
    }

    /// <summary>
    /// For <see cref="ConductorMask"/>: two crisp glowing cyan eye slits inside the dark visor recess across the
    /// white faceplate, symmetric about the face centre line.
    /// </summary>
    public static FaceSet Conductor(string glow = "#5ff2ff", string core = "#e6fcff")
    {
        var ink = Stamp.Palette(('g', glow), ('G', core));
        Stamp near = Stamp.Mirrored(ink, 0, "Gg.");
        Stamp small = Stamp.Mirrored(ink, 0, "G.");
        return new FaceSet([new(new Vector3(0f, 1.694f, 0.111f), Vector3.UnitZ, near, Small: small,
            Skin: MaterialSlot.Abyss, Reach: 0.08f)]);
    }

    /// <summary>
    /// For a closed <see cref="Greathelm"/> with <see cref="Greathelm.Slit"/> set to <see cref="MaterialSlot.Abyss"/>:
    /// a crisp, uniform white-cyan visor line stamped on every tier so the visor never grows or breaks into dots.
    /// </summary>
    public static FaceSet VisorLine(float height = 1.714f, string glow = "#5ff2ff", string core = "#e6fcff")
    {
        var ink = Stamp.Palette(('g', glow), ('G', core));
        Stamp near = Stamp.Mirrored(ink, 0, "gGG");
        Stamp small = Stamp.Mirrored(ink, 0, "gG");
        return new FaceSet([new(new Vector3(0f, height, 0.132f), Vector3.UnitZ, near, Small: small,
            Skin: MaterialSlot.Abyss, Reach: 0.12f)]);
    }
}
