using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A lightning-rod mast on a back mount: a pole standing upright in the unit's stance from a clamp on the back (a
/// <see cref="Pack"/> when it is big), gripped by a collar where it clears the shoulders, a stack of flat insulator
/// discs spaced apart under its tip, and a fork of two glowing
/// zigzag tines opened across the unit so the V faces the viewer; or, with <see cref="Prongs"/>, two short solid prongs
/// with a spark leaping between their tips.
/// </summary>
public sealed record ArcMast : IPart
{
    public string Bone { get; init; } = "spine.003";

    /// <summary>The clamp on the back, in the bone's bind space.</summary>
    public Vector3 Mount { get; init; } = new(0.1f, 1.36f, -0.2f);

    /// <summary>Where the pole points in the unit's stance; it leans sideways but never forward or back.</summary>
    public Vector3 Lean { get; init; } = Vector3.UnitY;

    /// <summary>The pole from the clamp to the fork.</summary>
    public float Length { get; init; } = 0.7f;

    public float Radius { get; init; } = 0.022f;

    public int Rings { get; init; } = 2;

    /// <summary>Each tine's length.</summary>
    public float Tines { get; init; } = 0.18f;

    /// <summary>How far each tine opens from the pole's line, in degrees.</summary>
    public float Spread { get; init; } = 30f;

    /// <summary>The collar's height up the pole from the clamp: where the pole clears the shoulders.</summary>
    public float Collar { get; init; } = 0.24f;

    public MaterialSlot Pole { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Insulators { get; init; } = MaterialSlot.Trim;

    /// <summary>The clamp and the collar.</summary>
    public MaterialSlot Clamp { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>The clamp's size (wide, tall, deep): larger for a power pack the pole stands in, showing past the shoulder.</summary>
    public Vector3 Pack { get; init; } = new(0.09f, 0.15f, 0.05f);

    public MaterialSlot Glow { get; init; } = MaterialSlot.Energy;

    /// <summary>Solid prongs in this slot instead of glowing tines, a spark of light leaping between their tips, when set.</summary>
    public MaterialSlot? Prongs { get; init; }

    /// <summary>The top of the pole, where the fork opens, in <see cref="Bone"/>'s bind space: an anchor for a crown on the mast.</summary>
    public Vector3 Top(UnitBuild u) => Vector3.Transform(new Vector3(0, Length, 0), Upright(u));

    public void Attach(UnitBuild u)
    {
        Matrix4x4 frame = Upright(u);
        u.Rigid(Bone, Box(Clamp, Pack.X, Pack.Y, Pack.Z, 0.012f), frame);
        u.Rigid(Bone, Cyl(Clamp, Radius * 1.9f, 0.07f, 10), At(0, Collar, 0) * frame);
        u.Rigid(Bone, Box(Clamp, Radius * 1.6f, 0.04f, 0.14f, 0.006f), At(0, Collar - 0.005f, 0.07f) * frame);
        u.Rigid(Bone, Tube(Pole, [new(0, -0.05f, 0), new(0, Length, 0)], Radius, 8), frame);
        for (int k = 0; k < Rings; k++) u.Rigid(Bone, Cyl(Insulators, Radius * 2.2f, 0.022f, 14), At(0, Length - 0.08f - (k * 0.09f), 0) * frame);
        u.Rigid(Bone, Ball(Insulators, Radius * 1.6f, 10), At(0, Length, 0) * frame);
        if (Prongs is { } prong) Sparked(u, frame, prong);
        else foreach (float side in new[] { -1f, 1f }) u.Rigid(Bone, Tine(side), frame);
    }

    /// <summary>The prongs: two straight tapering rods opening from the tip, a ball on each end and a kinked spark between the ends.</summary>
    private void Sparked(UnitBuild u, Matrix4x4 frame, MaterialSlot prong)
    {
        Vector3 root = new(0, Length, 0);
        Vector3[] tips = [.. new[] { -1f, 1f }.Select(side => side * Spread * MathF.PI / 180f).Select(a => root + (Tines * new Vector3(MathF.Sin(a), MathF.Cos(a), 0)))];
        foreach (Vector3 tip in tips)
        {
            u.Rigid(Bone, Tube(prong, [root, tip], [Radius * 1.2f, Radius * 0.7f], 6), frame);
            u.Rigid(Bone, Ball(prong, Radius * 1.1f, 8), At(tip) * frame);
        }
        Vector3 across = tips[1] - tips[0], lift = new(0, Tines * 0.25f, 0);
        Vector3[] spark = [tips[0], tips[0] + (across * 0.3f) + (lift * 0.5f), tips[0] + (across * 0.5f) - (lift * 0.35f), tips[0] + (across * 0.72f) + (lift * 0.45f), tips[1]];
        u.Rigid(Bone, Tube(Glow, spark, [Radius * 0.5f, Radius * 0.62f, Radius * 0.66f, Radius * 0.62f, Radius * 0.5f], 6), frame);
    }

    /// <summary>One glowing tine opening to <paramref name="side"/> of the pole's line, zigzagging once on its way out.</summary>
    private Shape Tine(float side)
    {
        float a = side * Spread * MathF.PI / 180f;
        Vector3 root = new(0, Length, 0), ray = new(MathF.Sin(a), MathF.Cos(a), 0), across = new(MathF.Cos(a) * side, -MathF.Sin(a) * side, 0);
        Vector3[] path = [root, root + (Tines * ((0.4f * ray) + (0.14f * across))), root + (Tines * ((0.62f * ray) - (0.1f * across))), root + (Tines * ray)];
        return Tube(Glow, path, [Radius * 1.1f, Radius * 0.9f, Radius * 0.8f, Radius * 0.5f], 6);
    }

    /// <summary>The pole's frame: standing on the clamp, upright in the stance, at its own length however thick the back.</summary>
    private Matrix4x4 Upright(UnitBuild u) => LimbFrame.Square(u, Bone, Mount, Vector3.UnitZ, Lean);
}
