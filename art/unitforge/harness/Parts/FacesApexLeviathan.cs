using System.Numerics;
using PixelForge.Sdf;

/// <summary>
/// Face set for the Act 3 boss (<c>boss_apex_leviathan</c>): an eldritch cluster of glowing fiery-orange
/// Lovecraftian predator eyes burning inside the deep <see cref="MaterialSlot.Abyss"/> cephalopod brow hollow.
/// </summary>
public static partial class Faces
{
    /// <summary>
    /// For <c>boss_apex_leviathan</c>: a multi-eye Lovecraftian cluster — fierce fiery-orange (<c>#ff6a3a</c>)
    /// primary eyes surmounted by outer elder eyes inside a dark orbital recess.
    /// </summary>
    public static FaceSet LeviathanEldritchEyes(
        Vector3 at,
        Vector3 normal,
        string glow = "#ff6a3a",
        string core = "#ffe2a8")
    {
        var ink = Stamp.Palette(('k', "#0a060e"), ('g', glow), ('G', core));
        Stamp cluster = Stamp.Mirrored(ink, 1, ".gk.", "gGGk");
        return new FaceSet([
            new FaceMark(at, normal, cluster, Small: cluster, Skin: MaterialSlot.Abyss, Reach: 0.22f),
        ]);
    }
}
