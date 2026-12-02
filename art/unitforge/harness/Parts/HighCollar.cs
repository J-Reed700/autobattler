using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A stiff high fan collar rising behind the neck and shoulders in <see cref="ViewerFrame"/>, flaring symmetrically to
/// frame a <c>headOn</c> head without curling into the cheeks. Optionally edged along its top rim with
/// <see cref="Trim"/>.
/// </summary>
public sealed record HighCollar : IPart
{
    private static readonly Vector2 Plan = new(1f, 0.72f);

    public MaterialSlot Plate { get; init; } = MaterialSlot.Plate;

    /// <summary>Optional rim trim along the collar's upper edge.</summary>
    public MaterialSlot? Trim { get; init; }

    /// <summary>Top height of the collar in stance/bind space.</summary>
    public float Height { get; init; } = 1.56f;

    /// <summary>How far round the back the collar sweeps, in degrees.</summary>
    public float Sweep { get; init; } = 140f;

    /// <summary>Outward flare of the top rim relative to its base.</summary>
    public float Flare { get; init; } = 1f;

    /// <summary>Scales the collar's width across the shoulders.</summary>
    public float Width { get; init; } = 1f;

    public void Attach(UnitBuild u)
    {
        float h = MathF.Max(0.06f, Height - 1.44f);
        float topR = 0.21f * Width * Flare, midR = 0.185f * Width * ((1f + Flare) * 0.5f), baseR = 0.165f * Width;
        Matrix4x4 frame = ViewerFrame.On(u, "spine.003", new(0, 1.44f, -0.02f), 0f);
        Vector2[] profile = [V(baseR, 0f), V(midR, h * 0.5f), V(topR, h)];
        u.Rigid("spine.003", Shell(Plate, profile, 0.014f, Sweep, Plan, 270f, 16), frame);
        if (Trim is { } trim)
        {
            Vector2[] rim = [V(topR - 0.002f, h - 0.022f), V(topR + 0.003f, h + 0.004f)];
            u.Rigid("spine.003", Shell(trim, rim, 0.016f, Sweep + 4f, Plan, 270f, 16), frame);
        }
    }
}
