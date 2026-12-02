using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A sculpted angular mantis predator head with angled almond compound eye pods integrated into the upper cranium
/// corners (for <see cref="Faces.Mantis"/>), pointed mandibles, and narrow swept-back antennae. Supports
/// <see cref="BrowCrest"/> for swept-back chitin brow plates on elite tiers and <see cref="PredatorCrown"/> for a
/// jagged triple-horned predator crown on champion tiers.
/// </summary>
public sealed record MantisHead : IPart
{
    public Seat Seat { get; init; } = Seat.On("head");

    public MaterialSlot Shell { get; init; } = MaterialSlot.Plate;

    public MaterialSlot Crest { get; init; } = MaterialSlot.Armor;

    public MaterialSlot Stalk { get; init; } = MaterialSlot.Hide;

    public MaterialSlot EyeSocket { get; init; } = MaterialSlot.Abyss;

    public MaterialSlot Mandible { get; init; } = MaterialSlot.Bone;

    public MaterialSlot Antenna { get; init; } = MaterialSlot.Trim;

    /// <summary>Adds swept-back chitin brow crests over the eyes (elite upgrade).</summary>
    public bool BrowCrest { get; init; }

    /// <summary>Adds a jagged triple-horned predator crown rising above the brow (champion upgrade).</summary>
    public bool PredatorCrown { get; init; }

    /// <summary>Bind-space point where the head is centred on the rig's head bone.</summary>
    public Vector3 Centre { get; init; } = new(0f, 0.56f, 0.85f);

    public void Attach(UnitBuild u)
    {
        Matrix4x4 frame = ViewerFrame.On(u, Seat.Bone, Vector3.Transform(Centre, Seat.Move));
        Vector2[] cranium =
        [
            V(-0.145f, 0.088f), V(-0.050f, 0.115f), V(0.050f, 0.115f), V(0.145f, 0.088f),
            V(0.095f, -0.025f), V(0.036f, -0.105f), V(-0.036f, -0.105f), V(-0.095f, -0.025f),
        ];
        u.Rigid(Seat.Bone, Slab(Shell, 0.135f, 0.024f, cranium), frame);
        u.Rigid(Seat.Bone, Ball(Stalk, 0.068f, 0.075f, 0.075f, 10, 6), At(0f, 0.01f, -0.035f) * frame);
        foreach (float side in new[] { -1f, 1f })
        {
            u.Rigid(Seat.Bone, Ball(EyeSocket, 0.074f, 0.048f, 0.060f, 10, 6).Moved(Rot(0f, 0f, -side * 20f)),
                At(side * 0.078f, 0.064f, 0.072f) * frame);
            Vector3[] feeler =
            [
                new(side * 0.038f, 0.108f, 0.02f),
                new(side * 0.065f, 0.175f, -0.08f),
                new(side * 0.095f, 0.220f, -0.18f),
            ];
            u.Rigid(Seat.Bone, Tube(Antenna, feeler, [0.016f, 0.012f, 0.006f], 6), frame);
            u.Rigid(Seat.Bone, Spike(Mandible, 0.017f, 0.056f, 4).Moved(Rot(168f, 0f, -side * 16f)),
                At(side * 0.034f, -0.092f, 0.062f) * frame);
            if (BrowCrest) AttachBrowCrest(u, frame, side);
        }
        if (PredatorCrown) AttachPredatorCrown(u, frame);
    }

    private void AttachBrowCrest(UnitBuild u, Matrix4x4 frame, float side)
    {
        Vector3[] brow =
        [
            new(side * 0.025f, 0.105f, 0.05f),
            new(side * 0.110f, 0.138f, 0.02f),
            new(side * 0.185f, 0.162f, -0.05f),
        ];
        u.Rigid(Seat.Bone, Tube(Crest, brow, [0.022f, 0.020f, 0.008f], 6), frame);
    }

    private void AttachPredatorCrown(UnitBuild u, Matrix4x4 frame)
    {
        u.Rigid(Seat.Bone, Spike(Mandible, 0.030f, 0.23f, 5).Moved(Rot(-14f)),
            At(0f, 0.110f, 0.01f) * frame);
        foreach (float side in new[] { -1f, 1f })
        {
            Vector3[] horn = new Curve(
                new(side * 0.065f, 0.115f, 0.01f),
                new(side * 0.145f, 0.220f, -0.02f),
                new(side * 0.215f, 0.340f, -0.05f),
                new(side * 0.175f, 0.440f, -0.04f)).Path(7);
            u.Rigid(Seat.Bone, Tube(Mandible, horn, [0.028f, 0.024f, 0.019f, 0.015f, 0.011f, 0.007f, 0.003f], 6),
                frame);
        }
    }
}
