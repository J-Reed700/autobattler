using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// Heavy leg armour for the standard rig, the same on both legs: a belt, a stack of overlapping box plates hanging down the
/// front of each thigh over the same drop whatever their number, the lowest edged in <see cref="Edge"/>, and a sabaton
/// boxing each foot with a capped toe. Few tall plates read as plate at board size; many short ones as a run of lines.
/// </summary>
public sealed record BoxTassets : IPart
{
    public MaterialSlot Plate { get; init; } = MaterialSlot.Armor;

    /// <summary>The lowest plate's edge and the sabatons' toe caps.</summary>
    public MaterialSlot Edge { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Belt { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>The number of plates in each stack.</summary>
    public int Lames { get; init; } = 2;

    /// <summary>Width multiplier for thigh plate sizing on bulky/scaled rigs.</summary>
    public float Width { get; init; } = 1f;

    /// <summary>Horizontal outward offset adjustment for thigh plates.</summary>
    public float Offset { get; init; }

    public void Attach(UnitBuild u)
    {
        u.Rigid("hips", Shell(Belt, [V(0.19f, 0.95f), V(0.188f, 1.01f)], 0.02f, 360f, new(1f, 0.8f), 90f, 18), Id);
        const float Top = 0.968f, Drop = 0.3f, Lap = 0.035f;
        float step = Drop / Lames, tall = step + Lap;
        for (int k = 0; k < Lames; k++)
        {
            float y = Top - (tall / 2f) - (k * step), w = (0.18f - (k * 0.008f)) * Width;
            Matrix4x4 lame = Rot(-10f, 0, -5f) * At(0.105f + Offset, y, 0.09f + (k * 0.012f));
            u.Pair("thigh.L", Box(Plate, w, tall, 0.028f, 0.01f), lame);
            if (k == Lames - 1) u.Pair("thigh.L", Box(Edge, w + 0.006f, 0.024f, 0.032f, 0.006f), At(0, 0.012f - (tall / 2f), 0.002f) * lame);
        }
        u.Pair("foot.L", Box(Plate, 0.13f, 0.085f, 0.245f, 0.03f), Rot(-14) * At(0.089f, 0.07f, 0.05f));
        u.Pair("toe.L", Box(Edge, 0.122f, 0.06f, 0.115f, 0.026f), Rot(-24) * At(0.089f, 0.02f, 0.19f));
    }
}
