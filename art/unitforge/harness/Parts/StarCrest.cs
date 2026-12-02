using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A champion's crest: one four-point star standing upright on the crown of a head, mask or helm and facing forward, its
/// lower point sunk behind the brow so it rises out of the head rather than floating over it. One clean star reads at
/// board size, where a circlet of small stars round a mask read as a ragged gold scribble.
/// </summary>
public sealed record StarCrest : IPart
{
    public Seat Seat { get; init; } = Seat.On("head");

    /// <summary>The star's centre, in the seat's bind space.</summary>
    public required Vector3 Centre { get; init; }

    /// <summary>How far the star's points reach from its centre.</summary>
    public required float Radius { get; init; }

    public MaterialSlot Gold { get; init; } = MaterialSlot.Gold;

    public void Attach(UnitBuild u) => Seat.Rigid(u, Stars.FourPoint(Gold, Radius, Radius * 0.28f, 0.34f), At(Centre));
}
