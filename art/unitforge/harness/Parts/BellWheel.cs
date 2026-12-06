using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A tolling bell carried in a great wheel on the back of the standard rig: a gilt ring standing upright behind the
/// shoulders, centred about head height and wide enough to frame the head, running nearly all the way round so its feet
/// turn back in behind the shoulder blades onto a short iron yoke hidden by the back, and a bronze bell hung from the
/// ring's crown on a short shackle, full in the shoulder and flaring to its lip, with one thin glowing ring round the lip's
/// outer face. Two posts rising behind the shoulders into a round arch read as a doorway with the head standing in it, and
/// an arch's feet or a yoke wider than the back show past the shoulders as dark plates. The bell is squat with its lip
/// well inside the head's width, so it hangs clear above the head with sky between them in the three-quarter view; a bell
/// as wide as the head and touching it reads as a hat. <see cref="Shift"/> slides the wheel across the back so it stands
/// centred behind the head in that view, which shows anything carried behind the back displaced to one side.
/// <see cref="Braced"/> lines the ring with a broad iron band and stands big gear teeth round it, so it reads as a gear,
/// for an armoured rank.
/// </summary>
public sealed record BellWheel : IPart
{
    /// <summary>The gear teeth round a braced ring: few and big, since many small ones read as a flame edge.</summary>
    private const int Teeth = 8;

    /// <summary>How far round the ring runs below its centre at each side, in radians, its feet turning in behind the back.</summary>
    private const float Wrap = 75f * MathF.PI / 180f;

    /// <summary>
    /// The unit bell, hung from the origin with a lip of radius 1 and a height of 1: from the middle of the mouth out to the
    /// lip, up a wide flare into a waist at three fifths of the lip, and over a crown at half: a waist nearly as wide as
    /// the lip reads as a cup.
    /// </summary>
    private static Vector2[] Body =>
        [V(0, -0.92f), V(1.00f, -0.92f), V(0.86f, -0.78f), V(0.64f, -0.58f), V(0.54f, -0.34f), V(0.50f, -0.14f),
            V(0.38f, -0.02f), V(0, 0.01f)];

    /// <summary>The glowing ring round the lip's outer face, as the unit bell's (radius, height), its foot then its top.</summary>
    private static Vector2[] Lip => [V(1.01f, -0.95f), V(0.95f, -0.83f)];

    public Seat Seat { get; init; } = Seat.On("spine.003");

    /// <summary>The radius of the ring's centre line.</summary>
    public float Radius { get; init; } = 0.42f;

    /// <summary>The height of the ring's top, in bind space.</summary>
    public float Top { get; init; } = 2.24f;

    /// <summary>The depth of the ring's plane, behind the back.</summary>
    public float Depth { get; init; } = -0.24f;

    /// <summary>How far the ring, its yoke and the bell sit across the back from the centre line, toward the unit's left.</summary>
    public float Shift { get; init; }

    /// <summary>The bell's lip radius and its height from crown to lip.</summary>
    public Vector2 Bell { get; init; } = new(0.11f, 0.22f);

    public MaterialSlot Frame { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Bronze { get; init; } = MaterialSlot.Trim;

    /// <summary>The yoke, the shackle and the bracing.</summary>
    public MaterialSlot Iron { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>The glowing band round the bell's lip.</summary>
    public MaterialSlot Mouth { get; init; } = MaterialSlot.Energy;

    /// <summary>Optional clapper ball hanging cleanly inside the flared bell mouth.</summary>
    public MaterialSlot? Clapper { get; init; } = MaterialSlot.Trim;

    /// <summary>Lowers the bell and shackle further inside the arch when crowned by a chest/overhead clock.</summary>
    public float Drop { get; init; }

    public bool Braced { get; init; }

    public void Attach(UnitBuild u)
    {
        const float Back = -0.12f;
        float band = Braced ? 0.06f : 0.048f, hub = Top - Radius - (band / 2f);
        Matrix4x4 plane = At(Shift, 0, Depth);
        Seat.Rigid(u, Slab(Frame, Braced ? 0.06f : 0.045f, 0.012f, Ring(Radius + (band / 2f), Radius - (band / 2f), hub)), plane);
        float foot = hub - (Radius * MathF.Sin(Wrap)), yoke = (Radius - band) * MathF.Cos(Wrap);
        Seat.Rigid(u, Box(Iron, 2f * yoke, 0.15f, Back - Depth + 0.04f, 0.02f), At(Shift, foot, (Back + Depth) / 2f));
        if (Braced) Brace(u, band, hub, plane);
        float crown = Top - band, shackleH = 0.05f + Drop;
        Seat.Rigid(u, Cyl(Iron, 0.022f, shackleH, 8), At(0, crown - (shackleH * 0.5f) + 0.01f, 0) * plane);
        float bellTop = crown - 0.045f - Drop;
        Seat.Rigid(u, Shape.Lathe(Bronze, Scaled(Body), 16, smoothProfile: true), At(0, bellTop, 0) * plane);
        Seat.Rigid(u, Shell(Mouth, Scaled(Lip), 0.012f, 360f, null, 90f, 16), At(0, bellTop, 0) * plane);
        if (Clapper is { } clapper)
        {
            Seat.Rigid(u, Ball(clapper, Bell.X * 0.30f, 10), At(0, bellTop - (Bell.Y * 0.96f), 0) * plane);
        }
    }

    /// <summary>
    /// A braced ring's broad iron lining, fused to the frame inside it, and the gear teeth spaced evenly round it, each
    /// rooted in the band and standing well out past it.
    /// </summary>
    private void Brace(UnitBuild u, float band, float hub, Matrix4x4 plane)
    {
        const float Stand = 0.07f, Root = 0.03f;
        float inner = Radius - (band / 2f), r = Radius + (band / 2f) + ((Stand - Root) / 2f);
        Seat.Rigid(u, Slab(Iron, 0.07f, 0.01f, Ring(inner + 0.01f, inner - 0.045f, hub)), plane);
        for (int k = 0; k < Teeth; k++)
        {
            float a = -Wrap + ((MathF.PI + (2f * Wrap)) * (k + 0.5f) / Teeth);
            Matrix4x4 tooth = Matrix4x4.CreateRotationZ(a - (MathF.PI / 2f)) * At(r * MathF.Cos(a), hub + (r * MathF.Sin(a)), 0);
            Seat.Rigid(u, Box(Frame, 0.09f, Stand + Root, 0.05f, 0.01f), tooth * plane);
        }
    }

    /// <summary>A unit bell profile scaled to <see cref="Bell"/>'s lip radius across and its height along.</summary>
    private Vector2[] Scaled(Vector2[] unit) => [.. unit.Select(p => new Vector2(p.X * Bell.X, p.Y * Bell.Y))];

    /// <summary>The ring's band as one outline about <paramref name="hub"/>: round the outer edge from one foot to the other, and back round the inner edge.</summary>
    private static Vector2[] Ring(float outer, float inner, float hub)
    {
        const int Steps = 20;
        IEnumerable<Vector2> Curve(float r, bool forward) => Enumerable.Range(0, Steps + 1)
            .Select(k => -Wrap + ((forward ? k : Steps - k) * (MathF.PI + (2f * Wrap)) / Steps))
            .Select(a => V(r * MathF.Cos(a), hub + (r * MathF.Sin(a))));
        return [.. Curve(outer, true), .. Curve(inner, false)];
    }
}
