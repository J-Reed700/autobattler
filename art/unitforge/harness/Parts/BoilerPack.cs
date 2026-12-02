using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A rusted upright cylindrical iron boiler mounted behind the upper back in <see cref="ViewerFrame.On"/>, banded
/// with brass hoops, a domed top cap, and twin bent gunmetal exhaust stacks rising symmetrically above the shoulders
/// with ember glow at their mouths.
/// </summary>
public sealed record BoilerPack : IPart
{
    /// <summary>Skeleton bone the boiler mounts on.</summary>
    public string Bone { get; init; } = "spine.003";

    /// <summary>Centre of the boiler behind the chest in <see cref="Bone"/>'s bind space.</summary>
    public Vector3 Mount { get; init; } = new(0f, 1.3f, 0f);

    /// <summary>Distance behind the chest plane.</summary>
    public float Behind { get; init; } = 0.25f;

    /// <summary>Overall scale multiplier.</summary>
    public float Size { get; init; } = 1f;

    /// <summary>Boiler drum iron material.</summary>
    public MaterialSlot Tank { get; init; } = MaterialSlot.Plate;

    /// <summary>Twin exhaust stack pipe material.</summary>
    public MaterialSlot Pipe { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>Brass boiler bands and rims.</summary>
    public MaterialSlot Bands { get; init; } = MaterialSlot.Trim;

    /// <summary>Glowing firebox grate and stack heat glow.</summary>
    public MaterialSlot Fire { get; init; } = MaterialSlot.Lava;

    public void Attach(UnitBuild u)
    {
        float s = Size;
        Matrix4x4 frame = ViewerFrame.On(u, Bone, Mount with { Z = 0f }, Behind);
        u.Rigid(Bone, Cyl(Tank, 0.23f * s, 0.44f * s, 14, 0.018f), frame);
        u.Rigid(Bone, Dome(Tank, 0.23f * s, 0.09f * s, seg: 14), At(0f, 0.215f * s, 0f) * frame);
        foreach (float y in new[] { -0.13f * s, 0.13f * s })
        {
            u.Rigid(Bone, Cyl(Bands, 0.242f * s, 0.036f * s, 14), At(0f, y, 0f) * frame);
        }

        foreach (float side in new[] { -1f, 1f })
        {
            Vector3[] stack =
            [
                new(side * 0.14f * s, 0.16f * s, 0f),
                new(side * 0.19f * s, 0.36f * s, 0f),
                new(side * 0.23f * s, 0.5f * s, -0.02f * s),
            ];
            u.Rigid(Bone, Tube(Pipe, stack, [0.038f * s, 0.034f * s, 0.046f * s], 10), frame);
            u.Rigid(Bone, Cyl(Bands, 0.044f * s, 0.026f * s, 10), At(stack[1]) * frame);
            u.Rigid(Bone, Cyl(Fire, 0.034f * s, 0.018f * s, 8), At(stack[2] + new Vector3(0f, 0.018f * s, 0f)) * frame);
        }
    }
}
