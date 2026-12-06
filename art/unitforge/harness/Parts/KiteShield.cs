using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A tall sunburst kite shield strapped to a forearm and stood upright in the stance: a bevelled white kite board
/// in a contrasting rim with a glowing energy sun boss and radiating brass sun rays.
/// </summary>
public sealed record KiteShield : IPart
{
    public string Arm { get; init; } = "forearm.L";

    public Vector3 Mount { get; init; } = new(0.68f, 1.441f, -0.068f);

    public Vector3 Face { get; init; } = new(0.32f, 0f, 1f);

    public float Width { get; init; } = 0.48f;

    public float Height { get; init; } = 0.88f;

    public float Depth { get; init; } = 0.032f;

    public float Standoff { get; init; } = 0.13f;

    public MaterialSlot Board { get; init; } = MaterialSlot.Plate;

    public MaterialSlot Rim { get; init; } = MaterialSlot.Armor;

    public MaterialSlot Rays { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Boss { get; init; } = MaterialSlot.Energy;

    public int RayCount { get; init; } = 8;

    public void Attach(UnitBuild u)
    {
        Hands.Curl(u, Arm.Replace("forearm", "hand", StringComparison.Ordinal), 75f);
        Matrix4x4 board = At(-0.025f, -0.1f, Standoff) * LimbFrame.Square(u, Arm, Mount, Face, Vector3.UnitY);
        float hw = Width * 0.5f, top = Height * 0.38f, sh = Height * 0.24f, bot = -Height * 0.62f;
        Vector2[] kite =
        [
            V(-hw * 0.65f, top), V(hw * 0.65f, top), V(hw, sh), V(hw * 0.62f, -Height * 0.18f),
            V(0f, bot), V(-hw * 0.62f, -Height * 0.18f), V(-hw, sh),
        ];
        u.Rigid(Arm, Slab(Rim, Depth * 1.25f, 0.008f, kite), board);
        Vector2[] inner = [.. kite.Select(p => p * 0.86f)];
        u.Rigid(Arm, Slab(Board, Depth, 0.006f, inner), At(0f, 0f, Depth * 0.4f) * board);
        AttachSun(u, At(0f, Height * 0.06f, Depth * 0.92f) * board);
    }

    private void AttachSun(UnitBuild u, Matrix4x4 sun)
    {
        float rOuter = Width * 0.20f, rInner = Width * 0.135f;
        Vector2[] bezel = [.. Enumerable.Range(0, 24).Select(k =>
        {
            float a = MathF.Tau * k / 24f;
            return V(rOuter * MathF.Cos(a), rOuter * MathF.Sin(a));
        })];
        u.Rigid(Arm, Shape.Inlay(Rays, bezel, 0.008f), sun);
        // Four bold cardinal solar cross arms — clean geometric inlay with zero sub-pixel diagonal squiggles.
        float armLen = Width * 0.32f, armW = Width * 0.048f, tipW = Width * 0.018f;
        for (int k = 0; k < 4; k++)
        {
            float a = k * MathF.PI * 0.5f;
            Shape ray = Shape.Inlay(Rays, [V(-armW, rInner * 0.7f), V(armW, rInner * 0.7f), V(tipW, armLen), V(-tipW, armLen)], 0.008f);
            u.Rigid(Arm, ray.Moved(Matrix4x4.CreateRotationZ(a)), sun);
        }
        u.Rigid(Arm, Dome(Boss, rInner, 0.032f, seg: 16).Moved(Rot(90f)), At(0f, 0f, 0.008f) * sun);
    }
}
