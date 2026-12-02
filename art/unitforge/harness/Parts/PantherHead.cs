using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A sleek panther head on <see cref="BeastRig"/> crowned with a sculpted ivory crescent faceplate/mask
/// over its brow, cheekbones, and upper muzzle, pointed panther ears swept back, and sharp ivory fangs in a
/// dark open jaw. Pin <see cref="Faces.PantherMask"/> to the same seat for mirrored glowing eyes on the
/// mask.
/// </summary>
public sealed record PantherHead : IPart
{
    public Seat Seat { get; init; } = Seat.On("head");

    public string JawBone { get; init; } = "jaw";

    /// <summary>Opens or turns the jaw before applying the seat.</summary>
    public Matrix4x4 JawPose { get; init; } = Matrix4x4.Identity;

    /// <summary>Scales the mask's crescent brow horns for higher tiers.</summary>
    public float Crest { get; init; } = 1f;

    /// <summary>Optional tucked ear pitch in degrees (positive sweeps ears lower back).</summary>
    public float EarSweep { get; init; }

    public MaterialSlot Hide { get; init; } = MaterialSlot.Hide;

    /// <summary>The ivory/bone crescent faceplate mask.</summary>
    public MaterialSlot Mask { get; init; } = MaterialSlot.Plate;

    /// <summary>Fangs and teeth.</summary>
    public MaterialSlot Fang { get; init; } = MaterialSlot.Bone;

    /// <summary>Inner ears and tongue.</summary>
    public MaterialSlot Flesh { get; init; } = MaterialSlot.Cloth;

    public MaterialSlot Maw { get; init; } = MaterialSlot.Abyss;

    public void Attach(UnitBuild u)
    {
        Skull(u);
        CrescentFaceplate(u);
        Jaw(u);
    }

    private void Skull(UnitBuild u)
    {
        Seat.Rigid(u, Ball(Hide, 0.088f, 0.078f, 0.095f, 12, 7), At(0f, 1.015f, 0.635f));
        Vector3[] muzzle = [new(0f, 1.005f, 0.7f), new(0f, 0.99f, 0.78f), new(0f, 0.975f, 0.86f)];
        Seat.Rigid(u, Shape.Sweep(Hide, muzzle, [0.064f, 0.052f, 0.04f], [0.046f, 0.038f, 0.028f],
            10, Vector3.UnitY), Id);
        Seat.Rigid(u, Box(Maw, 0.072f, 0.012f, 0.16f, 0.004f), At(0f, 0.955f, 0.775f));
        Seat.Pair(u, Spike(Fang, 0.011f, 0.056f, 4).Moved(Rot(180f)), At(0.036f, 0.964f, 0.835f));
        Seat.Pair(u, Spike(Fang, 0.007f, 0.028f, 4).Moved(Rot(180f)), At(0.04f, 0.96f, 0.79f));
        Matrix4x4 ear = Rot(-16f - EarSweep, 22f, -26f - (EarSweep * 0.5f));
        Seat.Pair(u, Slab(Hide, 0.014f, 0.004f, V(-0.034f, 0f), V(0.034f, 0f), V(0.008f, 0.125f)).Moved(ear),
            At(0.076f, 1.06f, 0.595f));
        Seat.Pair(u, Slab(Flesh, 0.005f, 0.001f, V(-0.016f, 0.01f), V(0.016f, 0.01f), V(0.006f, 0.08f))
            .Moved(At(0f, 0f, 0.008f) * ear), At(0.076f, 1.06f, 0.595f));
    }

    private void CrescentFaceplate(UnitBuild u)
    {
        Vector3[] brow = [new(0f, 1.032f, 0.705f), new(0f, 1.012f, 0.79f), new(0f, 0.99f, 0.862f)];
        Seat.Rigid(u, Shape.Sweep(Mask, brow, [0.072f, 0.056f, 0.036f], [0.034f, 0.026f, 0.018f],
            10, Vector3.UnitY), Id);
        Seat.Rigid(u, Ball(Mask, 0.074f, 0.044f, 0.066f, 12, 6), At(0f, 1.05f, 0.675f));
        Seat.Pair(u, Ball(Mask, 0.04f, 0.034f, 0.052f, 10, 6), At(0.046f, 1.012f, 0.72f));
        float sweep = 0.07f * Crest;
        foreach (float side in new[] { -1f, 1f })
        {
            Vector3[] horn =
            [
                new(0.042f * side, 1.064f, 0.68f),
                new(0.076f * side, 1.084f, 0.625f - (sweep * 0.35f)),
                new(0.088f * side, 1.105f, 0.56f - sweep),
            ];
            Seat.Rigid(u, Tube(Mask, horn, [0.022f, 0.016f, 0.005f], 6), Id);
        }
    }

    private void Jaw(UnitBuild u)
    {
        Seat jaw = Seat.Beside(JawBone);
        Vector3[] line = [new(0f, 0.946f, 0.66f), new(0f, 0.935f, 0.75f), new(0f, 0.922f, 0.835f)];
        jaw.Rigid(u, Shape.Sweep(Hide, line, [0.054f, 0.044f, 0.028f], [0.024f, 0.02f, 0.014f],
            8, Vector3.UnitY), JawPose);
        jaw.Rigid(u, Box(Maw, 0.058f, 0.01f, 0.15f, 0.003f), At(0f, 0.953f, 0.765f) * JawPose);
        jaw.Rigid(u, Ball(Flesh, 0.024f, 0.009f, 0.058f, 8, 4), At(0f, 0.958f, 0.755f) * JawPose);
        jaw.Pair(u, Spike(Fang, 0.009f, 0.042f, 4), At(0.028f, 0.948f, 0.818f) * JawPose);
    }
}
