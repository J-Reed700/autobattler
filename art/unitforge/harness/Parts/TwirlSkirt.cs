using System.Numerics;
using PixelForge.Sdf;

/// <summary>
/// A robe's skirt caught mid-twirl, drawn in the unit's stance: layers of cloth bell out from the waist, each hem rolling
/// in waves round the legs, the outer layers shorter so the ones beneath show at the hem, and a sash round the waist.
/// The skirt hangs straight down whatever the hips do, as a spinning skirt does.
/// </summary>
public sealed record TwirlSkirt : IPart
{
    private const int Columns = 48, Rows = 6;

    public string Bone { get; init; } = "hips";

    /// <summary>The waist's centre, in the bone's bind space.</summary>
    public Vector3 Waist { get; init; } = new(0, 1f, 0);

    /// <summary>The waist's half-width and half-depth.</summary>
    public Vector2 WaistSize { get; init; } = new(0.16f, 0.12f);

    /// <summary>Each layer's material, outermost first.</summary>
    public IReadOnlyList<MaterialSlot> Layers { get; init; } = [MaterialSlot.Cloth];

    /// <summary>How far below the waist the outermost layer's hem hangs; each layer beneath hangs a step lower.</summary>
    public float Drop { get; init; } = 0.5f;

    /// <summary>How much lower each layer beneath hangs than the one over it.</summary>
    public float Step { get; init; } = 0.1f;

    /// <summary>How far out from the waist the hem flares.</summary>
    public float Flare { get; init; } = 0.24f;

    /// <summary>How many waves roll round the hem.</summary>
    public int Waves { get; init; } = 5;

    /// <summary>How far each wave lifts and drops the hem.</summary>
    public float Swell { get; init; } = 0.05f;

    /// <summary>When set, a sash of this material binds the waist.</summary>
    public MaterialSlot? Sash { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 place = LimbFrame.FromStance(u, Bone);
        Matrix4x4.Invert(place, out Matrix4x4 posed);
        Vector3 waist = Vector3.Transform(Waist, posed);
        for (int k = Layers.Count - 1; k >= 0; k--)
        {
            float drop = Drop + (Step * k), flare = Flare + (Step * k * 0.5f), phase = k * 0.5f;
            u.Rigid(Bone, Drape.Sheet(Layers[k], Bell(waist, drop, flare, phase)), place);
        }
        if (Sash is { } sash)
        {
            u.Rigid(Bone, Kit.Shell(sash, [new(WaistSize.X + 0.012f, Waist.Y - 0.05f), new(WaistSize.X + 0.008f, Waist.Y + 0.03f)], 0.016f, 360f, new(1f, WaistSize.Y / WaistSize.X), 90f, 20), Matrix4x4.Identity);
        }
    }

    /// <summary>
    /// One layer's surface round <paramref name="waist"/>: rows from the waist down to a hem
    /// <paramref name="drop"/> below it, belling out by <paramref name="flare"/>, the hem's waves turned by
    /// <paramref name="phase"/> (a share of one wave) so layers don't wave in step.
    /// </summary>
    private Vector3[][] Bell(Vector3 waist, float drop, float flare, float phase) =>
        Enumerable.Range(0, Rows).Select(r => r / (Rows - 1f)).Select(v =>
            Enumerable.Range(0, Columns + 1).Select(c => c * MathF.Tau / Columns).Select(a =>
            {
                float wave = MathF.Sin((a * Waves) + (phase * MathF.Tau)), bell = flare * v * v;
                float x = (WaistSize.X + bell) * MathF.Cos(a), z = (WaistSize.Y + bell) * MathF.Sin(a);
                return waist + new Vector3(x, -(drop * v) + (Swell * wave * v * v), z);
            }).ToArray()).ToArray();
}
