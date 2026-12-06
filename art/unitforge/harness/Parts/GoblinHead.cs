using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A round bald head with a long hooked nose and big swept ears, on a thick neck. One smooth surface runs from chin
/// to crown, so no seams draw ink lines across the face. Pin <see cref="Faces.Goblin"/> to the same seat.
/// </summary>
public sealed record GoblinHead : IPart
{
    public Seat Seat { get; init; } = Seat.On("head");

    public MaterialSlot Skin { get; init; } = MaterialSlot.Skin;

    /// <summary>The inside of the ears.</summary>
    public MaterialSlot Inner { get; init; } = MaterialSlot.Hide;

    public void Attach(UnitBuild u)
    {
        Vector3[] spine =
        [
            new(0, 1.574f, 0.092f), new(0, 1.592f, 0.082f), new(0, 1.620f, 0.054f),
            new(0, 1.655f, 0.026f), new(0, 1.69f, 0.008f), new(0, 1.722f, -0.004f),
            new(0, 1.75f, -0.012f), new(0, 1.768f, -0.016f),
        ];
        Seat.Rigid(u, Shape.Sweep(Skin, spine,
            [0.036f, 0.060f, 0.072f, 0.078f, 0.08f, 0.076f, 0.058f, 0.02f],
            [0.026f, 0.048f, 0.062f, 0.07f, 0.076f, 0.074f, 0.058f, 0.02f], 16, Vector3.UnitZ), Id);
        // Subtle under-jaw collar shadow separates the goblin's chin cleanly from his hunched chest.
        u.Rigid("neck", Cyl(Inner, 0.058f, 0.046f, 12), At(0f, 1.552f, 0.018f));
        Vector3[] nose =
        [
            new(0, 1.682f, 0.074f), new(0, 1.668f, 0.1f),
            new(0, 1.655f, 0.122f), new(0, 1.645f, 0.134f),
        ];
        Seat.Rigid(u, Tube(Skin, nose, [0.019f, 0.015f, 0.009f, 0.003f], 7), Id);
        Shape ear = Slab(Skin, 0.016f, 0.006f, V(0, -0.032f), V(0.08f, -0.024f),
            V(0.19f, 0.032f), V(0.09f, 0.038f), V(0, 0.032f));
        Shape inner = Slab(Inner, 0.008f, 0.002f, V(0.012f, -0.016f), V(0.078f, -0.012f),
            V(0.155f, 0.026f), V(0.082f, 0.024f), V(0.012f, 0.018f));
        Seat.Pair(u, ear.Moved(Rot(-6, 30, 18)), At(0.066f, 1.694f, -0.016f));
        Seat.Pair(u, inner.Moved(At(0, 0, 0.009f) * Rot(-6, 30, 18)), At(0.066f, 1.694f, -0.016f));
        Seat.Rigid(u, Tube(Skin, [new(0, 1.56f, -0.03f), new(0, 1.62f, -0.02f)], 0.045f, 8), Id);
    }
}
