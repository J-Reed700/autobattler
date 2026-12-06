using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A deep cowl with the face lost in shadow: a hood open in front from the throat to a low brow under a low, round
/// crown, a dark hollow where the face would be, a rolled rim round the opening and a pointed tail drooping down the
/// back, over a short shoulder mantle that drops to a point on the chest; optionally armoured with plates down the
/// sides and back. No collar: a stiff ring round the hood's foot turns the cloth into a domed helmet. Covers the whole
/// head, so hide the head bone, and pin a face set to the same seat for eyes burning in the hollow (<see
/// cref="EyeDepth"/> gives the hollow's surface).
/// </summary>
public sealed record DeepCowl : IPart
{
    /// <summary>The hood's lathe profile as (radius, height), throat to crown.</summary>
    private static Vector2[] Profile => [V(0.13f, 1.5f), V(0.126f, 1.6f), V(0.122f, 1.7f), V(0.114f, Brow), V(0.099f,
        1.792f), V(0.073f, 1.81f), V(0.039f, 1.821f), V(0.004f, 1.825f)];

    private static readonly Vector2 Plan = new(1f, 1.12f);

    /// <summary>The brow's height: the face opening runs from the throat up to here.</summary>
    private const float Brow = 1.76f;

    /// <summary>How far round the front the opening reaches, in degrees.</summary>
    private const float Opening = 130f;

    /// <summary>The hollow's centre and radii.</summary>
    private static readonly Vector3 Hollow = new(0, 1.655f, 0), HollowSize = new(0.092f, 0.12f, 0.1f);

    public Seat Seat { get; init; } = Seat.On("head");

    public MaterialSlot Cloth { get; init; } = MaterialSlot.Cloth;

    /// <summary>The rim round the opening, and the mantle's hem unless <see cref="Hem"/> is set.</summary>
    public MaterialSlot Rim { get; init; } = MaterialSlot.Hide;

    /// <summary>
    /// When set, a broad band of this material across the top of the opening, over the rim there: one solid brow bar. A
    /// thin gilt rim carried down both sides of the face breaks into a frame of loose lines at board size.
    /// </summary>
    public MaterialSlot? Band { get; init; }

    /// <summary>
    /// The mantle's hem, when it should differ from the rim: a gilt rim carried down to the hem breaks into specks
    /// there.
    /// </summary>
    public MaterialSlot? Hem { get; init; }

    /// <summary>The hollow inside the hood.</summary>
    public MaterialSlot Shadow { get; init; } = MaterialSlot.Abyss;

    /// <summary>Scales the pointed tail behind the crown; zero leaves the crown round.</summary>
    public float Tail { get; init; } = 1f;

    /// <summary>
    /// When set, the hood is armoured in three broad plates of this material, one down each side of the face and one
    /// down the back, each following the hood's curve from the crown, where they meet at the root of the tail, down
    /// past the throat, with the cloth showing in the seams between them. The plates leave the brow and the crown's
    /// outline alone, so the hood keeps its peak; rings of plate round the crown would turn it into a bowl helmet.
    /// </summary>
    public MaterialSlot? Plating { get; init; }

    /// <summary>The mantle's depth front to back against its width: deepen it to drape it over chest armour.</summary>
    public float MantleDepth { get; init; } = 0.74f;

    /// <summary>
    /// How far round the shoulders the mantle reaches, in degrees, centred on the back: a full 360 closes it over the
    /// chest and drops it to a point there; less leaves the front open as a shawl over bare chest or a breastplate.
    /// </summary>
    public float MantleSweep { get; init; } = 360f;

    /// <summary>The mantle's width across the shoulders: below 1 it draws in over narrowed shoulders.</summary>
    public float MantleWidth { get; init; } = 1f;

    /// <summary>
    /// Optional material override for the shoulder mantle alone, leaving the hood in <see cref="Cloth"/>.
    /// </summary>
    public MaterialSlot? ShoulderMantle { get; init; }

    /// <summary>
    /// The depth of the hollow's surface at (<paramref name="x"/>, <paramref name="y"/>) in the head's bind space:
    /// where eye marks sit.
    /// </summary>
    public static float EyeDepth(float x, float y)
    {
        float dx = x / HollowSize.X, dy = (y - Hollow.Y) / HollowSize.Y;
        return Hollow.Z + (HollowSize.Z * MathF.Sqrt(MathF.Max(0f, 1f - (dx * dx) - (dy * dy))));
    }

    public void Attach(UnitBuild u)
    {
        Seat.Rigid(u, Shell(Cloth, Profile, 0.014f, 360f - Opening, Plan, 270f, 20), Id);
        Seat.Rigid(u, Shell(Cloth, Profile.Where(p => p.Y >= Brow).ToArray(), 0.014f, Opening + 4f, Plan, 90f, 12), Id);
        Seat.Rigid(u, Ball(Shadow, HollowSize.X, HollowSize.Y, HollowSize.Z, 14, 8), At(Hollow));
        Seat.Rigid(u, Tube(Rim, RimPath(), 0.013f, 6), Id);
        if (Band is { } band) Seat.Rigid(u, Tube(band, [.. BrowPath()], 0.022f, 6), Id);
        if (Plating is { } plate) Plates(u, plate);
        if (Tail > 0f) Seat.Rigid(u, TailShape(Cloth), Id);
        Mantle(u);
    }

    /// <summary>
    /// The pointed tail, scaled by <see cref="Tail"/> from its root low on the back of the crown: swept back and
    /// drooping, so from the house camera, which looks down on the head, its tip hangs behind the head below the crown
    /// line. A tail that rises off the crown stands up from that camera as a tall cone.
    /// </summary>
    private Shape TailShape(MaterialSlot slot)
    {
        Vector3 root = new(0, 1.745f, -0.08f);
        Vector3[] tail = [root, new(0, 1.725f, -0.135f), new(0, 1.69f, -0.18f), new(0, 1.635f, -0.21f), new(0, 1.57f,
            -0.225f)];
        return Tube(slot, [.. tail.Select(p => root + ((p - root) * Tail))], [0.055f, 0.042f, 0.03f, 0.017f, 0.004f],
            10);
    }

    /// <summary>
    /// The hood's plates: lathed sectors standing proud of the cloth, flaring a little past the throat.
    /// </summary>
    private void Plates(UnitBuild u, MaterialSlot plate)
    {
        const float Lift = 0.014f, Sweep = 66f;
        Vector2[] profile = [V(0.2f, 1.39f), V(0.165f, 1.45f), .. Profile.Select(p => p with { X = p.X + Lift })];
        float near = 90f - (Opening / 2f) - 6f;
        foreach (float centre in new[] { near - (Sweep / 2f), 270f, 180f - near + (Sweep / 2f) })
        {
            Seat.Rigid(u, Shell(plate, profile, 0.014f, Sweep, Plan, centre, 8), Id);
        }
    }

    /// <summary>The opening's edge: up the near side, across under the brow, and down the far side.</summary>
    private static Vector3[] RimPath()
    {
        float near = 90f - (Opening / 2f), far = 90f + (Opening / 2f);
        float[] up = [1.52f, 1.6f, 1.68f];
        return [.. up.Select(y => OnHood(y, near)), .. BrowPath(), .. up.Reverse().Select(y => OnHood(y, far))];
    }

    /// <summary>The opening's top edge, corner to corner just under the brow.</summary>
    private static IEnumerable<Vector3> BrowPath()
    {
        float near = 90f - (Opening / 2f);
        return Enumerable.Range(0, 9).Select(k => OnHood(Brow - 0.008f, near + (Opening * k / 8f)));
    }

    /// <summary>
    /// A point on the hood's outer surface at height <paramref name="y"/>, <paramref name="degrees"/> round from the
    /// unit's left.
    /// </summary>
    private static Vector3 OnHood(float y, float degrees)
    {
        float r = RadiusAt(y), a = degrees * MathF.PI / 180f;
        return new Vector3(r * MathF.Cos(a) * Plan.X, y, r * MathF.Sin(a) * Plan.Y);
    }

    /// <summary>The hood profile's radius at height <paramref name="y"/>.</summary>
    private static float RadiusAt(float y)
    {
        int i = Math.Clamp(Array.FindIndex(Profile, p => p.Y > y) - 1, 0, Profile.Length - 2);
        return float.Lerp(Profile[i].X, Profile[i + 1].X, (y - Profile[i].Y) / (Profile[i + 1].Y - Profile[i].Y));
    }

    /// <summary>The shoulder mantle with its hem and the point on the chest.</summary>
    private void Mantle(UnitBuild u)
    {
        MaterialSlot mantle = ShoulderMantle ?? Cloth;
        Vector2[] fall = [V(0.24f, 1.3f), V(0.225f, 1.4f), V(0.19f, 1.48f), V(0.12f, 1.54f)];
        Vector2 plan = new(MantleWidth, MantleDepth);
        if (MantleSweep >= 359f)
        {
            var (clip, phase) = Posing.Stance(u);
            Matrix4x4 chest = u.Skin(clip, phase)[u.Rig["spine.003"]] * u.Turn(clip);
            Matrix4x4.Invert(chest, out Matrix4x4 invChest);
            Vector3 toward = Vector3.Normalize(Vector3.TransformNormal(ScreenPlane.Toward(u), invChest));
            float frontRad = MathF.Atan2(toward.Z / plan.Y, toward.X / plan.X);
            float startDeg = (frontRad * 180f / MathF.PI) - 180f;
            float Dip(float ang)
            {
                float d = MathF.Atan2(MathF.Sin(ang - frontRad), MathF.Cos(ang - frontRad));
                float t = MathF.Max(0f, 1f - (MathF.Abs(d) / (46f * MathF.PI / 180f)));
                return 0.085f * t;
            }
            Vector2[] mProf =
            [
                fall[0] with { X = fall[0].X - 0.014f }, fall[0], fall[1], fall[2], fall[3],
                fall[3] with { X = fall[3].X - 0.014f }, fall[0] with { X = fall[0].X - 0.014f },
            ];
            u.Rigid("spine.003", Shape.Lathe(mantle, mProf, 26, radii: plan, sweepDegrees: 360f, startDegrees: startDeg,
                dipY: (k, ang) => k is 0 or 1 or 6 ? Dip(ang) : 0f), At(0, 0, -0.02f));
            Vector2[] hProf =
            [
                V(0.232f, 1.292f), V(0.246f, 1.292f), V(0.246f, 1.314f), V(0.232f, 1.314f), V(0.232f, 1.292f),
            ];
            u.Rigid("spine.003", Shape.Lathe(Hem ?? Rim, hProf, 26, radii: plan, sweepDegrees: 360f, startDegrees: startDeg,
                dipY: (_, ang) => Dip(ang)), At(0, 0, -0.02f));
            return;
        }
        u.Rigid("spine.003", Shell(mantle, fall, 0.014f, MantleSweep, plan, 270f, 18), At(0, 0, -0.02f));
        u.Rigid("spine.003", Shell(Hem ?? Rim, [V(0.242f, 1.292f), V(0.242f, 1.314f)], 0.012f, MantleSweep, plan, 270f,
            18), At(0, 0, -0.02f));
    }
}
