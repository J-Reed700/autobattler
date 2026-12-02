using PixelForge.Sdf;
using static Kit;

/// <summary>A domed plate over each knee.</summary>
public sealed record KneePlates : IPart
{
    public Seat Seat { get; init; } = Seat.On("shin.L");

    public MaterialSlot Material { get; init; } = MaterialSlot.Armor;

    public void Attach(UnitBuild u) => Seat.Pair(u, Dome(Material, 0.058f, 0.032f, seg: 10).Moved(Rot(80)), At(0.089f, 0.52f, 0.05f));
}
