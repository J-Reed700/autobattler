using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A squared bucket helm: a rounded box shell over the whole head, a dark eye slit straight across under a gilt brow
/// band, and a raised gilt keel down the face's centre line from the brow band to the chin, parting the slit into two
/// eye openings. The face below the slit is plain metal: a grille or any dark opening there reads as a mouth, and a
/// closed helm shows eyes and nothing else. The crown is left smooth: a crest or knob on top would touch anything
/// carried above the head. A dark <see cref="Hem"/> can mark its lower edge. Covers the whole head; pin <see
/// cref="Faces.Keel"/> to the same seat for the eyes glowing in the slit.
/// </summary>
public sealed record KeelHelm : IPart
{
    /// <summary>The eye slit's centre on the face, in the head's bind space.</summary>
    public static readonly Vector3 Eyes = new(0, 1.7f, 0.133f);

    private static readonly Vector3 Centre = new(0, 1.7f, 0.004f), Size = new(0.24f, 0.31f, 0.25f);

    public Seat Seat { get; init; } = Seat.On("head");

    public MaterialSlot Metal { get; init; } = MaterialSlot.Armor;

    /// <summary>The brow band and the keel.</summary>
    public MaterialSlot Gilt { get; init; } = MaterialSlot.Trim;

    /// <summary>The dark behind the eye slit.</summary>
    public MaterialSlot Opening { get; init; } = MaterialSlot.Abyss;

    /// <summary>
    /// A dark gorget line round the helm's lower edge, so the helm reads apart from the breastplate; none leaves the
    /// edge bare.
    /// </summary>
    public MaterialSlot? Hem { get; init; }

    public void Attach(UnitBuild u)
    {
        if (Hem is { } hem) Seat.Rigid(u, Box(hem, Size.X + 0.012f, 0.018f, Size.Z + 0.036f, 0.008f), At(0,
            Centre.Y - (Size.Y / 2f) + 0.004f, Centre.Z + 0.008f));
        Seat.Rigid(u, Box(Metal, Size.X, Size.Y, Size.Z, 0.07f), At(Centre));
        float front = Centre.Z + (Size.Z / 2f);
        Seat.Rigid(u, Box(Opening, 0.19f, 0.032f, 0.02f, 0.006f), At(0, Eyes.Y, front - 0.006f));
        Seat.Rigid(u, Box(Gilt, Size.X + 0.012f, 0.026f, 0.03f, 0.008f), At(0, 1.732f, front - 0.008f));
        Seat.Rigid(u, Box(Gilt, 0.026f, 0.17f, 0.024f, 0.006f), At(0, 1.652f, front - 0.002f));
    }
}
