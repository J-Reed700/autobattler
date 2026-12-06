using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A crust of cooled slag over each shoulder: a heap of rounded lumps of stone piled on the joint, stacked in a mound
/// that sits clear of the neck, with a glowing seam running between them where the metal beneath still burns. The pair
/// match left and right, so the crust never lops to one side. More <see cref="Lumps"/> and a larger <see cref="Size"/>
/// thicken it into rock armour down the arm. Also a rock-golem's or a ruin's shoulder growth, by slot.
/// </summary>
public sealed record SlagCrust : IPart
{
    /// <summary>Each lump as (out along the shoulder, up, forward, radius) round the joint, biggest first.</summary>
    private static Vector4[] Heap => [new(0.2f, 1.5f, -0.065f, 0.1f), new(0.27f, 1.46f, -0.02f, 0.06f), new(0.255f,
        1.44f, -0.12f, 0.062f), new(0.17f, 1.57f, -0.05f, 0.055f), new(0.31f, 1.4f, -0.065f, 0.058f)];

    public Seat Seat { get; init; } = Seat.On("upper_arm.L");

    public MaterialSlot Stone { get; init; } = MaterialSlot.Stone;

    /// <summary>The glowing seams.</summary>
    public MaterialSlot Seam { get; init; } = MaterialSlot.Lava;

    /// <summary>How many lumps of the heap are piled on, from the biggest down.</summary>
    public int Lumps { get; init; } = 3;

    /// <summary>Scales the whole heap about the joint.</summary>
    public float Size { get; init; } = 1f;

    /// <summary>Mirrored bind-space offset from the shoulder joint (+X outward, +Y upward).</summary>
    public Vector3 Offset { get; init; }

    public void Attach(UnitBuild u)
    {
        Vector3 joint = new Vector3(0.2f, 1.47f, -0.065f) + Offset;
        Matrix4x4 grow = Matrix4x4.CreateScale(Size, joint);
        foreach (Vector4 lump in Heap.Take(Lumps))
        {
            Seat.Pair(u, Ball(Stone, lump.W, lump.W * 0.85f, lump.W, 10, 6),
                At(lump.X + Offset.X, lump.Y + Offset.Y, lump.Z + Offset.Z) * grow);
        }
        Seat.Pair(u, Tube(Seam,
            [new Vector3(0.15f, 1.52f, -0.02f) + Offset, new Vector3(0.23f, 1.53f, -0.03f) + Offset, new Vector3(0.29f, 1.49f, -0.01f) + Offset],
            0.008f, 5), grow);
        Seat.Pair(u, Tube(Seam,
            [new Vector3(0.2f, 1.45f, -0.15f) + Offset, new Vector3(0.25f, 1.49f, -0.1f) + Offset],
            0.007f, 5), grow);
    }
}
