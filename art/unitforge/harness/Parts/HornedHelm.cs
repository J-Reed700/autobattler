using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A horned iron helm pulled down to the brow, banded at the brim and ridged front to back. Drawn to fit a
/// <see cref="SkullHead"/>; a <see cref="Crown"/> at <see cref="Brim"/> with <see cref="Plan"/> rings its brim.
/// </summary>
public sealed record HornedHelm : IPart
{
    /// <summary>The brim's centre in the head's bind space.</summary>
    public static readonly Vector3 Brim = new(0, 1.708f, -0.02f);

    /// <summary>The helm is deeper front to back than it is wide.</summary>
    public static readonly Vector2 Plan = new(1f, 1.1f);

    public Seat Seat { get; init; } = Seat.On("head");

    public MaterialSlot Metal { get; init; } = MaterialSlot.Armor;

    /// <summary>The brim band and the crest ridge.</summary>
    public MaterialSlot Band { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Horn { get; init; } = MaterialSlot.Bone;

    public void Attach(UnitBuild u)
    {
        Matrix4x4 brim = At(Brim);
        Seat.Rigid(u, Dome(Metal, 0.1f, 0.09f, seg: 16, ellipse: Plan), brim);
        Seat.Rigid(u, Shell(Band, [V(0.103f, -0.012f), V(0.105f, 0.016f)], 0.012f, 360f, Plan, 90f, 18), brim);
        Vector3[] ridge = Enumerable.Range(0, 7).Select(k =>
        {
            float a = MathF.PI * (0.12f + (0.76f * k / 6f));
            return new Vector3(0, Brim.Y + (0.094f * MathF.Sin(a)), Brim.Z + (0.114f * MathF.Cos(a)));
        }).ToArray();
        Seat.Rigid(u, Tube(Band, ridge, 0.008f, 5), Id);
        Vector3[] horn = [new(0.075f, 1.765f, -0.01f), new(0.13f, 1.79f, 0f), new(0.16f, 1.845f, 0.01f), new(0.158f, 1.905f, 0f), new(0.142f, 1.94f, -0.015f)];
        Seat.Pair(u, Tube(Horn, horn, [0.022f, 0.019f, 0.014f, 0.009f, 0.002f], 6), Id);
    }
}
