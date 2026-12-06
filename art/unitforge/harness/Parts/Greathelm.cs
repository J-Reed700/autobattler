using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A closed great-helm: a tall bucket pulled down over the whole head to the jaw, banded at the rim and the brow and
/// ridged from brow to crown, with a visor slit across the eyes and, for a T-visor, a breath slit falling from its
/// middle. A glowing slit reads as the face at token size; a dark one reads as a slot, and eyes can burn in it, drawn
/// as pixels. It covers the standard head, so hide the head bone's own mesh under it. A crest or plume seats at <see
/// cref="Crown"/>. It can be a flat-topped bucket instead, or a lower dome, and stop short of the jaw; the visor can
/// wrap further round, sit in a dark recess and hide under a jutting brow; the wall can flare below the eyes into cheek
/// guards. Everything is symmetric about the head's midplane: a helm never leans or lops to one side. The helm marks
/// the middle of its visor as its face, so the render frames on it and both ends of the slit land on matching pixels.
/// </summary>
public sealed record Greathelm : IPart
{
    /// <summary>The helm is deeper front to back than it is wide.</summary>
    public static readonly Vector2 Plan = new(1f, 1.16f);

    /// <summary>The top of the full rounded crown in the head's bind space, where a crest or plume is seated.</summary>
    public static readonly Vector3 Crown = new(0, 1.868f, Back);

    /// <summary>How far the helm's axis sits forward of the head bone.</summary>
    private const float Back = 0.003f;

    /// <summary>The eye line: the bottom of the visor slit.</summary>
    private const float Eyes = 1.698f;

    /// <summary>The full helm's rim, down at the jaw.</summary>
    private const float Jaw = 1.552f;

    /// <summary>The outer wall as (radius, height), rim to crown.</summary>
    private static Vector2[] Wall =>
        [V(0.11f, Jaw), V(0.106f, 1.585f), V(0.107f, 1.65f), V(0.109f, 1.72f), V(0.107f, 1.79f), V(0.099f, 1.832f),
            V(0.076f, 1.857f), V(0.04f, 1.866f), V(0, 1.868f)];

    public Seat Seat { get; init; } = Seat.On("head");

    /// <summary>The flat-topped bucket's wall as (radius, height), rim to crown.</summary>
    private static Vector2[] Bucket =>
        [V(0.11f, Jaw), V(0.106f, 1.585f), V(0.107f, 1.65f), V(0.109f, 1.72f), V(0.108f, 1.79f), V(0.106f, 1.826f),
            V(0.098f, 1.843f), V(0.05f, 1.848f), V(0, 1.849f)];

    public MaterialSlot Metal { get; init; } = MaterialSlot.Armor;

    /// <summary>A flat-topped bucket instead of the rounded crown.</summary>
    public bool Flat { get; init; }

    /// <summary>The crown's height above the eye line, against the full crown's: below 1 for a lower dome.</summary>
    public float Dome { get; init; } = 1f;

    /// <summary>
    /// How far the wall falls below the eye line, against the full helm's: below 1 for a shallow helm stopping above
    /// the jaw.
    /// </summary>
    public float Drop { get; init; } = 1f;

    /// <summary>
    /// How much wider the rim is than the wall at the eye line, flaring the wall below the eyes into cheek guards.
    /// </summary>
    public float Flare { get; init; }

    /// <summary>The ridge running from the brow band over the crown.</summary>
    public bool Ridge { get; init; } = true;

    /// <summary>How far the brow band stands proud of the wall: more for a brow jutting over the visor.</summary>
    public float Brow { get; init; } = 0.004f;

    /// <summary>The rim, the brow band and the ridge.</summary>
    public MaterialSlot Trim { get; init; } = MaterialSlot.Trim;

    /// <summary>
    /// The rim band alone, when set: a dark hem parts a pale helm from pale shoulders, where a pale rim runs into them.
    /// </summary>
    public MaterialSlot? Hem { get; init; }

    /// <summary>The visor slit: Energy burns, Abyss reads as a dark slot.</summary>
    public MaterialSlot Slit { get; init; } = MaterialSlot.Energy;

    /// <summary>The visor's height: a narrow eye slit by default, more for a visor band.</summary>
    public float Visor { get; init; } = 0.026f;

    /// <summary>How far the visor wraps round the helm, in degrees.</summary>
    public float VisorSweep { get; init; } = 118f;

    /// <summary>
    /// A recess round the visor, when set: a dark band a little taller and wider than the visor, behind it.
    /// </summary>
    public MaterialSlot? Recess { get; init; }

    /// <summary>Drops a breath slit from the middle of the eye slit, making a T.</summary>
    public bool Tee { get; init; } = true;

    /// <summary>Optional centered vertical nose/breather keel below the visor slit.</summary>
    public MaterialSlot? Nasal { get; init; }

    /// <summary>
    /// Eyes burning in the slit, when set, in these glow and core colours: behind a dark slit they read as eyes glaring
    /// out of the helm. They are drawn as pixels, the same pixels on every tier; modelled glints round to a different
    /// size on a bigger helm.
    /// </summary>
    public (string Glow, string Core)? Glare { get; init; }

    /// <summary>
    /// Sets the eyes square about the visor's middle, for a head turned to face the viewer, not three-quarter.
    /// </summary>
    public bool Squared { get; init; }

    private Vector2[] Profile => Dome == 1f && Flare == 0f && Drop == 1f ? Full : [.. Full.Select(p => p.Y > Eyes ? V(p.X, Eyes + ((p.Y - Eyes) * Dome)) : V(p.X * (1f + (Flare * (Eyes - p.Y) / (Eyes - Jaw))), p.Y + ((Eyes - p.Y) * (1f - Drop))))];

    /// <summary>The rim's height: up at <see cref="Drop"/> of the way from the eye line to the jaw.</summary>
    private float Rim => Jaw + ((Eyes - Jaw) * (1f - Drop));

    private Vector2[] Full => Flat ? Bucket : Wall;

    public void Attach(UnitBuild u)
    {
        Matrix4x4 axis = At(0, 0, Back);
        Seat.Rigid(u, Shape.Lathe(Metal, Profile, 22, smoothProfile: true, radii: Plan), axis);
        Seat.Rigid(u, Band(Hem ?? Trim, Rim, 0.02f, 360f), axis);
        Seat.Rigid(u, Band(Trim, Eyes + Visor + 0.012f, 0.018f, 360f, Brow), axis);
        if (Recess is { } recess) Seat.Rigid(u, Band(recess, Eyes - 0.01f, Visor + 0.02f, VisorSweep + 14f), axis);
        Seat.Rigid(u, Band(Slit, Eyes, Visor, VisorSweep, Recess is null ? 0.004f : 0.008f), axis);
        float front = Front(Eyes - 0.04f);
        if (Tee) Seat.Rigid(u, Box(Slit, 0.02f, 0.085f, 0.012f, 0.003f), At(0, Eyes - 0.042f, front));
        if (Nasal is { } nasal) Seat.Rigid(u, Box(nasal, 0.022f, 0.088f, 0.016f, 0.004f), At(0, Eyes - 0.044f, front + 0.004f));
        if (Ridge) Ridged(u);
        Seat.Face(u, Centre);
        if (Glare is { } glare) Seat.Face(u, Glaring(glare, Squared || u.HeadSquared));
    }

    /// <summary>
    /// An inkless whole-face mark at the middle of the visor. The render frames on a unit's first whole-face mark, so
    /// with it the slit's two ends, the rim and the brow band fall on matching pixels either side.
    /// </summary>
    private FaceMark Centre => new(Surface(0, Eyes + (Visor / 2)), Vector3.UnitZ, Stamp.Mirrored(Stamp.Palette(), 0,
        ","));

    /// <summary>
    /// The eyes burning in the slit as one level row of pixels, the same on every tier: two eyes of two pixels, the far
    /// one from a pixel short of the visor's middle, the near one past it, as a three-quarter view sets them. A pair
    /// mirrored about the middle reaches the far eye's glow past a small helm's edge, where it shows on a champion and
    /// not on the standard. The far eye sits on the wall where it turns steeply away, so its reach is generous.
    /// </summary>
    private FaceMark Glaring((string Glow, string Core) glare, bool squared)
    {
        var ink = Stamp.Palette(('g', glare.Glow), ('G', glare.Core));
        return new(Surface(0, Eyes + (Visor / 2)), Vector3.UnitZ, Stamp.Of(ink, squared ? "gG...Gg" : "..gG..Gg"),
            Small: Stamp.Of(ink, squared ? "G...G" : "..G..G"), Reach: 0.12f);
    }

    /// <summary>
    /// A band standing <paramref name="lift"/> proud of the wall from <paramref name="y"/> up <paramref name="tall"/>,
    /// wrapped <paramref name="sweep"/> degrees round the front, solid back into the wall.
    /// </summary>
    private Shape Band(MaterialSlot slot, float y, float tall, float sweep, float lift = 0.004f) =>
        Shell(slot, [V(Radius(y) + lift, y), V(Radius(y + tall) + lift, y + tall)], lift + 0.006f, sweep, Plan, 90f,
            22);

    /// <summary>The ridge from the brow band over the crown.</summary>
    private void Ridged(UnitBuild u)
    {
        float[] heights = [Eyes + Visor + 0.03f, Eyes + ((1.79f - Eyes) * Dome), Eyes + ((1.83f - Eyes) * Dome),
            Profile[^1].Y - 0.012f];
        Vector3[] ridge = heights.Select(y => new Vector3(0, y, Front(y))).ToArray();
        Seat.Rigid(u, Tube(Trim, ridge, 0.012f, 6, 0.55f, Vector3.UnitZ), Id);
    }

    /// <summary>The wall's radius at height <paramref name="y"/>.</summary>
    private float Radius(float y)
    {
        Vector2[] wall = Profile;
        int k = Math.Clamp(Array.FindIndex(wall, p => p.Y > y), 1, wall.Length - 1);
        Vector2 a = wall[k - 1], b = wall[k];
        return float.Lerp(a.X, b.X, Math.Clamp((y - a.Y) / (b.Y - a.Y), 0f, 1f));
    }

    /// <summary>The front of the wall at height <paramref name="y"/>, standing just proud of it.</summary>
    private float Front(float y) => Back + (Radius(y) * Plan.Y) + 0.004f;

    /// <summary>
    /// A point standing just proud of the wall at height <paramref name="y"/>, <paramref name="x"/> across from the
    /// middle.
    /// </summary>
    private Vector3 Surface(float x, float y)
    {
        float r = Radius(y);
        return new Vector3(x, y, Back + (Plan.Y * MathF.Sqrt(MathF.Max(0f, (r * r) - (x * x)))) + 0.004f);
    }
}
