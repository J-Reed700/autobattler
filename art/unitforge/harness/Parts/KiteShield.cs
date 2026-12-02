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
        u.Rigid(Arm, Stars.Rose(Rays, RayCount, Width * 0.34f, 0.018f, 0.85f, 0.44f), sun);
        u.Rigid(Arm, Dome(Boss, Width * 0.13f, 0.032f, seg: 14).Moved(Rot(90f)), At(0f, 0f, 0.006f) * sun);
    }
}
