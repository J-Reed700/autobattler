using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// Heavy forge gauntlets: an iron cuff on each forearm that flares wide toward the elbow, rimmed in gold, and a plate over
/// the back of each hand. The flare is what reads at token size, so it is drawn broad; the fingers stay the hands' own.
/// </summary>
public sealed record SmithGauntlets : IPart
{
    /// <summary>The cuff's profile as (radius, distance up the forearm from the wrist), sized for the unscaled arm.</summary>
    private static Vector2[] Cuff => [V(0.05f, -0.012f), V(0.054f, 0.05f), V(0.066f, 0.11f), V(0.086f, 0.15f)];

    public MaterialSlot Iron { get; init; } = MaterialSlot.Plate;

    public MaterialSlot Rim { get; init; } = MaterialSlot.Trim;

    public void Attach(UnitBuild u)
    {
        var wrist = Rot(0, 0, 90) * At(0.735f, 1.441f, -0.068f);
        u.Pair("forearm.L", Shell(Iron, Cuff, 0.012f, 360f, null, 90f, 14), wrist);
        u.Pair("forearm.L", Shell(Rim, [V(0.086f, 0.14f), V(0.091f, 0.158f)], 0.01f, 360f, null, 90f, 14), wrist);
        u.Pair("hand.L", Box(Iron, 0.07f, 0.014f, 0.072f, 0.005f), At(0.792f, 1.468f, -0.066f));
    }
}
