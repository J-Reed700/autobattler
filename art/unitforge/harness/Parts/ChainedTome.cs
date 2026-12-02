using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A small clasped tome hung on a short sturdy chain from the hip belt on the <see cref="Side"/> (+1 left / -1 right)
/// of the pelvis.
/// </summary>
public sealed record ChainedTome : IPart
{
    public float Side { get; init; } = 1f;

    public MaterialSlot Cover { get; init; } = MaterialSlot.Hide;

    public MaterialSlot Chain { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Clasp { get; init; } = MaterialSlot.Trim;

    public void Attach(UnitBuild u)
    {
        float s = Side >= 0f ? 1f : -1f;
        Vector3 hip = new(s * 0.21f, 0.99f, 0.06f);
        u.Soft(Tube(Chain, [hip, hip + new Vector3(s * 0.02f, -0.11f, 0.01f)], 0.011f, 6), Id, "hips",
            s > 0f ? "thigh.L" : "thigh.R");
        Matrix4x4 book = Rot(8f, s * 60f, s * -8f) * At(hip + new Vector3(s * 0.025f, -0.17f, 0.015f));
        u.Soft(Box(Cover, 0.052f, 0.13f, 0.095f, 0.008f), book, "hips", s > 0f ? "thigh.L" : "thigh.R");
        u.Soft(Box(Clasp, 0.058f, 0.032f, 0.1f, 0.005f), book, "hips", s > 0f ? "thigh.L" : "thigh.R");
    }
}
