using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A knightly arming sword gripped in <see cref="Hand"/> along <see cref="Aim"/>, pairing a solid gunmetal spine
/// half and brass crossguard with a broad flame-scalloped hardlight cutting edge along the leading side. Optional
/// <see cref="Fuller"/> and <see cref="SweptGuard"/> add a gilded fuller groove and swept solar crossguard wings.
/// </summary>
public sealed record FlameSword : IPart
{
    public string Hand { get; init; } = "hand.R";

    public Vector3 Aim { get; init; } = new(-0.55f, 1f, 0.25f);

    public Vector3 Facing { get; init; } = new(0.25f, 0f, 1f);

    public float Length { get; init; } = 0.82f;

    public float Width { get; init; } = 0.044f;

    public float Quillons { get; init; } = 0.14f;

    public MaterialSlot Core { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot FlameEdge { get; init; } = MaterialSlot.Stone;

    public MaterialSlot Grip { get; init; } = MaterialSlot.Hide;

    public MaterialSlot Fittings { get; init; } = MaterialSlot.Trim;

    /// <summary>Inlaid fuller groove along the gunmetal spine when set.</summary>
    public MaterialSlot? Fuller { get; init; }

    /// <summary>Swept solar crossguard wings and central diamond hub for a champion signature sword.</summary>
    public bool SweptGuard { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 grip = Hands.Grip(u, Hand, Aim);
        grip = StanceSpace.TurnedToward(u, Hand, grip, Facing);
        u.Rigid(Hand, Tube(Grip, [new(0f, -0.11f, 0f), new(0f, 0.09f, 0f)], 0.016f, 7), grip);
        u.Rigid(Hand, Cyl(Fittings, 0.032f, 0.024f, 12).Moved(Rot(90f)), At(0f, -0.13f, 0f) * grip);
        AttachGuard(u, grip);
        AttachBlade(u, grip);
    }

    private void AttachGuard(UnitBuild u, Matrix4x4 grip)
    {
        float tipY = SweptGuard ? 0.165f : 0.115f, midY = SweptGuard ? 0.125f : 0.102f;
        Vector3[] guard =
        [
            new(-Quillons, tipY, 0f), new(-Quillons * 0.48f, midY, 0f),
            new(0f, 0.1f, 0f),
            new(Quillons * 0.48f, midY, 0f), new(Quillons, tipY, 0f),
        ];
        u.Rigid(Hand, Tube(Fittings, guard, [0.022f, 0.019f, 0.02f, 0.019f, 0.022f], 6), grip);
        if (!SweptGuard) return;
        u.Rigid(Hand, Slab(Fittings, 0.028f, 0.005f,
            V(0f, 0.175f), V(0.046f, 0.105f), V(0f, 0.064f), V(-0.046f, 0.105f)), grip);
    }

    private void AttachBlade(UnitBuild u, Matrix4x4 grip)
    {
        float root = 0.118f, tip = root + Length, shoulder = root + (Length * 0.82f);
        Vector2[] steel =
        [
            V(-Width * 0.9f, root), V(Width * 0.15f, root), V(Width * 0.1f, shoulder),
            V(-Width * 0.25f, tip * 0.92f), V(-Width * 0.68f, shoulder),
        ];
        u.Rigid(Hand, Slab(Core, 0.018f, 0.005f, steel), grip);
        if (Fuller is { } fuller)
        {
            float end = root + (Length * 0.7f);
            u.Rigid(Hand, Slab(fuller, 0.024f, 0.003f,
                V(-Width * 0.66f, root + 0.02f), V(-Width * 0.12f, root + 0.02f),
                V(-Width * 0.16f, end), V(-Width * 0.52f, end)), grip);
        }
        var flame = new List<Vector2> { V(-Width * 0.1f, root), V(Width * 0.95f, root) };
        const int Waves = 3;
        for (int k = 0; k < Waves; k++)
        {
            float t0 = (k + 0.25f) / Waves, t1 = (k + 0.72f) / Waves;
            flame.Add(V(Width * 1.48f, float.Lerp(root, shoulder, t0)));
            flame.Add(V(Width * 0.9f, float.Lerp(root, shoulder, t1)));
        }
        flame.Add(V(Width * 0.92f, shoulder));
        flame.Add(V(0f, tip + 0.03f));
        flame.Add(V(-Width * 0.2f, shoulder));
        u.Rigid(Hand, Slab(FlameEdge, 0.014f, 0.004f, [.. flame]), grip);
    }
}
