using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>A breastplate covering chest and belly, edged at the waist and the collar, bending with the standard rig's spine.</summary>
public sealed record Cuirass : IPart
{
    private static string[] Torso => ["spine.001", "spine.002", "spine.003"];

    public MaterialSlot Plate { get; init; } = MaterialSlot.Armor;

    public MaterialSlot Trim { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>The plate's width across the chest against its depth: below 1 for a lean figure.</summary>
    public float Width { get; init; } = 1f;

    /// <summary>When set, a broad belt of this material over the plate's waist, standing proud of it: a gilt belt under crossed straps reads where the thin waist edge breaks into pieces.</summary>
    public MaterialSlot? Belt { get; init; }

    public void Attach(UnitBuild u)
    {
        Vector2 plan = new(Width, 0.96f);
        u.Soft(Shell(Plate, [V(0.162f, 1.04f), V(0.186f, 1.14f), V(0.194f, 1.27f), V(0.2f, 1.39f), V(0.176f, 1.47f)], 0.018f, 190f, plan, 90f, 16), Id, Torso);
        u.Soft(Shell(Trim, [V(0.165f, 1.03f), V(0.167f, 1.06f)], 0.014f, 190f, plan, 90f, 16), Id, Torso);
        if (Belt is { } belt) u.Soft(Shell(belt, [V(0.172f, 1.01f), V(0.187f, 1.11f)], 0.014f, 190f, plan, 90f, 16), Id, Torso);
        u.Soft(Shell(Trim, [V(0.178f, 1.455f), V(0.17f, 1.48f)], 0.014f, 190f, plan, 90f, 16), Id, Torso);
    }
}
