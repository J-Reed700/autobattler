using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A bevelled white faceplate mask seated inside a hood's dark hollow, with a dark horizontal visor recess across
/// the eye line and a scorched gunmetal lower chin guard. Pair with <see cref="Faces.Conductor"/>.
/// </summary>
public sealed record ConductorMask : IPart
{
    public Seat Seat { get; init; } = Seat.On("head");

    public MaterialSlot Plate { get; init; } = MaterialSlot.Plate;

    public MaterialSlot Recess { get; init; } = MaterialSlot.Abyss;

    public MaterialSlot Scorch { get; init; } = MaterialSlot.Gunmetal;

    public void Attach(UnitBuild u)
    {
        Seat.Rigid(u, Box(Plate, 0.122f, 0.155f, 0.056f, 0.012f), At(0f, 1.662f, 0.072f));
        Seat.Rigid(u, Box(Scorch, 0.112f, 0.044f, 0.058f, 0.008f), At(0f, 1.592f, 0.074f));
        Seat.Rigid(u, Box(Recess, 0.126f, 0.058f, 0.024f, 0.004f), At(0f, 1.694f, 0.098f));
    }
}
