using PixelForge.Sdf;

/// <summary>
/// What one face mark draws: its pixels seen square-on (<see cref="Near"/>) and turned away (<see cref="Far"/>) at token
/// size, at board size (<see cref="Small"/>, or nothing), and close up (<see cref="Close"/>, else <see cref="Near"/>); and
/// the head's <see cref="Skin"/>, the only surface the stamp shades and whose crease lines are smoothed away under it; and
/// the head's <see cref="Hair"/>, which its inks may cover besides the skin, for a moustache or a mouth parted in a beard.
/// A pixel is drawn only on a surface within <see cref="Reach"/> design metres of the mark's depth: for a whole face, back
/// to the edges of its cheeks, never as far as a raised hand.
/// </summary>
public sealed record Feature(Stamp Near, Stamp Far, Stamp? Small = null, Stamp? Close = null, MaterialSlot? Skin = null, float Reach = 0.035f, MaterialSlot? Hair = null)
{
    /// <summary>
    /// Below this many pixels per design metre the unit is at board or in-game token size, where a head is too narrow for
    /// the token-size face's whites and brows. Board tokens run from about 28 to 50, so a unit near the line can draw these
    /// pixels on one tier and the token-size face on the next: both must read at the line.
    /// </summary>
    private const float Board = 46f;

    /// <summary>From this many pixels per design metre a face is drawn close up.</summary>
    private const float Closeup = 90f;

    /// <summary>A mark turned further than this from the camera switches to its foreshortened pixels.</summary>
    private const float SquareOn = 0.82f;

    /// <summary>The pixels drawn at <paramref name="pixelsPerMetre"/> for a mark facing the camera by <paramref name="facing"/> (a cosine).</summary>
    public Stamp? Pick(float pixelsPerMetre, float facing) =>
        pixelsPerMetre < Board ? Small : pixelsPerMetre >= Closeup && Close is not null ? Close : facing > SquareOn ? Near : Far;

    /// <summary>The mirror image, for the far side of a pair.</summary>
    public Feature Flipped() => new(Near.Flipped(), Far.Flipped(), Small?.Flipped(), Close?.Flipped(), Skin, Reach, Hair);
}
