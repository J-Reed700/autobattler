using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A cylindrical tether-reel drum backpack strapped across the back in <see cref="ViewerFrame.On"/> so both ends
/// project symmetrically on screen: a horizontal drum of <see cref="Drum"/> banded in <see cref="Bands"/> with
/// gunmetal end hubs and a glowing core seam. <see cref="Armour"/> bolts steel side cowls over the ends of the reel
/// for an elite upgrade.
/// </summary>
public sealed record ReelPack : IPart
{
    public string Bone { get; init; } = "spine.003";

    /// <summary>The middle of the drum, in the bone's bind space (Z sets behind-torso depth).</summary>
    public Vector3 Mount { get; init; } = new(0f, 1.44f, -0.22f);

    public float Width { get; init; } = 0.44f;

    public float Radius { get; init; } = 0.1f;

    public MaterialSlot Drum { get; init; } = MaterialSlot.Armor;

    public MaterialSlot Bands { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Hubs { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Glow { get; init; } = MaterialSlot.Lava;

    /// <summary>Steel end-cowl plates added for elite/champion tiers, when set.</summary>
    public MaterialSlot? Armour { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 frame = Rot(0f, 0f, 90f) * ViewerFrame.On(u, Bone, Mount with { Z = 0f }, -Mount.Z);
        u.Rigid(Bone, Cyl(Drum, Radius, Width, 12), frame);
        u.Rigid(Bone, Cyl(Glow, Radius * 1.03f, 0.036f, 12), frame);
        foreach (float side in new[] { -1f, 1f })
        {
            u.Rigid(Bone, Cyl(Bands, Radius * 1.08f, 0.032f, 12), At(0f, side * Width * 0.32f, 0f) * frame);
            u.Rigid(Bone, Cyl(Hubs, Radius * 0.72f, 0.045f, 10), At(0f, side * Width * 0.52f, 0f) * frame);
            if (Armour is { } plate)
            {
                u.Rigid(Bone, Box(plate, Radius * 1.85f, 0.06f, Radius * 1.9f, 0.01f),
                    At(0f, side * Width * 0.45f, 0f) * frame);
            }
        }
    }
}
