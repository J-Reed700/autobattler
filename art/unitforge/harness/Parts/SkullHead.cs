using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A bare skull: a round cranium over a wide cheekbone band, a narrower jaw, and a dark gap between the teeth. Pin
/// <see cref="Faces.Skull"/> to the same seat for the sockets, nose hole and teeth.
/// </summary>
public sealed record SkullHead : IPart
{
    public Seat Seat { get; init; } = Seat.On("head");

    public MaterialSlot Material { get; init; } = MaterialSlot.Bone;

    /// <summary>The dark gap between the upper and lower teeth.</summary>
    public MaterialSlot Gap { get; init; } = MaterialSlot.Abyss;

    public void Attach(UnitBuild u)
    {
        Seat.Rigid(u, Ball(Material, 0.09f, 0.066f, 0.092f, 14, 8), At(0, 1.72f, -0.02f));
        Seat.Rigid(u, Box(Material, 0.144f, 0.07f, 0.07f, 0.022f), At(0, 1.674f, 0.04f));
        Seat.Pair(u, Box(Material, 0.036f, 0.03f, 0.07f, 0.01f), At(0.064f, 1.652f, 0.026f));
        Seat.Rigid(u, Box(Material, 0.092f, 0.034f, 0.06f, 0.012f), At(0, 1.622f, 0.048f));
        Seat.Rigid(u, Box(Gap, 0.082f, 0.02f, 0.05f, 0.006f), At(0, 1.598f, 0.05f));
        Vector3[] jaw =
        [
            new(-0.070f, 1.67f, -0.01f), new(-0.064f, 1.6f, 0.014f), new(-0.040f, 1.562f, 0.06f),
            new(0, 1.552f, 0.076f), new(0.040f, 1.562f, 0.06f), new(0.064f, 1.6f, 0.014f),
            new(0.070f, 1.67f, -0.01f),
        ];
        Seat.Rigid(u, Tube(Material, jaw, 0.017f, 6), Id);
        Seat.Rigid(u, Box(Material, 0.082f, 0.02f, 0.05f, 0.006f), At(0, 1.578f, 0.05f));
    }
}
