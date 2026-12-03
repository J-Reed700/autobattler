using System.Numerics;
using PixelForge.Sdf;

/// <summary>
/// The Mech-n1 batch's face sets: crisp symmetric visor slits and glowing furnace/sensor grilles inside dark recesses,
/// anchored on the midline with <see cref="Stamp.Mirrored"/> so all three tiers draw identical eye pixels.
/// </summary>
public static partial class Faces
{
    /// <summary>
    /// For mech cockpit domes and recessed sensor visors: a crisp horizontal glowing visor slit centred in a dark
    /// recess, with a subtle central dark divider at larger sizes so it reads as a twin-sensor visor rather than a
    /// blob.
    /// </summary>
    public static FaceSet MechVisor(
        Vector3 at,
        string glow = "#5ff2ff",
        string core = "#e6fcff",
        MaterialSlot? skin = MaterialSlot.Abyss,
        bool divided = false)
    {
        var ink = Stamp.Palette(('k', "#080c14"), ('g', glow), ('G', core));
        Stamp near = divided
            ? Stamp.Mirrored(ink, 0, "gGGk")
            : Stamp.Mirrored(ink, 0, "gGGG");
        Stamp small = divided
            ? Stamp.Mirrored(ink, 0, "gGk")
            : Stamp.Mirrored(ink, 0, "gGG");
        return new FaceSet([new FaceMark(at, Vector3.UnitZ, near, Small: small, Skin: skin, Reach: 0.14f)]);
    }

    /// <summary>
    /// For a radiator grille head: glowing furnace slits burning behind vertical dark iron grille bars, symmetric about
    /// the face midline so it never reads as goofy dots.
    /// </summary>
    public static FaceSet RadiatorSlit(
        Vector3 at,
        string glow = "#ff8a2a",
        string core = "#ffe2a8",
        MaterialSlot? skin = MaterialSlot.Abyss)
    {
        var ink = Stamp.Palette(('k', "#0d090a"), ('g', glow), ('G', core));
        Stamp near = Stamp.Mirrored(ink, 0, "kGGkG");
        Stamp small = Stamp.Mirrored(ink, 0, "kGkG");
        return new FaceSet([new FaceMark(at, Vector3.UnitZ, near, Small: small, Skin: skin, Reach: 0.14f)]);
    }

    /// <summary>
    /// For a closed <see cref="Greathelm"/> on the Forge Colossus Construct: a warm orange-gold glowing visor bar
    /// aligned cleanly to <see cref="Greathelm"/>'s visor centre line (<c>y = 1.715f</c>) so the helm centre mark
    /// and visor stamp align identically across every tier.
    /// </summary>
    public static FaceSet ColossusVisor(string glow = "#ff7a1a", string core = "#ffe0a0")
    {
        var ink = Stamp.Palette(('g', glow), ('G', core));
        Stamp near = Stamp.Mirrored(ink, 0, "gGGG");
        Stamp small = Stamp.Mirrored(ink, 0, "gGG");
        return new FaceSet([
            new FaceMark(new Vector3(0f, 1.715f, 0.132f), Vector3.UnitZ, near, Small: small,
                Skin: MaterialSlot.Abyss, Reach: 0.14f),
        ]);
    }
}
