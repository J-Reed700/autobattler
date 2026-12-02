using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// An old man's head: one smooth face from chin to crown with a hawk nose and a long beard. Pin <see cref="Faces.Sage"/> to
/// the same seat, and cover the crown with a <see cref="Hood"/>.
/// </summary>
public sealed record SageHead : IPart
{
    public Seat Seat { get; init; } = Seat.On("head");

    public MaterialSlot Skin { get; init; } = MaterialSlot.Skin;

    public MaterialSlot Beard { get; init; } = MaterialSlot.Hair;

    public void Attach(UnitBuild u)
    {
        Vector3[] spine = [new(0, 1.6f, 0.05f), new(0, 1.625f, 0.044f), new(0, 1.66f, 0.03f), new(0, 1.7f, 0.016f), new(0, 1.745f, 0.002f), new(0, 1.785f, -0.008f), new(0, 1.808f, -0.012f)];
        Seat.Rigid(u, Shape.Sweep(Skin, spine, [0.028f, 0.048f, 0.06f, 0.066f, 0.066f, 0.05f, 0.014f], [0.024f, 0.042f, 0.058f, 0.068f, 0.07f, 0.056f, 0.016f], 16, Vector3.UnitZ), Id);
        Seat.Rigid(u, Tube(Skin, [new(0, 1.712f, 0.07f), new(0, 1.69f, 0.088f), new(0, 1.675f, 0.092f)], [0.011f, 0.013f, 0.007f], 6), Id);
        Vector3[] beard = [new(0, 1.645f, 0.062f), new(0, 1.6f, 0.08f), new(0, 1.54f, 0.096f), new(0, 1.48f, 0.104f), new(0, 1.43f, 0.1f)];
        Seat.Rigid(u, Shape.Sweep(Beard, beard, [0.064f, 0.062f, 0.048f, 0.03f, 0.008f], [0.028f, 0.034f, 0.03f, 0.02f, 0.006f], 10, Vector3.UnitZ), Id);
    }
}
