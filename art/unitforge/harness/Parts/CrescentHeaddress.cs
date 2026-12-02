using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A lunar mask framed by a dark cowl and crowned with twin sweeping crescent horns edged in energy glow. Drawn to sit
/// squarely on a <c>headOn</c> head; hide the <c>head</c> bone beneath it and paint <c>neck</c> to match the cowl.
/// </summary>
public sealed record CrescentHeaddress : IPart
{
    /// <summary>Where the mask's eye line sits on its front surface in the head's bind space.</summary>
    public static readonly Vector3 EyeLine = new(0, 1.685f, 0.106f);

    public Seat Seat { get; init; } = Seat.On("head");

    /// <summary>The dark cowl/frame behind the mask.</summary>
    public MaterialSlot Frame { get; init; } = MaterialSlot.Abyss;

    /// <summary>The smooth silver or ivory face mask.</summary>
    public MaterialSlot Mask { get; init; } = MaterialSlot.Bone;

    /// <summary>The twin crescent horns.</summary>
    public MaterialSlot Horn { get; init; } = MaterialSlot.Plate;

    /// <summary>The brow circlet holding the horns.</summary>
    public MaterialSlot Band { get; init; } = MaterialSlot.Trim;

    /// <summary>Glowing inner edge along each crescent horn.</summary>
    public MaterialSlot Edge { get; init; } = MaterialSlot.Energy;

    /// <summary>Scales the width and thickness of the crescent horns; above 1 for upgraded tiers.</summary>
    public float Thickness { get; init; } = 1f;

    /// <summary>Scales the reach of the twin crescent horns outward and upward.</summary>
    public float HornReach { get; init; } = 1f;

    /// <summary>Optional central diamond emblem on the brow band on higher tiers.</summary>
    public bool BrowCrest { get; init; }

    public void Attach(UnitBuild u)
    {
        Vector2[] cowl = [V(0.112f, 1.54f), V(0.11f, 1.66f), V(0.102f, 1.75f), V(0.08f, 1.795f), V(0.005f, 1.805f)];
        Seat.Rigid(u, Shell(Frame, cowl, 0.016f, 240f, new(1f, 1.06f), 270f, 18), Id);
        Seat.Rigid(u, Dome(Frame, 0.102f, 0.055f, 360f, new(1f, 1.06f), 90f, 18), At(0, 1.755f, 0));
        Seat.Rigid(u, Ball(Mask, 0.084f, 0.112f, 0.068f, 14, 8), At(0, 1.675f, 0.038f));
        Seat.Rigid(u, Shell(Band, [V(0.095f, 1.745f), V(0.098f, 1.778f)], 0.012f, 240f, new(1f, 1.06f), 90f, 18), Id);
        foreach (float side in new[] { 1f, -1f }) Horns(u, side);
        if (BrowCrest)
        {
            Seat.Rigid(u, Stars.FourPoint(Band, 0.042f, 0.014f, 0.4f), At(0, 1.795f, 0.102f));
        }
    }

    private void Horns(UnitBuild u, float side)
    {
        float t = Thickness, s = HornReach;
        Vector3 root = new(side * 0.068f, 1.768f, 0.02f);
        Vector3[] horn =
        [
            root,
            root + new Vector3(side * 0.115f * s, 0.06f * s, -0.008f),
            root + new Vector3(side * 0.185f * s, 0.175f * s, -0.014f),
            root + new Vector3(side * 0.155f * s, 0.285f * s, -0.018f),
            root + new Vector3(side * 0.085f * s, 0.355f * s, -0.02f),
        ];
        float[] radii = [0.022f * t, 0.028f * t, 0.024f * t, 0.014f * t, 0.005f];
        Seat.Rigid(u, Tube(Horn, horn, radii, 8, 0.5f, Vector3.UnitZ), Id);
        Vector3[] glow =
        [
            root + new Vector3(side * 0.025f, 0.03f, 0.006f),
            root + new Vector3(side * 0.108f * s, 0.092f * s, 0f),
            root + new Vector3(side * 0.154f * s, 0.185f * s, -0.006f),
            root + new Vector3(side * 0.132f * s, 0.278f * s, -0.01f),
            root + new Vector3(side * 0.085f * s, 0.335f * s, -0.014f),
        ];
        Seat.Rigid(u, Tube(Edge, glow, [0.006f, 0.009f, 0.009f, 0.007f, 0.004f], 6), Id);
    }
}
