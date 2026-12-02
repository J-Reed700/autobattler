using System.Numerics;
using PixelForge.Sdf;

/// <summary>
/// The Swarms batch's face sets: crisp glowing optic slits and spotlight lenses anchored so every pixel lands on all
/// tiers and at board size.
/// </summary>
public static partial class Faces
{
    /// <summary>
    /// For <see cref="ThrusterCarapace"/>: a crisp glowing orange-red optic visor slit across the front sensor recess.
    /// </summary>
    public static FaceSet DroneOptic(string glow = "#ff6a3a", string core = "#fff0dc")
    {
        var ink = Stamp.Palette(('k', "#0a0810"), ('G', core), ('g', glow));
        Vector3 at = new(0f, 0.295f, 0.815f);
        Stamp near = Stamp.Mirrored(ink, 0, "gGGk");
        Stamp small = Stamp.Mirrored(ink, 0, "gGG");
        return new FaceSet([new FaceMark(at, Vector3.UnitZ, near, Small: small, Skin: MaterialSlot.Abyss,
            Reach: 0.14f)]);
    }

    /// <summary>
    /// For <see cref="RotaryTurret"/>: a crisp glowing amber spotlight optic lens stamped into the dark lamp face.
    /// </summary>
    public static FaceSet TurretOptic(Vector3 at, Vector3 normal, string glow = "#ff8a2a", string core = "#fff2cc")
    {
        var ink = Stamp.Palette(('k', "#0a0810"), ('G', core), ('g', glow));
        Stamp near = Stamp.Mirrored(ink, 1, "kgg", "gGG", "kgg");
        Stamp small = Stamp.Mirrored(ink, 1, "gg", "GG", "gg");
        return new FaceSet([new FaceMark(at, normal, near, Small: small, Skin: MaterialSlot.Abyss, Reach: 0.14f)]);
    }
}
