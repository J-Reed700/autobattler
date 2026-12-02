using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A tall bell like a paper lantern: a dark cone with a skirt flaring wide at its rim, drawing in to a sharp spire, and
/// lit panes on its front where the light inside shows through. The panes are the light: straight solid inlays side by
/// side, centred on <see cref="Facing"/>, parted only by raised ribs standing upright between them and topping out in an
/// arch, so the bell reads as a lantern window and not as a glowing ball; the rest of the bell stays one plain dark tone, since ribs round its back and up its spire
/// read as stray lines at board size. The panes sit a tenth of the way round apart, so the outer lit ones stop a pixel
/// short of the outline, where wider panes touch it and fringe it with dark green on one side only. The flared skirt is
/// what makes it a bell: without it, a tall point over whatever hangs below reads as a rocket. With
/// <see cref="Plates"/> a shell cap armours the bell above the panes, flaring a little at its foot. A jellyfish's bell,
/// a polyp's head, a lamp-bloom; the seat carries it, so a bud on a bigger bell reuses the drawing.
/// </summary>
public sealed record LanternBell : IPart
{
    /// <summary>
    /// The bell's outline, as (radius, height) shares of <see cref="Radius"/> and <see cref="Height"/>, rim to apex: a skirt
    /// flaring over the bottom tenth, where a shorter, flatter flare faces the ground and shades into a dark wedge either
    /// side, and straight-sided near the top, so it ends in a point.
    /// </summary>
    private static readonly Vector2[] Outline = [V(1.3f, 0f), V(1.12f, 0.1f), V(0.97f, 0.2f), V(0.87f, 0.38f), V(0.7f, 0.55f), V(0.55f, 0.68f), V(0.34f, 0.81f), V(0.16f, 0.91f), V(0f, 1f)];

    /// <summary>
    /// How far the cap's foot flares out from the shell, as a share of the radius: enough to show armour in the outline; a
    /// wider foot overhangs like a roof's eave and, seen from above, dips at the front into a tab over the panes.
    /// </summary>
    private const float Flare = 0.12f;

    /// <summary>The bare band of shell between the top of the panes and the cap's foot, as a share of the height: it keeps the cap off the light.</summary>
    private const float PlateGap = 0.06f;

    /// <summary>Where the cap ends below the apex, as a share of the height: high enough to armour the bell, low enough to leave its spire bare.</summary>
    private const float PlateTop = 0.76f;

    public Seat Seat { get; init; } = Seat.On("body");

    /// <summary>The height of the rim.</summary>
    public required float Base { get; init; }

    /// <summary>From the rim to the apex.</summary>
    public required float Height { get; init; }

    /// <summary>The rim's radius; the bell swells a little wider just above it.</summary>
    public required float Radius { get; init; }

    private const int Ribs = 10;

    /// <summary>
    /// How much lower the side panes top out than the facing one, as a share of the height: a band seen from above dips
    /// at its middle, so level pane tops read as a sag and these read as an arch.
    /// </summary>
    private const float Shoulder = 0.08f;

    /// <summary>Which way the middle of one pane looks, in degrees from +X toward +Z.</summary>
    private static float Facing => Faceted.Viewer;

    /// <summary>
    /// How far either side of <see cref="Facing"/> a pane's middle may look and still be lit, in degrees, or below zero
    /// for none: the panes seen edge-on at the bell's sides would only fringe its outline with dark green, and a small bud
    /// needs one pane or none.
    /// </summary>
    public float Lit { get; init; } = 60f;

    /// <summary>The band the panes fill, as shares of the height from the rim.</summary>
    public Vector2 Panes { get; init; } = V(0.1f, 0.56f);

    /// <summary>The share of its gap between two ribs a pane fills on its sides beside unlit panes.</summary>
    public float PaneWidth { get; init; } = 0.76f;

    public MaterialSlot Shell { get; init; } = MaterialSlot.Hide;

    /// <summary>The ribs between lit panes.</summary>
    private const MaterialSlot Rib = MaterialSlot.Trim;

    public MaterialSlot Glow { get; init; } = MaterialSlot.Energy;

    /// <summary>The flared shell cap above the panes, or none.</summary>
    public MaterialSlot? Plates { get; init; }

    private static float Step => 360f / Ribs;

    private static float First => Facing - (Step * 0.5f);

    public void Attach(UnitBuild u)
    {
        Matrix4x4 at = At(0, Base, 0);
        Seat.Rigid(u, Shape.Lathe(Shell, [V(0, Height * 0.08f), V(Radius * 0.8f, Height * 0.02f), .. Outline.Select(p => V(p.X * Radius, p.Y * Height))], 32, smoothProfile: true), at);
        if (Plates is MaterialSlot plate) Seat.Rigid(u, Cap(plate), at);
        for (int k = 0; k < Ribs; k++)
        {
            float start = First + (k * Step);
            if (IsLit(k)) Seat.Rigid(u, Pane(k), at);
            if (IsLit(k) && IsLit(k - 1)) Seat.Rigid(u, Spine(start), at);
        }
    }

    /// <summary>
    /// Lit pane <paramref name="k"/>: it runs right up to its lit neighbours, the rib between them covering the seam, so
    /// it fills to an upright rib even where the bell widens below; beside an unlit neighbour it stops short by its margin.
    /// Every pane but the one facing the viewer tops out <see cref="Shoulder"/> lower, so the window ends in an arch.
    /// </summary>
    private Shape Pane(int k)
    {
        float margin = Step * (1f - PaneWidth) * 0.5f, low = IsLit(k - 1) ? 0f : margin, high = IsLit(k + 1) ? 0f : margin;
        float top = k == 0 ? Panes.Y : Panes.Y - Shoulder;
        Vector2[] profile = [.. Enumerable.Range(0, 7).Select(i => float.Lerp(Panes.X, top, i / 6f)).Select(t => V((Width(t) * Radius) + 0.006f, t * Height))];
        return Shape.Lathe(Glow, profile, 4, smoothProfile: true, sweepDegrees: Step - low - high, startDegrees: First + (k * Step) + low);
    }

    /// <summary>Whether pane <paramref name="k"/>, counted round from the one on <see cref="Facing"/>, is lit.</summary>
    private bool IsLit(int k) => Math.Abs(Math.IEEERemainder(k * Step, 360.0)) <= Lit;

    /// <summary>The shell cap above the panes: one unbroken band lying on the bell at its top and flaring out at its foot.</summary>
    private Shape Cap(MaterialSlot slot)
    {
        float from = Panes.Y + PlateGap;
        Vector2[] profile = [.. Enumerable.Range(0, 7).Select(i => float.Lerp(from, PlateTop, i / 6f)).Select(t => V((Width(t) * Radius) + Lift(t), t * Height))];
        return Shape.Lathe(slot, profile, 32, smoothProfile: true);
    }

    /// <summary>
    /// A rib between two panes, at <paramref name="degrees"/> where the panes top out, running up the bell's front from the
    /// bottom of the panes to the facing pane's top, past the lower side panes, so the two ribs frame the middle pane as a
    /// pointed lancet (ended at the side panes' tops, the window's top goes ragged at board size). It keeps one distance
    /// from the line facing the viewer, so it stands upright on screen where
    /// the bell widens below, so the panes between ribs stay rectangles instead of jogging a pixel outward at their foot.
    /// It keeps one thickness, a pixel wide at board size: thinning as it climbs, it vanishes at the top and the panes there
    /// run together.
    /// </summary>
    private Shape Spine(float degrees)
    {
        const int points = 9;
        float a = degrees * MathF.PI / 180f, thick = Radius * 0.1f, offset = Width(Panes.Y) * Radius * MathF.Sin(a - (Facing * MathF.PI / 180f));
        Vector3[] path = [.. Enumerable.Range(0, points).Select(i => float.Lerp(Panes.X, Panes.Y, i / (points - 1f))).Select(t => Upright(offset, t, thick * 0.4f))];
        return Tube(Rib, path, thick, 6, flatten: 0.5f, up: Round(a, 1f, 0f));
    }

    /// <summary>The point <paramref name="lift"/> off the bell <paramref name="t"/> of the way up whose sideways distance from the line facing the viewer is <paramref name="offset"/>.</summary>
    private Vector3 Upright(float offset, float t, float lift)
    {
        float r = Width(t) * Radius;
        return Round((Facing * MathF.PI / 180f) + MathF.Asin(offset / r), r + lift, t * Height);
    }

    /// <summary>How far the cap stands off the shell <paramref name="t"/> of the way up: flared out at its foot and lying flat by its top.</summary>
    private float Lift(float t)
    {
        float from = Panes.Y + PlateGap;
        return float.Lerp(Radius * Flare, 0.01f, (t - from) / (PlateTop - from));
    }

    /// <summary>The bell's radius at <paramref name="t"/> of the way from the rim to the apex, as a share of <see cref="Radius"/>.</summary>
    private static float Width(float t)
    {
        int k = Math.Clamp(Array.FindIndex(Outline, p => p.Y >= t), 1, Outline.Length - 1);
        Vector2 a = Outline[k - 1], b = Outline[k];
        return float.Lerp(a.X, b.X, Math.Clamp((t - a.Y) / (b.Y - a.Y), 0f, 1f));
    }

    private static Vector3 Round(float angle, float radius, float y) => new(radius * MathF.Cos(angle), y, radius * MathF.Sin(angle));
}
