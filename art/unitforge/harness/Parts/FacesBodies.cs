using System.Numerics;

/// <summary>The face sets for the non-humanoid body plans; so far the crawler's eye pits.</summary>
public static partial class Faces
{
    /// <summary>
    /// For <see cref="CrawlerHead"/>: two pits of spore-green light, each a lit core in a dark socket, set at
    /// <paramref name="eye"/> looking along <paramref name="normal"/> (the left one; the right mirrors it). At board size
    /// each is a 2x2 core of solid spore green in a ring of dark mauve, so the eyes never touch the pale shell or jaws and
    /// smear into them.
    /// </summary>
    public static FaceSet Skitterer(Vector3 eye, Vector3 normal)
    {
        var ink = Stamp.Palette(('k', "#0d0a0e"), ('G', "#e6ffc4"), ('g', "#9cff4a"), ('r', "#4f424e"));
        return new FaceSet([new(eye, normal, Stamp.Of(ink, ".kk.", "kGgk", ".kk."), Stamp.Of(ink, "kk", "Gk"), Stamp.Of(ink, ".rr.", "rggr", "rggr", ".rr."), Paired: true)]);
    }
}
