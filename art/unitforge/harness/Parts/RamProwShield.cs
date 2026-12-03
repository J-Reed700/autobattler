using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A wedge ram-prow shield gripped by <see cref="Hand"/> and braced across the leading arm in
/// <see cref="LimbFrame.Square"/> so thickened arm bones never skew it: a sloped wedge plate tapering forward to an
/// armoured ram nose pointing toward the enemy, marked with a forward-pointing racing chevron.
/// <see cref="Reinforced"/> bolts a contrasting heavy ram nose and trailing brace bar; <see cref="EdgeGlow"/> lights
/// the leading ram edge for champion tiers.
/// </summary>
public sealed record RamProwShield : IPart
{
    public string Hand { get; init; } = "hand.R";

    /// <summary>
    /// Where the shield's outer face looks in the stance (level): angled forward-left toward the enemy.
    /// </summary>
    public Vector3 Face { get; init; } = new(-0.54f, 0f, 0.84f);

    /// <summary>The shield's vertical height at its rear shoulder edge, in metres.</summary>
    public float Height { get; init; } = 0.62f;

    /// <summary>How far the wedge nose juts ahead of its rear edge toward the enemy, in metres.</summary>
    public float Length { get; init; } = 0.44f;

    public MaterialSlot Plate { get; init; } = MaterialSlot.Plate;

    public MaterialSlot Armor { get; init; } = MaterialSlot.Armor;

    public MaterialSlot Trim { get; init; } = MaterialSlot.Trim;

    public MaterialSlot GripSlot { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>Extra riveted ram nose and trailing brace bar, when set (elite upgrade).</summary>
    public MaterialSlot? Reinforced { get; init; }

    /// <summary>Glowing ram edge along the leading prow nose, when set (champion upgrade).</summary>
    public MaterialSlot? EdgeGlow { get; init; }

    public void Attach(UnitBuild u)
    {
        Vector3 face = Vector3.Normalize(Face with { Y = 0f });
        Hands.Curl(u, Hand, 75f);
        Vector3 grip = Vector3.Lerp(u.Rig.Head[u.Rig[Hand]], u.Rig.Head[u.Rig[$"f_middle.01{Hand[^2..]}"]], 0.5f);
        Matrix4x4 frame = LimbFrame.Square(u, Hand, grip, face, Vector3.UnitY);
        u.Rigid(Hand, Cyl(GripSlot, 0.015f, 0.16f, 8), frame);

        Matrix4x4 board = At(0.082f, 0.03f, 0.075f) * frame;
        AttachWedge(u, board);
        AttachProwUpgrades(u, board);
    }

    private void AttachWedge(UnitBuild u, Matrix4x4 board)
    {
        float h = Height / 2f, fwd = -Length * 0.55f, aft = Length * 0.45f;
        Vector2[] body =
        [
            V(aft, -h * 0.88f), V(aft * 0.3f, -h), V(fwd * 0.55f, -h * 0.56f), V(fwd, -h * 0.16f),
            V(fwd, h * 0.16f), V(fwd * 0.55f, h * 0.56f), V(aft * 0.3f, h), V(aft, h * 0.88f),
        ];
        Vector2[] backing =
        [
            V(aft + 0.02f, -h * 0.94f), V(aft * 0.25f, -h * 1.04f), V(fwd * 0.4f, -h * 0.66f),
            V(fwd - 0.025f, -h * 0.22f), V(fwd - 0.025f, h * 0.22f), V(fwd * 0.4f, h * 0.66f),
            V(aft * 0.25f, h * 1.04f), V(aft + 0.02f, h * 0.94f),
        ];
        Vector2[] chevron =
        [
            V(aft * 0.68f, -h * 0.48f), V(aft * 0.34f, -h * 0.48f), V(fwd * 0.18f, 0f),
            V(aft * 0.34f, h * 0.48f), V(aft * 0.68f, h * 0.48f), V(aft * 0.1f, 0f),
        ];
        u.Rigid(Hand, Slab(Plate, 0.04f, 0.01f, body), board);
        u.Rigid(Hand, Slab(Armor, 0.036f, 0.008f, backing), At(0f, 0f, -0.024f) * board);
        u.Rigid(Hand, Slab(Trim, 0.02f, 0.003f, chevron), At(0f, 0f, 0.018f) * board);
    }

    private void AttachProwUpgrades(UnitBuild u, Matrix4x4 board)
    {
        float h = Height / 2f, fwd = -Length * 0.55f, aft = Length * 0.45f;
        if (Reinforced is { } ram)
        {
            Vector2[] ramCap =
            [
                V(fwd * 0.34f, -h * 0.62f), V(fwd - 0.065f, -h * 0.28f),
                V(fwd - 0.065f, h * 0.28f), V(fwd * 0.34f, h * 0.62f),
            ];
            u.Rigid(Hand, Slab(ram, 0.062f, 0.01f, ramCap), At(0f, 0f, 0.002f) * board);
            u.Rigid(Hand, Box(ram, 0.046f, h * 0.96f, 0.062f, 0.008f), At(aft * 0.86f, 0f, 0.002f) * board);
            u.Rigid(Hand, Box(Trim, 0.052f, h * 0.24f, 0.068f, 0.005f), At(aft * 0.86f, 0f, 0.002f) * board);
        }
        if (EdgeGlow is { } glow)
        {
            Vector2[] blade =
            [
                V(fwd - 0.03f, -h * 0.34f), V(fwd - 0.135f, -h * 0.16f),
                V(fwd - 0.135f, h * 0.16f), V(fwd - 0.03f, h * 0.34f),
            ];
            u.Rigid(Hand, Slab(glow, 0.044f, 0.006f, blade), At(0f, 0f, 0.002f) * board);
        }
    }
}
