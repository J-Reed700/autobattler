using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A boxy tactical flak vest over the torso, with a raised collar, broad waist belt, front ammo pouches, and an
/// optional ballistic chest plackart for elite variants. Bends with the standard rig's spine.
/// </summary>
public sealed record FlakVest : IPart
{
    private static string[] Torso => ["spine.001", "spine.002", "spine.003"];

    private static Vector2[] Fall =>
        [V(0.172f, 1.01f), V(0.19f, 1.12f), V(0.204f, 1.26f), V(0.212f, 1.38f), V(0.186f, 1.46f), V(0.135f, 1.5f)];

    private static readonly Vector2 Plan = new(1.04f, 0.94f);

    public MaterialSlot Vest { get; init; } = MaterialSlot.Plate;

    /// <summary>The waist belt, collar edge and front pouches.</summary>
    public MaterialSlot Gear { get; init; } = MaterialSlot.Hide;

    /// <summary>An extra ballistic chest plate over the front of the vest, when set.</summary>
    public MaterialSlot? Armor { get; init; }

    /// <summary>Widens the vest round the spine for thicker builds.</summary>
    public float Girth { get; init; } = 1f;

    /// <summary>Adds two front utility pouches along the belt.</summary>
    public bool Pouches { get; init; } = true;

    /// <summary>
    /// Adds the vest's own waist belt; set false when worn with a separate belt such as <see cref="ToolBelt"/>.
    /// </summary>
    public bool Belt { get; init; } = true;

    public void Attach(UnitBuild u)
    {
        Matrix4x4 wide = Matrix4x4.CreateScale(Girth, 1f, Girth) * At(0, 0, -0.012f);
        u.Soft(Shell(Vest, Fall, 0.022f, 360f, Plan, 90f, 20), wide, Torso);
        u.Soft(Shell(Gear, [V(0.132f, 1.485f), V(0.124f, 1.545f)], 0.016f, 260f, Plan, 270f, 16), wide, "spine.003");
        if (Belt)
        {
            u.Rigid("hips", Shell(Gear, [V(0.184f, 0.985f), V(0.186f, 1.055f)], 0.02f, 360f, Plan, 90f, 18), wide);
        }
        if (Pouches)
        {
            u.Pair("hips", Box(Gear, 0.078f, 0.09f, 0.054f, 0.01f), At(0.096f, 1.045f, 0.172f) * wide);
        }
        if (Armor is { } plate)
        {
            const float off = 0.022f;
            Vector2[] chest =
            [
                V(0.19f + off, 1.13f), V(0.204f + off, 1.24f), V(0.212f + off, 1.35f), V(0.196f + off, 1.4f),
            ];
            u.Soft(Shell(plate, chest, 0.018f, 92f, Plan, 90f, 12), wide, Torso);
            u.Soft(Shell(Gear, [V(0.19f + off + 0.005f, 1.118f), V(0.19f + off + 0.005f, 1.142f)],
                0.012f, 92f, Plan, 90f, 12), wide, Torso);
            u.Soft(Shell(Gear, [V(0.196f + off + 0.005f, 1.388f), V(0.196f + off + 0.005f, 1.41f)],
                0.012f, 92f, Plan, 90f, 12), wide, Torso);
        }
    }
}
