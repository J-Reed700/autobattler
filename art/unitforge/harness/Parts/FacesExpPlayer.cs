using System.Numerics;
using PixelForge.Sdf;

/// <summary>
/// Face sets for the 12 expansion player units across Aegis, Ossuary, Chrono, Forge, Eclipse, and Kinetic.
/// Every stamp is mirrored about the head's centre line inside a dark <see cref="MaterialSlot.Abyss"/> visor or
/// cowl hollow so all ink pixels land identically across Standard, Elite, Champion, and 96-px board tokens.
/// </summary>
public static partial class Faces
{
    /// <summary>
    /// Twin narrow glowing eyes separated by a dark bridge inside a closed helm's dark visor recess.
    /// Lands 100% of its ink pixels across every tier and at 96-px board size.
    /// </summary>
    public static FaceSet ExpVisorEyes(
        Vector3 at,
        string glow,
        string core,
        MaterialSlot skin = MaterialSlot.Abyss,
        float reach = 0.14f)
    {
        var ink = Stamp.Palette(('g', glow), ('G', core));
        Stamp small = Stamp.Mirrored(ink, 0, "G.");
        Stamp near = Stamp.Mirrored(ink, 0, "gG.");
        Stamp close = Stamp.Mirrored(ink, 0, "gGG.");
        return new FaceSet([new FaceMark(at, Vector3.UnitZ, near, Small: small, Close: close,
            Skin: skin, Reach: reach)]);
    }

    /// <summary>
    /// A crisp burning visor line inside a dark <see cref="MaterialSlot.Abyss"/> slit for straight-on heavy helms.
    /// Uniform pixel count on every tier so the visor never grows or breaks into dots.
    /// </summary>
    public static FaceSet ExpVisorBar(
        Vector3 at,
        string glow,
        string core,
        MaterialSlot skin = MaterialSlot.Abyss,
        float reach = 0.14f)
    {
        var ink = Stamp.Palette(('g', glow), ('G', core));
        Stamp small = Stamp.Mirrored(ink, 0, "gG");
        Stamp near = Stamp.Mirrored(ink, 0, "gGG");
        Stamp close = Stamp.Mirrored(ink, 0, "gGGG");
        return new FaceSet([new FaceMark(at, Vector3.UnitZ, near, Small: small, Close: close,
            Skin: skin, Reach: reach)]);
    }

    /// <summary>
    /// Twin glowing eyes burning inside a dark <see cref="MaterialSlot.Abyss"/> hood or cowl hollow.
    /// </summary>
    public static FaceSet ExpCowlEyes(
        Vector3 at,
        string glow,
        string core,
        float reach = 0.14f)
    {
        var ink = Stamp.Palette(('k', "#080c10"), ('g', glow), ('G', core));
        Stamp small = Stamp.Mirrored(ink, 0, "G.");
        Stamp near = Stamp.Mirrored(ink, 0, "kGg.", "kkk.");
        Stamp close = Stamp.Mirrored(ink, 0, "kgGGk.", "kkkkk.");
        return new FaceSet([new FaceMark(at, Vector3.UnitZ, near, Small: small, Close: close,
            Skin: MaterialSlot.Abyss, Reach: reach)]);
    }
}
