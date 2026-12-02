using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// Swept brow-wings mounted symmetrically on the temples of a closed helm: brass wing-ribs backed by white plate
/// feather vanes sweeping up and back clear of any halo above.
/// </summary>
public sealed record HelmWings : IPart
{
    public Seat Seat { get; init; } = Seat.On("head");

    public MaterialSlot Plate { get; init; } = MaterialSlot.Plate;

    public MaterialSlot Trim { get; init; } = MaterialSlot.Trim;

    public float Length { get; init; } = 0.17f;

    public void Attach(UnitBuild u)
    {
        Matrix4x4 frame = ViewerFrame.On(u, Seat.Bone, new Vector3(0f, 1.74f, 0f), behind: 0.01f);
        foreach (float side in new[] { -1f, 1f })
        {
            Matrix4x4 at = Rot(0f, 0f, -side * 50f) * At(side * 0.105f, 0f, 0f) * frame;
            Vector2[] wing =
            [
                V(0f, -0.02f), V(side * 0.048f, Length * 0.35f), V(side * 0.042f, Length * 0.72f),
                V(0f, Length), V(-side * 0.018f, Length * 0.5f),
            ];
            Seat.Rigid(u, Slab(Plate, 0.016f, 0.004f, wing), at);
            Seat.Rigid(u, Tube(Trim, [new(0f, -0.015f, 0.004f), new(0f, Length * 0.8f, 0.004f)],
                [0.017f, 0.01f], 6), at);
        }
    }
}
