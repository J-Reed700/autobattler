using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// An engineer's rig harness: a plate over the front of the chest, from the collarbones to the bottom of the ribs,
/// and a broad strap from each of its top corners over the shoulder and down the back, to where a pack or a crane's
/// housing hangs. The plates are plain: rows of rivets read as dotted lines across the chest at board size.
/// <see cref="Belly"/> adds a second plate over the belly, for a heavier rig, and <see cref="Collar"/> an iron collar round
/// the base of the neck, which parts a beard from a chest of the same value. It bends with the standard rig's spine.
/// </summary>
public sealed record RigHarness : IPart
{
    private static string[] Torso => ["spine.001", "spine.002", "spine.003"];

    private static readonly Vector2 Plan = new(1f, 0.96f);

    /// <summary>The chest plate's fall as (radius, height), bottom of the ribs to the collarbones.</summary>
    private static Vector2[] Chest => [V(0.19f, 1.17f), V(0.203f, 1.27f), V(0.208f, 1.38f), V(0.186f, 1.46f)];

    /// <summary>The left strap's line from the chest plate's top edge over the shoulder and down the back.</summary>
    private static Vector3[] Strap => [new(0.105f, 1.43f, 0.15f), new(0.122f, 1.492f, 0.098f), new(0.133f, 1.526f, 0f), new(0.13f, 1.492f, -0.1f), new(0.12f, 1.4f, -0.165f)];

    public MaterialSlot Plate { get; init; } = MaterialSlot.Armor;

    public MaterialSlot Straps { get; init; } = MaterialSlot.Armor;

    /// <summary>Degrees the chest plate wraps round the front.</summary>
    public float Sweep { get; init; } = 130f;

    /// <summary>A second plate over the belly, when set.</summary>
    public MaterialSlot? Belly { get; init; }

    /// <summary>A collar round the base of the neck, when set.</summary>
    public MaterialSlot? Collar { get; init; }

    public void Attach(UnitBuild u)
    {
        u.Soft(Shell(Plate, Chest, 0.016f, Sweep, Plan, 90f, 14), Id, Torso);
        foreach (float s in new[] { 1f, -1f })
        {
            Vector3[] path = [.. Strap.Select(p => p with { X = p.X * s })];
            u.Soft(Tube(Straps, path, 0.036f, 6, 0.32f, Vector3.UnitZ), Id, "spine.003", "shoulder" + (s > 0 ? ".L" : ".R"));
        }
        if (Collar is { } collar) u.Soft(Shell(collar, [V(0.104f, 1.45f), V(0.096f, 1.475f), V(0.086f, 1.51f)], 0.016f, 360f, Plan, 90f, 16), Id, "spine.003", "neck");
        if (Belly is not { } belly) return;
        u.Soft(Shell(belly, [V(0.17f, 1.03f), V(0.184f, 1.1f), V(0.194f, 1.18f)], 0.016f, Sweep - 10f, Plan, 90f, 14), Id, Torso);
    }
}
