using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// The plate below a breastplate: a belted fauld round the hips, tassets of two overlapping lames hanging over the front and
/// outside of each thigh, only the lower edged in trim, cuisses over the thighs below them, and a cloth tabard strip falling between the legs front and
/// back. The tassets and cuisses ride the thighs, so they swing with the stance.
/// </summary>
public sealed record Tassets : IPart
{
    private static string[] Waist => ["hips", "spine.001"];

    private static readonly Vector2 WaistPlan = new(1f, 0.84f);

    /// <summary>Each tasset lame as (bottom, top, radius), the upper lame lapping over the lower.</summary>
    private static (float Bottom, float Top, float Radius)[] Lames => [(0.83f, 0.96f, 0.124f), (0.72f, 0.85f, 0.118f)];

    public MaterialSlot Plate { get; init; } = MaterialSlot.Armor;

    /// <summary>The lames' edges.</summary>
    public MaterialSlot Trim { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Belt { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>Scales the tasset lames' girth round the thighs: below 1 for a narrower flare over slimmer legs.</summary>
    public float Size { get; init; } = 1f;

    /// <summary>The cloth strip between the legs, when set.</summary>
    public MaterialSlot? Tabard { get; init; } = MaterialSlot.Cloth;

    public void Attach(UnitBuild u)
    {
        u.Soft(Shell(Plate, [V(0.17f, 0.93f), V(0.166f, 0.99f), V(0.16f, 1.03f)], 0.014f, 360f, WaistPlan, 90f, 20), At(0, 0, -0.012f), Waist);
        u.Soft(Shell(Belt, [V(0.168f, 0.985f), V(0.163f, 1.025f)], 0.016f, 360f, WaistPlan, 90f, 20), At(0, 0, -0.012f), Waist);
        Matrix4x4 thigh = At(0.089f, 0, 0.004f);
        foreach (var (bottom, top, girth) in Lames) u.Pair("thigh.L", Shell(Plate, [V((girth * Size) + 0.006f, bottom), V(girth * Size, top)], 0.012f, 150f, null, 55f, 14), thigh);
        var (hem, _, last) = Lames[^1];
        u.Pair("thigh.L", Shell(Trim, [V((last * Size) + 0.008f, hem - 0.004f), V((last * Size) + 0.007f, hem + 0.014f)], 0.012f, 150f, null, 55f, 14), thigh);
        u.Pair("thigh.L", Shell(Plate, [V(0.094f, 0.57f), V(0.104f, 0.66f), V(0.106f, 0.74f)], 0.012f, 200f, null, 80f, 14), thigh);
        if (Tabard is { } cloth) Strips(u, cloth);
    }

    /// <summary>The tabard: a strip hung from the belt in front and one behind, each narrowing to a squared hem.</summary>
    private void Strips(UnitBuild u, MaterialSlot cloth)
    {
        Shape strip = Slab(cloth, 0.012f, 0.003f, V(-0.075f, 0), V(0.075f, 0), V(0.064f, -0.42f), V(-0.064f, -0.42f));
        Shape hem = Slab(Trim, 0.016f, 0.003f, V(-0.066f, -0.395f), V(0.066f, -0.395f), V(0.064f, -0.425f), V(-0.064f, -0.425f));
        string[] legs = ["hips", "thigh.L", "thigh.R"];
        u.Soft(strip, Rot(-6) * At(0, 0.995f, 0.145f), legs);
        u.Soft(hem, Rot(-6) * At(0, 0.995f, 0.145f), legs);
        u.Soft(strip, Rot(6, 180) * At(0, 0.995f, -0.155f), legs);
    }
}
