using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A heavy, brutal crimson-and-void energy cleaver gripped in <see cref="Hand"/> along <see cref="Point"/> in the
/// unit's stance: a dark steel hilt with pommel and angular crossguard, a heavy forward-weighted hooked steel spine,
/// and a thick glowing energy cutting edge.
/// </summary>
public sealed record RiftCleaver : IPart
{
    private const float Handle = 0.085f, Root = 0.115f;

    public string Hand { get; init; } = "hand.R";

    /// <summary>Direction the cleaver extends from the fist in the unit's stance.</summary>
    public Vector3 Point { get; init; } = new(0.5f, -0.8f, 0.1f);

    /// <summary>Direction the cleaver's flat faces in the unit's stance.</summary>
    public Vector3 Face { get; init; } = Vector3.UnitZ;

    /// <summary>Sign (+1 or -1) controlling which side the heavy cleaver belly faces in screen space.</summary>
    public float EdgeSide { get; init; } = 1f;

    /// <summary>Cleaver blade length past the crossguard.</summary>
    public float Length { get; init; } = 0.46f;

    /// <summary>Width of the broad chopping belly.</summary>
    public float Width { get; init; } = 0.14f;

    public float Thickness { get; init; } = 0.020f;

    public MaterialSlot Blade { get; init; } = MaterialSlot.Plate;

    public MaterialSlot Edge { get; init; } = MaterialSlot.Energy;

    public MaterialSlot Guard { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Haft { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>Adds a heavy dorsal armor collar and rift core fuller along the spine (elite upgrade).</summary>
    public bool Reinforced { get; init; }

    /// <summary>Widens the glowing energy edge and adds a blazing rift tip fang (champion upgrade).</summary>
    public bool Blazing { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 fist = Hold(u);
        u.Rigid(Hand, Tube(Haft, [new(0f, -Handle, 0f), new(0f, Handle, 0f)], 0.015f, 7), fist);
        u.Rigid(Hand, Spike(Guard, 0.028f, 0.065f, 6), Rot(180f) * At(0f, -Handle, 0f) * fist);
        u.Rigid(Hand, Box(Guard, Width * 1.15f, 0.032f, Thickness + 0.022f, 0.006f),
            At(0f, Root - 0.012f, 0f) * fist);

        float len = Length, w = Width, s = EdgeSide >= 0f ? 1f : -1f;
        Vector2[] spine =
        [
            V(s * (-w * 0.24f), Root),
            V(s * (w * 0.46f), Root),
            V(s * (w * 0.72f), Root + (len * 0.34f)),
            V(s * (w * 0.88f), Root + (len * 0.76f)),
            V(s * (w * 0.62f), Root + len),
            V(s * (-w * 0.18f), Root + (len * 0.90f)),
            V(s * (-w * 0.26f), Root + (len * 0.42f)),
        ];
        if (s < 0f) Array.Reverse(spine);
        u.Rigid(Hand, Slab(Blade, Thickness, Thickness * 0.28f, spine), fist);

        float edgeOut = Blazing ? 1.14f : 1.02f;
        Vector2[] glowEdge =
        [
            V(s * (w * 0.38f), Root + (len * 0.08f)),
            V(s * (w * 0.96f * edgeOut), Root + (len * 0.38f)),
            V(s * (w * 1.12f * edgeOut), Root + (len * 0.78f)),
            V(s * (w * 0.76f * edgeOut), Root + (len * 1.06f)),
            V(s * (w * 0.46f), Root + (len * 0.94f)),
            V(s * (w * 0.68f), Root + (len * 0.72f)),
            V(s * (w * 0.56f), Root + (len * 0.36f)),
        ];
        if (s < 0f) Array.Reverse(glowEdge);
        u.Rigid(Hand, Slab(Edge, Thickness * 0.82f, 0.004f, glowEdge), fist);

        if (Reinforced)
        {
            u.Rigid(Hand, Box(Guard, w * 0.76f, 0.056f, Thickness + 0.016f, 0.006f),
                At(s * w * 0.12f, Root + (len * 0.28f), 0f) * fist);
            u.Rigid(Hand, Box(Edge, w * 0.18f, len * 0.42f, Thickness + 0.012f, 0.004f),
                At(s * w * 0.04f, Root + (len * 0.62f), 0f) * fist);
        }
    }

    private Matrix4x4 Hold(UnitBuild u)
    {
        Vector3 face = LimbFrame.InFrame(u, Hand, Hands.Grip(u, Hand, Point), Face);
        float roll = MathF.Atan2(face.X, face.Z) * 180f / MathF.PI;
        return Hands.Grip(u, Hand, Point, roll);
    }
}
