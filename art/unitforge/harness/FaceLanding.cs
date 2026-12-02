/// <summary>
/// One face mark as a render draws it: the pixel box its stamp is laid on, how many ink pixels the stamp holds, and the
/// render pixels of those that do not land. A dropped pixel is a feature hidden by a brim or hood, fallen off the head,
/// or lost with its twin across the face's centre.
/// </summary>
public sealed record FaceLanding(int X, int Y, int Width, int Height, int Inks, IReadOnlyList<(int X, int Y)> Dropped)
{
    /// <summary>How many of the stamp's ink pixels land.</summary>
    public int Landed => Inks - Dropped.Count;
}
