using System.Numerics;
using PixelForge.Sdf;

/// <summary>
/// A stepped n-gon plinth for a structure to stand on: flat tiers stacked from the ground, each narrower than the one
/// below, with one trim band round the top of the highest tier. Plain steps with a single bold band read cleanly at
/// board size, where a band and a chamfer on every step turn into stripes.
/// </summary>
public sealed record StepPlinth : IPart
{
    private const string Bone = "base";

    private const int Sides = 6;

    /// <summary>Which way one face looks across the ground (degrees from +X toward +Z).</summary>
    private static float Facing => Faceted.Viewer;

    /// <summary>The tiers from the ground up, as (circumradius, top height); each starts where the one below ends.</summary>
    public required Vector2[] Tiers { get; init; }

    public MaterialSlot Stone { get; init; } = MaterialSlot.Stone;

    /// <summary>The band round the top of the highest tier.</summary>
    public MaterialSlot Edge { get; init; } = MaterialSlot.Trim;

    /// <summary>The band's height.</summary>
    private const float Band = 0.045f;

    public void Attach(UnitBuild u)
    {
        float floor = 0f;
        foreach (Vector2 tier in Tiers)
        {
            u.Rigid(Bone, Faceted.Slab(Stone, Sides, Facing, tier.X, floor, tier.Y), Kit.Id);
            floor = tier.Y;
        }
        Vector2 top = Tiers[^1];
        u.Rigid(Bone, Faceted.Band(Edge, Sides, Facing, top.X - 0.01f, top.X + 0.006f, top.Y - Band, top.Y), Kit.Id);
    }
}
