using System.Numerics;
using PixelForge.Sdf;

/// <summary>
/// The Kinetic batch's face set: crisp glowing visor slits for closed helmets, anchored on the head's centre line with
/// a <see cref="Stamp.Mirrored"/> stamp so both eyes match on every tier and the render frames cleanly on the midline.
/// </summary>
public static partial class Faces
{
    /// <summary>
    /// For <see cref="GearCrestHelm"/>: two crisp horizontal visor lines burning in the dark visor recess, parted by a
    /// dark bridge on the midline so they never fuse into a single glowing bar. Stamped so every tier draws the exact
    /// same eye pixels.
    /// </summary>
    public static FaceSet PilotVisor(string glow = "#ff6a3a", string core = "#fff2e6")
    {
        var ink = Stamp.Palette(('k', "#0a0810"), ('G', core), ('g', glow));
        Vector3 slit = GearCrestHelm.Slit + new Vector3(0, 0, -0.008f);
        Stamp near = Stamp.Mirrored(ink, 1, "kkkk.", "gGGk.", "kkkk.");
        Stamp small = Stamp.Mirrored(ink, 0, "kGGk");
        return new FaceSet([new(slit, Vector3.UnitZ, near, Small: small, Reach: 0.1f)]);
    }
}
