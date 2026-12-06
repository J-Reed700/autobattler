using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A cape hung from the standard rig's shoulders and cut at <see cref="Hem"/>, weighted down the spine. It flares
/// slowly from the collar; a torn cape ends in ragged strips instead of a trimmed hem. Split into panels, it hangs as
/// that many long strips of cloth side by side down the back, each hemmed on its own, with a slit of background between
/// them.
/// </summary>
public sealed record Cape : IPart
{
    private static string[] Back => ["spine.003", "spine.002", "spine.001", "hips"];

    /// <summary>The fall from collar to floor as (radius, height).</summary>
    private static Vector2[] Fall => [V(0.17f, 1.47f), V(0.2f, 1.3f), V(0.235f, 1.0f), V(0.27f, 0.68f), V(0.3f, 0.34f)];

    private static readonly Vector2 Plan = new(1f, 0.72f);

    private static readonly Matrix4x4 Hang = At(0, 0, -0.035f);

    /// <summary>The slit between two panels, in degrees round the back.</summary>
    private const float Slit = 9f;

    public MaterialSlot Cloth { get; init; } = MaterialSlot.Cloth;

    /// <summary>The collar and the hem.</summary>
    public MaterialSlot Trim { get; init; } = MaterialSlot.Trim;

    /// <summary>How far round the back the cape reaches, in degrees.</summary>
    public float Sweep { get; init; } = 150f;

    /// <summary>
    /// Optional per-panel cloth materials, cycled across <see cref="Panels"/>; defaults to <see cref="Cloth"/>.
    /// </summary>
    public IReadOnlyList<MaterialSlot>? PanelCloths { get; init; }

    /// <summary>
    /// Optional per-panel hem materials, cycled across <see cref="Panels"/>; defaults to <see cref="Trim"/>.
    /// </summary>
    public IReadOnlyList<MaterialSlot>? PanelHems { get; init; }

    /// <summary>
    /// Whether the collar is trimmed. From the three-quarter camera the band shows over one shoulder only, so a cape
    /// with no hem trim can drop it.
    /// </summary>
    public bool Collar { get; init; } = true;

    /// <summary>The height the cape is cut at.</summary>
    public float Hem { get; init; } = 0.34f;

    public bool Torn { get; init; }

    /// <summary>Widens the fall below the collar: above 1 the cape swings out past the shoulders.</summary>
    public float Flare { get; init; } = 1f;

    /// <summary>Extra rearward offset behind the torso; 0 keeps the default hang.</summary>
    public float BackOffset { get; init; }

    /// <summary>Height of the hem trim band in metres; 0.035 keeps the default rim.</summary>
    public float HemHeight { get; init; } = 0.035f;

    /// <summary>How many panels the cape is split into below the collar: one for a whole cape.</summary>
    public int Panels { get; init; } = 1;

    public void Attach(UnitBuild u)
    {
        Vector2[] fall = Fall.Select(p => V(Fall[0].X + ((p.X - Fall[0].X) * Flare), p.Y)).ToArray();
        var profile = fall.TakeWhile(p => p.Y > Hem).ToList();
        int lo = Math.Clamp(profile.Count, 1, fall.Length - 1);
        Vector2 a = fall[lo - 1], b = fall[lo];
        float rim = float.Lerp(a.X, b.X, (a.Y - Hem) / (a.Y - b.Y));
        profile.Add(V(rim, Hem));
        float effectiveSweep = Panels == 1 ? MathF.Min(Sweep, 180f) : Sweep;
        float sweep = (effectiveSweep - (Slit * (Panels - 1))) / Panels;
        for (int k = 0; k < Panels; k++) Panel(u, [.. profile], rim,
            270f + ((k - ((Panels - 1) / 2f)) * (sweep + Slit)), sweep, k);
        if (Collar) u.Soft(Shell(Trim, [V(0.178f, 1.445f), V(0.168f, 1.49f)], 0.016f, effectiveSweep + 10f, Plan, 270f, 14),
            Hang * At(0, 0, -BackOffset), Back);
        if (Torn) Strips(u, rim);
    }

    /// <summary>
    /// One panel of cloth, <paramref name="sweep"/> degrees round the back centred on <paramref name="centre"/>, and
    /// its hem unless the cape is torn.
    /// </summary>
    private void Panel(UnitBuild u, Vector2[] profile, float rim, float centre, float sweep, int index)
    {
        int seg = Math.Max(4, (int)MathF.Round(14f * sweep / Sweep));
        MaterialSlot cloth = PanelCloths is { Count: > 0 } cloths ? cloths[index % cloths.Count] : Cloth;
        MaterialSlot trim = PanelHems is { Count: > 0 } hems ? hems[index % hems.Count] : Trim;
        Matrix4x4 hang = BackOffset == 0f ? Hang : Hang * At(0, 0, -BackOffset);
        u.Soft(Shell(cloth, profile, 0.012f, sweep, Plan, centre, seg), hang, Back);
        if (!Torn) u.Soft(Shell(trim, [V(rim + 0.001f, Hem - 0.005f), V(rim + 0.001f, Hem - 0.005f + HemHeight)],
            0.014f, sweep, Plan, centre, seg), hang, Back);
    }

    private void Strips(UnitBuild u, float rim)
    {
        for (int k = 0; k < 7; k++)
        {
            float t = (195f + (k * 25f)) * MathF.PI / 180f, len = 0.08f + (0.06f * ((k * 5) % 3));
            var strip = Slab(Cloth, 0.01f, 0.003f, V(-0.035f, 0.02f), V(0.035f, 0.02f), V(0.02f, -len), V(0,
                -len * 0.7f), V(-0.025f, -len - 0.02f));
            u.Soft(strip.Moved(Matrix4x4.CreateRotationY((MathF.PI / 2) - t)), At(rim * MathF.Cos(t), Hem + 0.005f,
                (rim * 0.72f * MathF.Sin(t)) - 0.035f - BackOffset), Back);
        }
    }
}
