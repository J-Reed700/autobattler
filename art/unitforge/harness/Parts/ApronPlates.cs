using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// Overlapping bevelled apron plates hung from the chest or waist down over the pelvis and thighs, skinned to the
/// spine and legs so the skirt hangs outside the legs. Elite units widen and thicken the plates into heavy
/// lamellar armour with a buckled waist belt.
/// </summary>
public sealed record ApronPlates : IPart
{
    private static string[] ChestBones => ["spine.003", "spine.002", "spine.001"];

    private static string[] Skirt => ["hips", "thigh.L", "thigh.R"];

    public MaterialSlot Plate { get; init; } = MaterialSlot.Armor;

    public MaterialSlot Belt { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Buckle { get; init; } = MaterialSlot.Trim;

    /// <summary>Includes the upper chest bib plates when true; false attaches belt and skirt plates only.</summary>
    public bool Chest { get; init; } = true;

    /// <summary>Extra outward radius offset for fitting cleanly outside a wide long coat.</summary>
    public float Radius { get; init; }

    /// <summary>Thickens and widens the plates into layered lamellar armour.</summary>
    public bool Lamellar { get; init; }

    public void Attach(UnitBuild u)
    {
        Vector2 plan = new(1f, 0.9f);
        float chestSweep = Lamellar ? 96f : 82f, skirtSweep = Lamellar ? 132f : 106f;
        float thick = Lamellar ? 0.018f : 0.014f;
        if (Chest) AttachChest(u, plan, chestSweep, thick);
        u.Rigid("hips", Shell(Belt, [V(0.214f + Radius, 0.985f), V(0.214f + Radius, 1.045f)],
            0.02f, 360f, plan, 90f, 18), At(0, 0, 0.002f));
        u.Rigid("hips", Box(Buckle, 0.062f, 0.056f, 0.026f, 0.006f), At(0, 1.015f, 0.194f + (Radius * plan.Y)));
        for (int k = 0; k < 4; k++)
        {
            float top = 0.995f - (k * 0.095f), bot = top - 0.115f;
            float r = 0.202f + Radius + (k * 0.015f) + (Lamellar ? 0.018f : 0f);
            u.Soft(Shell(Plate, [V(r + 0.018f, bot), V(r, top)], thick, skirtSweep, plan, 90f, 14),
                At(0, 0, 0.002f), Skirt);
        }
        if (Lamellar)
        {
            u.Soft(Shell(Belt, [V(0.264f + Radius, 0.592f), V(0.262f + Radius, 0.624f)],
                0.018f, skirtSweep, plan, 90f, 14), At(0, 0, 0.002f), Skirt);
        }
    }

    private void AttachChest(UnitBuild u, Vector2 plan, float sweep, float thick)
    {
        for (int k = 0; k < 2; k++)
        {
            float top = 1.28f - (k * 0.115f), bot = top - 0.135f;
            float r = 0.205f + Radius + (k * 0.008f) + (Lamellar ? 0.012f : 0f);
            u.Soft(Shell(Plate, [V(r + 0.016f, bot), V(r, top)], thick, sweep, plan, 90f, 12),
                At(0, 0, 0.006f), ChestBones);
        }
    }
}
