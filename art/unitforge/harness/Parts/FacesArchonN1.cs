using System.Numerics;
using PixelForge.Sdf;

/// <summary>
/// Batch archon-n1 face sets: clean mirrored eyes on the Penumbra Stalker's ivory crescent mask.
/// </summary>
public static partial class Faces
{
    /// <summary>
    /// For <see cref="PantherHead"/>: crisp dark eye sockets with glowing violet-and-amber eyes stamped
    /// cleanly onto the ivory crescent faceplate (<see cref="MaterialSlot.Plate"/>), paired across the
    /// snout so both sides match cleanly without stray dots.
    /// </summary>
    public static FaceSet PantherMask(string glow = "#d47aff", string core = "#ffd866")
    {
        var ink = Stamp.Palette(('k', "#0c0a14"), ('g', glow), ('Y', core));
        return new FaceSet(
        [
            new FaceMark(
                new Vector3(0.062f, 1.032f, 0.735f),
                new Vector3(0.72f, 0.14f, 0.68f),
                Stamp.Of(ink, "kkk", "gYk"),
                Small: Stamp.Of(ink, "kk", "Yk"),
                Skin: MaterialSlot.Plate,
                Reach: 0.09f,
                Paired: true),
        ]);
    }
}
