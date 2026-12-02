using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>A short shoulder capelet closed all round and edged at the hem, on the standard rig's upper chest.</summary>
public sealed record Capelet : IPart
{
    private static readonly Vector2 Plan = new(1f, 0.74f);

    public MaterialSlot Cloth { get; init; } = MaterialSlot.Cloth;

    public MaterialSlot Trim { get; init; } = MaterialSlot.Trim;

    public void Attach(UnitBuild u)
    {
        Vector2[] fall = [V(0.25f, 1.27f), V(0.235f, 1.38f), V(0.2f, 1.47f), V(0.13f, 1.53f)];
        u.Rigid("spine.003", Shell(Cloth, fall, 0.014f, 360f, Plan, 270f, 18), At(0, 0, -0.02f));
        u.Rigid("spine.003", Shell(Trim, [V(0.252f, 1.262f), V(0.252f, 1.29f)], 0.014f, 360f, Plan, 270f, 18), At(0, 0, -0.02f));
    }
}
