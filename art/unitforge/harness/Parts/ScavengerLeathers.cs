using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// Scavenged leathers over a bare chest: a belt with a buckle, a ragged loincloth and bracers. A vest or straps laid
/// over a hunched torso sink in and out of its skin and break into blotches, so the chest stays bare.
/// </summary>
public sealed record ScavengerLeathers : IPart
{
    private static string[] Waist => ["hips", "thigh.L", "thigh.R"];

    public MaterialSlot Leather { get; init; } = MaterialSlot.Hide;

    /// <summary>The loincloth.</summary>
    public MaterialSlot Rag { get; init; } = MaterialSlot.Plinth;

    public MaterialSlot Buckle { get; init; } = MaterialSlot.Trim;

    public void Attach(UnitBuild u)
    {
        u.Soft(Shell(Rag, [V(0.14f, 0.78f), V(0.15f, 0.9f), V(0.14f, 1.02f)], 0.012f, 360f, new(1f, 0.85f), 90f, 16), Id, Waist);
        Shape strip = Slab(Rag, 0.008f, 0.002f, V(-0.05f, 0), V(0.05f, 0), V(0.04f, -0.14f), V(0.0f, -0.1f), V(-0.04f, -0.16f));
        u.Soft(strip, At(0, 0.8f, 0.12f), Waist);
        u.Rigid("hips", Shell(Leather, [V(0.15f, 0.98f), V(0.145f, 1.03f)], 0.018f, 360f, new(1f, 0.85f), 90f, 16), Id);
        u.Rigid("hips", Box(Buckle, 0.05f, 0.045f, 0.02f, 0.006f), At(0, 1.005f, 0.13f));
        u.Pair("forearm.L", Cyl(Leather, 0.052f, 0.13f, 8).Moved(Rot(0, 0, 90)), At(0.64f, 1.44f, -0.07f));
    }
}
