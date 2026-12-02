using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A gold solar gorget collar worn round the upper chest and neck base, finished with a stepped lower rim and
/// central solar clasp.
/// </summary>
public sealed record SolarGorget : IPart
{
    public MaterialSlot Metal { get; init; } = MaterialSlot.Gold;

    public MaterialSlot Trim { get; init; } = MaterialSlot.Trim;

    public void Attach(UnitBuild u)
    {
        Vector2 plan = new(1f, 0.92f);
        u.Soft(Shell(Metal, [V(0.188f, 1.425f), V(0.158f, 1.485f), V(0.12f, 1.535f)], 0.022f, 360f, plan, 90f, 18),
            At(0f, 0f, -0.01f), "spine.003", "neck");
        u.Soft(Shell(Trim, [V(0.194f, 1.412f), V(0.19f, 1.434f)], 0.016f, 200f, plan, 90f, 14),
            At(0f, 0f, -0.01f), "spine.003");
    }
}
