using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// Two symmetric fans of hardlight blade-feathers sweeping up and out behind the shoulders in the viewer's plane:
/// each feather is a broad hardlight blade vane springing from a bold brass wing-root arc and brass back harness.
/// </summary>
public sealed record HardlightWings : IPart
{
    private static float[] Angles => [38f, 54f, 69f, 84f];

    private static float[] Lengths => [0.76f, 0.7f, 0.58f, 0.44f];

    public string Bone { get; init; } = "spine.003";

    public MaterialSlot Spine { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Feather { get; init; } = MaterialSlot.Stone;

    /// <summary>Overall scale of the wing span.</summary>
    public float Scale { get; init; } = 1f;

    public void Attach(UnitBuild u)
    {
        Matrix4x4 frame = ViewerFrame.On(u, Bone, new Vector3(0f, 1.38f, 0f), behind: 0.16f);
        u.Rigid(Bone, Box(Spine, 0.22f, 0.15f, 0.05f, 0.01f), frame);
        foreach (float side in new[] { -1f, 1f })
        {
            Vector2[] rootArc = [V(0f, -0.04f), V(side * 0.24f, 0.02f), V(side * 0.2f, 0.18f), V(0f, 0.08f)];
            u.Rigid(Bone, Slab(Spine, 0.026f, 0.006f, rootArc), At(0f, 0f, -0.01f) * frame);
            for (int k = 0; k < Angles.Length; k++)
            {
                float len = Lengths[k] * Scale, w = 0.074f - (k * 0.006f);
                Matrix4x4 at = Rot(0f, 0f, -side * Angles[k]) * At(side * 0.12f, 0.02f - (k * 0.018f), -0.02f) * frame;
                Vector2[] blade =
                [
                    V(0f, 0f), V(side * w * 0.6f, len * 0.25f), V(side * w, len * 0.7f),
                    V(0f, len), V(-side * w * 0.35f, len * 0.58f),
                ];
                u.Rigid(Bone, Slab(Feather, 0.018f, 0.005f, blade), at);
            }
        }
    }
}
