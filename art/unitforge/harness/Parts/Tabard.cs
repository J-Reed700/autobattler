using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A knight's tabard on the standard rig: a cloth panel hung front and back from the collar (or from <see cref="Top"/>,
/// the waist for one worn under a breastplate) to <see cref="Hem"/>, open at the sides so the legs show, edged at the
/// hem and bending with the legs. <see cref="Belt"/> cinches it, <see cref="Star"/> sets the faction's four-point star
/// on the front, and <see cref="Plated"/> stacks overlapping plates down the front of the skirt, for an armoured rank.
/// </summary>
public sealed record Tabard : IPart
{
    /// <summary>How high on the panel the star sits.</summary>
    private const float StarHeight = 0.86f;

    private static string[] Hang => ["spine.003", "spine.002", "spine.001", "hips", "thigh.L", "thigh.R"];

    /// <summary>
    /// The panel's fall as (radius, height), hem to collar; the hem point is cut to <see cref="Hem"/>.
    /// </summary>
    private static Vector2[] Fall => [V(0.2f, 0.3f), V(0.195f, 0.6f), V(0.186f, 0.85f), V(0.176f, 1.04f), V(0.18f,
        1.2f), V(0.2f, 1.36f), V(0.172f, 1.47f)];

    public MaterialSlot Cloth { get; init; } = MaterialSlot.Cloth;

    /// <summary>The hem band, and the star.</summary>
    public MaterialSlot Trim { get; init; } = MaterialSlot.Trim;

    /// <summary>The belt round the waist, or none for a tabard hung under a breastplate.</summary>
    public MaterialSlot? Belt { get; init; } = MaterialSlot.Hide;

    /// <summary>The height the panels are cut at.</summary>
    public float Hem { get; init; } = 0.44f;

    /// <summary>The height the panels hang from: the collar by default, the belt for an apron or a skirt.</summary>
    public float Top { get; init; } = 1.47f;

    /// <summary>How far round the body each panel wraps, in degrees.</summary>
    public float Sweep { get; init; } = 72f;

    /// <summary>
    /// The body's depth front to back against its width: deeper to hang clear of a breastplate's skirt.
    /// </summary>
    public float Depth { get; init; } = 0.74f;

    /// <summary>Whether the front panel carries the faction's four-point star.</summary>
    public bool Star { get; init; }

    /// <summary>When set, overlapping plates of this material down the front of the skirt.</summary>
    public MaterialSlot? Plated { get; init; }

    public void Attach(UnitBuild u)
    {
        Vector2[] fall = Cut();
        if (Belt is null && Top <= 1.05f && fall.Length >= 2)
        {
            fall[^1] = V(fall[^1].X * 0.82f, fall[^1].Y);
        }
        Vector2 plan = new(1f, Depth), hem = fall[0];
        int seg = Math.Max(8, (int)MathF.Ceiling(Sweep / 10f));
        foreach (float centre in new[] { 90f, 270f })
        {
            u.Soft(Shell(Cloth, fall, 0.012f, Sweep, plan, centre, seg), Id, Hang);
            u.Soft(Shell(Trim, [V(hem.X + 0.002f, hem.Y - 0.004f), V(hem.X + 0.001f, hem.Y + 0.032f)], 0.014f,
                Sweep + 2f, plan, centre, seg), Id, Hang);
        }
        if (Belt is { } belt) u.Rigid("hips", Shell(belt, [V(0.186f, 0.99f), V(0.184f, 1.05f)], 0.022f, 360f,
            new(1f, MathF.Max(0.84f, Depth + 0.06f)), 90f, 22), Id);
        if (Star)
        {
            float starZ = Plated is not null ? (0.204f * Depth) + 0.014f : (Along(StarHeight).X * Depth) + 0.008f;
            u.Soft(Stars.FourPoint(Trim, 0.075f, 0.012f, 0.34f), At(0, StarHeight, starZ), Hang);
        }
        if (Plated is { } plate) Plates(u, plate, plan);
    }

    /// <summary>
    /// The fall cut at the hem and at the top: every point between them, and the radius where each cut falls.
    /// </summary>
    private Vector2[] Cut() => [Along(Hem), .. Fall.Where(p => p.Y > Hem && p.Y < Top), Along(Top)];

    /// <summary>The fall's radius at height <paramref name="y"/>.</summary>
    private static Vector2 Along(float y)
    {
        Vector2[] fall = Fall;
        int i = Math.Clamp(Array.FindIndex(fall, p => p.Y >= y), 1, fall.Length - 1);
        Vector2 a = fall[i - 1], b = fall[i];
        return V(float.Lerp(a.X, b.X, (y - a.Y) / (b.Y - a.Y)), y);
    }

    /// <summary>Three plates overlapping down the front of the skirt, each a little wider than the one above.</summary>
    private void Plates(UnitBuild u, MaterialSlot plate, Vector2 plan)
    {
        float top = 0.97f, step = (top - Hem - 0.08f) / 3f;
        for (int k = 0; k < 3; k++)
        {
            float y = top - (k * step), r = 0.19f + (k * 0.008f);
            u.Soft(Shell(plate, [V(r + 0.008f, y - step - 0.02f), V(r, y)], 0.012f, Sweep * 0.8f, plan, 90f, 8), Id,
                Hang);
        }
    }
}
