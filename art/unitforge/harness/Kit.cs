using System.Numerics;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;

/// <summary>Reusable part makers shared by the designs: every one is a few primitives with authored proportions.</summary>
public static class Kit
{
    private const float Deg = MathF.PI / 180f;

    public static Matrix4x4 At(float x, float y, float z) => Matrix4x4.CreateTranslation(x, y, z);

    public static Matrix4x4 At(Vector3 p) => Matrix4x4.CreateTranslation(p);

    /// <summary>Rotation by degrees about X (pitch), then Y (yaw), then Z (roll).</summary>
    public static Matrix4x4 Rot(float x, float y = 0f, float z = 0f) =>
        Matrix4x4.CreateRotationX(x * Deg) * Matrix4x4.CreateRotationY(y * Deg) * Matrix4x4.CreateRotationZ(z * Deg);

    public static readonly Matrix4x4 Id = Matrix4x4.Identity;

    /// <summary>The mirror across the body's midplane, which turns a left-side drawing into its right-side twin.</summary>
    public static readonly Matrix4x4 Mirror = Matrix4x4.CreateScale(-1, 1, 1);

    /// <summary>A glow for eyes and embers: few steps and little lift, so a small shape keeps its colour instead of blowing out to white.</summary>
    public static SurfaceStyle Ember(string hex) =>
        new(PaletteRamp.Create(Rgb.FromHex(hex), new RampStyle(Steps: 4, ShadowDrop: 0.3f, HighlightLift: 0.06f, HueShiftDegrees: 6f, ChromaScale: 1.3f)), 0f, 1f, true);

    /// <summary>
    /// Re-aims a prop (its +Y axis) so that in the unit's stance it points along <paramref name="world"/>, pivoting about
    /// <paramref name="place"/>'s origin: for things strapped to a limb, such as a shield's face. A haft held in a fist is
    /// placed with <see cref="Hands.Grip"/> instead, which turns the wrist so the fingers wrap it.
    /// </summary>
    public static Matrix4x4 Aimed(UnitBuild u, string bone, Matrix4x4 place, Vector3 world)
    {
        var (clip, phase) = u.Stance ?? throw new InvalidOperationException("Give the unit a stance before aiming a held prop.");
        Matrix4x4 skin = u.Skin(clip, phase)[u.Rig[bone]] * u.Turn(clip);
        Matrix4x4.Invert(skin, out Matrix4x4 inv);
        Vector3 bind = Vector3.Normalize(Vector3.TransformNormal(Vector3.Normalize(world), inv));
        Matrix4x4.Invert(place, out Matrix4x4 invPlace);
        Vector3 local = Vector3.Normalize(Vector3.TransformNormal(bind, invPlace));
        return Matrix4x4.CreateFromQuaternion(Between(Vector3.UnitY, local)) * place;
    }

    public static Shape Box(MaterialSlot s, float w, float h, float d, float bevel = 0.008f) => Shape.Box(s, new Vector3(w, h, d), bevel);

    public static Shape Ball(MaterialSlot s, float rx, float ry, float rz, int seg = 12, int rings = 7) =>
        Shape.Ellipsoid(s, new Vector3(rx, ry, rz), seg, rings);

    public static Shape Ball(MaterialSlot s, float r, int seg = 10) => Shape.Ellipsoid(s, new Vector3(r), seg, Math.Max(4, seg / 2));

    /// <summary>A spike along +Y with its base on the origin.</summary>
    public static Shape Spike(MaterialSlot s, float r, float h, int sides = 6) =>
        Shape.Lathe(s, [new(0, 0), new(r, 0), new(0, h)], sides, faceted: true);

    public static Shape Cyl(MaterialSlot s, float r, float h, int sides = 10, float bevel = 0.004f) =>
        Shape.Lathe(s, [new(0, -h / 2), new(r - bevel, -h / 2), new(r, -h / 2 + bevel), new(r, h / 2 - bevel), new(r - bevel, h / 2), new(0, h / 2)], sides);

    public static Shape Tube(MaterialSlot s, Vector3[] path, float[] radii, int sides = 8, float flatten = 1f, Vector3? up = null, bool faceted = false) =>
        Shape.Tube(s, path, radii, sides, flatten, up, faceted);

    public static Shape Tube(MaterialSlot s, Vector3[] path, float radius, int sides = 8, float flatten = 1f, Vector3? up = null) =>
        Shape.Tube(s, path, path.Select(_ => radius).ToArray(), sides, flatten, up);

    /// <summary>An outline (X/Y) extruded along Z with chamfered faces.</summary>
    public static Shape Slab(MaterialSlot s, float depth, float bevel, params Vector2[] outline) => Shape.Extrude(s, outline, depth, bevel);

    /// <summary>
    /// A curved armour shell: a band of a lathe between heights, wrapped <paramref name="sweep"/> degrees around the front
    /// (centred on +Z) with radius profile <paramref name="r"/> (bottom to top) and thickness <paramref name="t"/>.
    /// </summary>
    public static Shape Shell(MaterialSlot s, Vector2[] r, float t, float sweep, Vector2? ellipse = null, float centre = 90f, int seg = 14)
    {
        var outer = r.ToList();
        var profile = new List<Vector2>();
        profile.AddRange(outer.Select(p => new Vector2(p.X - t, p.Y)));
        profile.Reverse();
        var loop = new List<Vector2>(outer);
        loop.AddRange(profile);
        loop.Add(outer[0]);
        return Shape.Lathe(s, loop, seg, radii: ellipse, sweepDegrees: sweep, startDegrees: centre - (sweep / 2));
    }

    /// <summary>A dome (half ellipsoid) opening downward: pauldrons, helmet shells, carapace.</summary>
    public static Shape Dome(MaterialSlot s, float r, float h, float sweep = 360f, Vector2? ellipse = null, float centre = 90f, int seg = 14, float lip = 0f)
    {
        var p = new List<Vector2>();
        if (lip > 0) p.Add(new Vector2(r - 0.004f, -lip));
        for (int k = 0; k <= 6; k++)
        {
            float a = MathF.PI / 2 * k / 6;
            p.Add(new Vector2(r * MathF.Cos(a), h * MathF.Sin(a)));
        }
        return Shape.Lathe(s, p, seg, smoothProfile: true, radii: ellipse, sweepDegrees: sweep, startDegrees: centre - (sweep / 2));
    }

    /// <summary>A long bone: shaft with swollen ends, from a to b.</summary>
    public static IEnumerable<Shape> LongBone(MaterialSlot s, Vector3 a, Vector3 b, float r)
    {
        Vector3 d = b - a;
        yield return Tube(s, [a, a + (d * 0.18f), a + (d * 0.5f), a + (d * 0.82f), b], [r * 1.25f, r * 0.85f, r * 0.75f, r * 0.85f, r * 1.3f], 7);
        yield return Ball(s, r * 1.45f, 8).Moved(At(a));
        yield return Ball(s, r * 1.5f, 8).Moved(At(b));
    }

    /// <summary>The rotation carrying unit vector a onto unit vector b.</summary>
    public static Quaternion Between(Vector3 a, Vector3 b)
    {
        float d = Vector3.Dot(a, b);
        if (d > 0.9999f) return Quaternion.Identity;
        if (d < -0.9999f) return Quaternion.CreateFromAxisAngle(Vector3.UnitX, MathF.PI);
        return Quaternion.Normalize(Quaternion.CreateFromAxisAngle(Vector3.Normalize(Vector3.Cross(a, b)), MathF.Acos(d)));
    }

    /// <summary>A lick of flame: a tapered ribbon rising along <paramref name="rise"/> and curling toward <paramref name="curl"/>.</summary>
    public static Shape Flame(MaterialSlot s, Vector3 root, Vector3 rise, Vector3 curl, float len, float width)
    {
        Vector3 up = Vector3.Normalize(rise);
        Vector3[] path = Enumerable.Range(0, 5).Select(k => root + (up * (len * k / 4f)) + (curl * (len * 0.5f * k * k / 16f))).ToArray();
        return Tube(s, path, [width, width * 0.82f, width * 0.58f, width * 0.3f, 0.002f], 6, 0.45f, Vector3.UnitX);
    }

    public static Vector2 V(float x, float y) => new(x, y);

    /// <summary>A rod along local +Y from the origin.</summary>
    public static Shape Rod(MaterialSlot slot, float length, float radius = 0.012f) =>
        Shape.Tube(slot, [Vector3.Zero, new(0, length, 0)], [radius, radius], 6);
}
