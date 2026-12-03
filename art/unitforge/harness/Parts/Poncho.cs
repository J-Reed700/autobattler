using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A military field poncho draped from the collar over the shoulders and tapering to a V-pointed hem at the hips,
/// leaving the arms free. Supports an optional ballistic chest plate strapped over the front for elite variants and a
/// waist belt with power cells.
/// </summary>
public sealed record Poncho : IPart
{
    private static string[] Torso => ["spine.003", "spine.002", "spine.001", "hips"];

    private static Vector2[] Cape =>
        [V(0.228f, 1.0f), V(0.214f, 1.12f), V(0.205f, 1.26f), V(0.198f, 1.4f), V(0.136f, 1.51f)];

    private static readonly Vector2 Plan = new(0.96f, 0.9f);

    public MaterialSlot Cloth { get; init; } = MaterialSlot.Cloth;

    /// <summary>A subtle trim along the poncho's hem, when set.</summary>
    public MaterialSlot? Hem { get; init; }

    public MaterialSlot Belt { get; init; } = MaterialSlot.Hide;

    /// <summary>An optional ballistic chest plate strapped over the poncho front.</summary>
    public MaterialSlot? Armor { get; init; }

    /// <summary>Power cells clipped to the belt, when set.</summary>
    public MaterialSlot? Cells { get; init; }

    /// <summary>Scales the poncho's width and depth round the torso.</summary>
    public float Girth { get; init; } = 1f;

    public void Attach(UnitBuild u)
    {
        Matrix4x4 wide = Matrix4x4.CreateScale(Girth, 1f, Girth) * At(0, 0, -0.01f);
        u.Soft(Shell(Cloth, [V(0.212f, 1.37f), V(0.196f, 1.45f), V(0.136f, 1.51f), V(0.12f, 1.555f)],
            0.014f, 360f, Plan, 90f, 20), wide, "spine.003", "neck");
        u.Soft(Shell(Cloth, Cape, 0.014f, 128f, Plan, 90f, 14), wide, Torso);
        u.Soft(Shell(Cloth, Cape, 0.014f, 148f, Plan, 270f, 14), wide, Torso);
        u.Soft(Slab(Cloth, 0.016f, 0.005f, V(-0.18f, 0.03f), V(0.18f, 0.03f), V(0.1f, -0.09f), V(0f, -0.16f),
            V(-0.1f, -0.09f)), At(0, 1.0f, 0.2f) * wide, "hips", "thigh.L", "thigh.R");
        if (Hem is { } hem)
        {
            u.Soft(Shell(hem, [V(0.23f, 0.99f), V(0.23f, 1.016f)], 0.014f, 128f, Plan, 90f, 14), wide, Torso);
        }
        u.Rigid("hips", Shell(Belt, [V(0.222f, 1.01f), V(0.224f, 1.07f)], 0.018f, 360f, Plan, 90f, 18), wide);
        if (Cells is { } cell)
        {
            u.Pair("hips", Box(Belt, 0.052f, 0.076f, 0.042f, 0.008f), At(0.115f, 1.04f, 0.188f) * wide);
            u.Pair("hips", Box(cell, 0.032f, 0.054f, 0.028f, 0.006f), At(0.115f, 1.04f, 0.2f) * wide);
        }
        if (Armor is { } plate)
        {
            u.Rigid("spine.002", Box(plate, 0.23f, 0.22f, 0.056f, 0.014f), At(0, 1.31f, 0.188f) * wide);
            u.Rigid("spine.002", Box(Belt, 0.24f, 0.034f, 0.062f, 0.008f), At(0, 1.21f, 0.188f) * wide);
        }
    }
}
