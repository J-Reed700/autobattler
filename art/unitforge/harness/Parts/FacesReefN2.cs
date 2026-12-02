using System.Numerics;
using PixelForge.Sdf;

/// <summary>
/// Face sets for the reef-creatures-n2 Ossuary creatures: fierce bioluminescent lime eyes in dark armoured sockets.
/// </summary>
public static partial class Faces
{
    /// <summary>
    /// For <c>ossuary_brood_mother</c> (Reef Matriarch): fierce glowing lime slit-eyes recessed inside the dark
    /// armoured crab-queen brow socket under the spiky carapace rim.
    /// </summary>
    public static FaceSet ReefMatriarch(Vector3 at, string glow = "#9cff4a", string core = "#e6ffc4")
    {
        var ink = Stamp.Palette(('k', "#0a0810"), ('g', glow), ('G', core));
        Stamp near = Stamp.Mirrored(ink, 0, "gGG.");
        Stamp small = Stamp.Mirrored(ink, 0, "GG.");
        return new FaceSet([new FaceMark(at, new Vector3(0.18f, 0.05f, 0.98f), near, Small: small,
            Skin: MaterialSlot.Abyss, Reach: 0.16f)]);
    }
}
