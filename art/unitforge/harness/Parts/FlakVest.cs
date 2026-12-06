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
        [V(0.190f, 1.00f), V(0.206f, 1.12f), V(0.218f, 1.26f), V(0.224f, 1.38f), V(0.198f, 1.46f), V(0.142f, 1.50f)];

    private static readonly Vector2 Plan = new(1.10f, 1.04f);

    public MaterialSlot Vest { get; init; } = MaterialSlot.Plate;

    /// <summary>The waist belt, collar edge and front pouches.</summary>
    public MaterialSlot Gear { get; init; } = MaterialSlot.Hide;

    /// <summary>An extra ballistic chest plate over the front of the vest, when set.</summary>
    public MaterialSlot? Armor { get; init; }

    /// <summary>Widens the vest round the spine for thicker builds.</summary>
    public float Girth { get; init; } = 1f;

    /// <summary>Horizontal width multiplier for slimmer torsos without shrinking front-to-back depth.</summary>
    public float Width { get; init; } = 1f;

    /// <summary>Adds two front utility pouches along the belt.</summary>
    public bool Pouches { get; init; } = true;

    /// <summary>
    /// Adds the vest's own waist belt; set false when worn with a separate belt such as <see cref="ToolBelt"/>.
    /// </summary>
    public bool Belt { get; init; } = true;

    public void Attach(UnitBuild u)
    {
        Matrix4x4 wide = Matrix4x4.CreateScale(Girth * Width, 1f, Girth) * At(0, 0, -0.012f);
        u.Soft(Shell(Vest, Fall, 0.024f, 360f, Plan, 90f, 22), wide, Torso);
        u.Soft(Shell(Gear, [V(0.138f, 1.485f), V(0.130f, 1.545f)], 0.018f, 260f, Plan, 270f, 16), wide, "spine.003");
        if (Belt)
        {
            u.Rigid("hips", Shell(Gear, [V(0.198f, 0.985f), V(0.200f, 1.055f)], 0.022f, 360f, Plan, 90f, 20), wide);
        }
        if (Pouches)
        {
            u.Pair("hips", Box(Gear, 0.078f, 0.085f, 0.060f, 0.01f), At(0.108f, 1.045f, 0.215f) * wide);
        }
        if (Armor is { } plate)
        {
            const float off = 0.036f;
            Vector2[] chest =
            [
                V(0.206f + off, 1.15f), V(0.218f + off, 1.26f), V(0.224f + off, 1.36f), V(0.210f + off, 1.42f),
            ];
            u.Soft(Shell(plate, chest, 0.018f, 108f, Plan, 90f, 16), wide, Torso);
            u.Soft(Shell(Gear, [V(0.206f + off + 0.008f, 1.138f), V(0.206f + off + 0.008f, 1.162f)],
                0.014f, 108f, Plan, 90f, 16), wide, Torso);
            u.Soft(Shell(Gear, [V(0.210f + off + 0.008f, 1.408f), V(0.210f + off + 0.008f, 1.430f)],
                0.014f, 108f, Plan, 90f, 16), wide, Torso);
        }
    }
}
