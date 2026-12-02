using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// Four ragged moth wings (upper forewings and lower hindwings) spread in an X in <see cref="ViewerFrame"/>, with
/// bold notched lobes, gold trim accents, optional ivory leading-edge ribs for elite armour, and glowing umbral
/// eye-spots near the wingtips.
/// </summary>
public sealed record MothWings : IPart
{
    public Seat Seat { get; init; } = Seat.On("body");

    /// <summary>Centre of the wing X in the seat's bind space.</summary>
    public required Vector3 Centre { get; init; }

    /// <summary>Horizontal half-span of the upper forewings.</summary>
    public float Span { get; init; } = 0.64f;

    /// <summary>Overall wing scale multiplier.</summary>
    public float Size { get; init; } = 1f;

    /// <summary>Ivory leading-edge armour ribs along the wings on elite and champion tiers, when set.</summary>
    public MaterialSlot? Ribs { get; init; }

    /// <summary>Whether to draw bold glowing umbral eye-spots on the wingtips.</summary>
    public bool TipSpots { get; init; }

    public MaterialSlot Membrane { get; init; } = MaterialSlot.Cloth;

    public MaterialSlot Trim { get; init; } = MaterialSlot.Trim;

    public MaterialSlot EyeGlow { get; init; } = MaterialSlot.Energy;

    public void Attach(UnitBuild u)
    {
        Matrix4x4 frame = ViewerFrame.On(u, Seat.Bone, Centre with { Z = 0f }, -Centre.Z);
        float s = Span * Size;
        Vector2[] fore =
        [
            V(0.06f, 0.04f), V(0.32f * s, 0.24f * s), V(0.76f * s, 0.56f * s), V(1.00f * s, 0.62f * s),
            V(0.92f * s, 0.34f * s), V(0.80f * s, 0.28f * s), V(0.86f * s, 0.14f * s),
            V(0.60f * s, 0.02f * s), V(0.46f * s, 0.08f * s), V(0.30f * s, -0.02f * s), V(0.06f, -0.02f),
        ];
        Vector2[] hind =
        [
            V(0.05f, -0.02f), V(0.40f * s, -0.04f * s), V(0.76f * s, -0.18f * s), V(0.70f * s, -0.44f * s),
            V(0.54f * s, -0.40f * s), V(0.56f * s, -0.60f * s), V(0.34f * s, -0.46f * s),
            V(0.24f * s, -0.30f * s), V(0.14f * s, -0.34f * s), V(0.05f, -0.12f),
        ];
        foreach (float side in new[] { 1f, -1f })
        {
            Matrix4x4 flip = side < 0f ? Mirror * frame : frame;
            AttachWing(u, flip, fore, hind, s);
        }
    }

    private void AttachWing(UnitBuild u, Matrix4x4 flip, Vector2[] fore, Vector2[] hind, float s)
    {
        Shape foreSlab = Slab(Membrane, 0.036f, 0.008f, fore);
        Shape hindSlab = Slab(Membrane, 0.032f, 0.007f, hind);
        u.Rigid(Seat.Bone, foreSlab, At(0f, 0f, -0.02f) * flip);
        u.Rigid(Seat.Bone, hindSlab, At(0f, 0f, -0.045f) * flip);

        Vector3[] foreVein = [new(0.10f, 0.03f, 0.002f), new(0.42f * s, 0.24f * s, 0.002f), new(0.80f * s, 0.44f * s,
            0.002f)];
        Vector3[] hindVein = [new(0.08f, -0.04f, -0.022f), new(0.36f * s, -0.16f * s, -0.022f), new(0.58f * s,
            -0.34f * s, -0.022f)];
        u.Rigid(Seat.Bone, Tube(Trim, foreVein, [0.022f, 0.018f, 0.012f], 6), flip);
        u.Rigid(Seat.Bone, Tube(Trim, hindVein, [0.018f, 0.015f, 0.01f], 6), flip);

        if (Ribs is { } rib)
        {
            Vector3[] leadFore = [new(0.08f, 0.05f, 0.006f), new(0.35f * s, 0.27f * s, 0.006f), new(0.76f * s,
                0.56f * s, 0.006f), new(0.96f * s, 0.59f * s, 0.006f)];
            Vector3[] leadHind = [new(0.08f, -0.03f, -0.018f), new(0.42f * s, -0.06f * s, -0.018f), new(0.72f * s,
                -0.19f * s, -0.018f)];
            u.Rigid(Seat.Bone, Tube(rib, leadFore, [0.024f, 0.024f, 0.02f, 0.014f], 6), flip);
            u.Rigid(Seat.Bone, Tube(rib, leadHind, [0.02f, 0.02f, 0.014f], 6), flip);
        }

        AttachEyeSpots(u, flip, s);
    }

    private void AttachEyeSpots(UnitBuild u, Matrix4x4 flip, float s)
    {
        Vector3 spot = new(0.58f * s, 0.26f * s, 0.004f);
        u.Rigid(Seat.Bone, Slab(Trim, 0.016f, 0.004f, Polygons.Regular(12, 0.054f)), At(spot) * flip);
        u.Rigid(Seat.Bone, Slab(EyeGlow, 0.022f, 0.004f, Polygons.Regular(12, 0.034f)), At(spot) * flip);
        if (!TipSpots) return;

        Vector3 tipSpot = new(0.84f * s, 0.43f * s, 0.006f);
        u.Rigid(Seat.Bone, Slab(Trim, 0.016f, 0.004f, Polygons.Regular(12, 0.064f)), At(tipSpot) * flip);
        u.Rigid(Seat.Bone, Slab(EyeGlow, 0.022f, 0.004f, Polygons.Regular(12, 0.042f)), At(tipSpot) * flip);
        Vector3 lowSpot = new(0.52f * s, -0.28f * s, -0.02f);
        u.Rigid(Seat.Bone, Slab(Trim, 0.016f, 0.004f, Polygons.Regular(10, 0.056f)), At(lowSpot) * flip);
        u.Rigid(Seat.Bone, Slab(EyeGlow, 0.022f, 0.004f, Polygons.Regular(10, 0.036f)), At(lowSpot) * flip);
    }
}
