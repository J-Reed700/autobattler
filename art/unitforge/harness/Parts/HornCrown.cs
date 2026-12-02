using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// Void's inverted horn crown: twin swept horns that curve down and out from the temples, then flare steeply upward
/// to sharp points at least 0.2H above the head. Laid out in <see cref="ViewerFrame"/> so both horns read symmetrically
/// on screen regardless of head yaw.
/// </summary>
public sealed record HornCrown : IPart
{
    public Seat Seat { get; init; } = Seat.On("head");

    /// <summary>Anchor height in the head's bind space where the horn roots sit.</summary>
    public float BrowY { get; init; } = 1.77f;

    public float Height { get; init; } = 0.34f;

    public float Span { get; init; } = 0.24f;

    public MaterialSlot Horn { get; init; } = MaterialSlot.Armor;

    /// <summary>Optional glowing inner edge or horn tips.</summary>
    public MaterialSlot? Glow { get; init; } = MaterialSlot.Energy;

    public void Attach(UnitBuild u)
    {
        Matrix4x4 frame = ViewerFrame.On(u, Seat.Bone, new Vector3(0, BrowY, 0), 0.01f);
        float s = Span, h = Height;
        Vector3[] curve =
        [
            new(0.085f, 0f, 0f),
            new(s * 0.62f, -0.045f, 0f),
            new(s * 0.94f, 0.03f, 0f),
            new(s * 0.98f, h * 0.56f, 0f),
            new(s * 0.72f, h, 0f),
        ];
        float[] radii = [0.026f, 0.024f, 0.02f, 0.014f, 0.003f];
        foreach (float side in new[] { 1f, -1f })
        {
            Vector3[] sided = [.. curve.Select(p => p with { X = p.X * side })];
            u.Rigid(Seat.Bone, Tube(Horn, sided, radii, 7, 0.65f, Vector3.UnitZ), frame);
            if (Glow is { } g)
            {
                Vector3[] tip =
                [
                    sided[2] + new Vector3(0.012f * side, 0f, 0.012f),
                    sided[3] + new Vector3(0.01f * side, 0f, 0.012f),
                    Vector3.Lerp(sided[3], sided[4], 0.88f) + new Vector3(0.004f * side, 0f, 0.01f),
                ];
                u.Rigid(Seat.Bone, Tube(g, tip, [0.013f, 0.011f, 0.005f], 6, 0.6f, Vector3.UnitZ), frame);
            }
        }
        // Central brow crest plate binding the two horn roots (non-emissive so it never reads as a third eye).
        u.Rigid(Seat.Bone, Slab(Horn, 0.016f, 0.004f, V(-0.045f, -0.012f), V(0.045f, -0.012f),
            V(0.02f, 0.055f), V(0f, 0.08f), V(-0.02f, 0.055f)), At(0, 0.01f, 0.095f) * frame);
    }
}
