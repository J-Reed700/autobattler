using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A domed pauldron on each shoulder (<see cref="DomePauldrons"/>) with a spike thrusting up and out from its crown. Not
/// a flat plate: the house camera looks on a plate lying along the shoulder almost edge-on, and at token size it reads
/// as a stick with a spike on its end.
/// </summary>
public sealed record SpikedPauldrons : IPart
{
    public Seat Seat { get; init; } = Seat.On("upper_arm.L");

    public MaterialSlot Plate { get; init; } = MaterialSlot.Armor;

    /// <summary>The spikes.</summary>
    public MaterialSlot Fittings { get; init; } = MaterialSlot.Gunmetal;

    public void Attach(UnitBuild u)
    {
        new DomePauldrons { Seat = Seat, Plate = Plate }.Attach(u);
        Seat.Pair(u, Spike(Fittings, 0.02f, 0.09f, 5).Moved(Rot(0, 0, -40)), At(0.24f, 1.53f, -0.05f));
    }
}
