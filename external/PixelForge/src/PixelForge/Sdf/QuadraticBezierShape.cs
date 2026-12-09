using System.Numerics;

namespace PixelForge.Sdf;

/// <summary>
/// A smoothly tapering tube swept along a quadratic Bézier curve <see cref="A"/>–<see cref="B"/>–<see cref="C"/>
/// using exact planar projection and analytic cubic closest-point solving, with zero kinks.
/// </summary>
public sealed record QuadraticBezierShape : ISdfShape
{
    private readonly Vector3 _u;
    private readonly Vector3 _v;
    private readonly Vector3 _w;
    private readonly Vector2 _b2;
    private readonly Vector2 _c2;

    public QuadraticBezierShape(Vector3 a, Vector3 b, Vector3 c, float radiusStart, float radiusEnd)
    {
        A = a;
        B = b;
        C = c;
        RadiusStart = MathF.Max(0.001f, radiusStart);
        RadiusEnd = MathF.Max(0.001f, radiusEnd);
        (_u, _v, _w) = BuildBasis(b - a, c - a);
        _b2 = Project2D(b - a, _u, _v);
        _c2 = Project2D(c - a, _u, _v);
        float maxCoord = MathF.Max(a.Length(), MathF.Max(b.Length(), c.Length()));
        BoundingRadius = maxCoord + MathF.Max(RadiusStart, RadiusEnd) + 0.02f;
    }

    public Vector3 A { get; }

    public Vector3 B { get; }

    public Vector3 C { get; }

    public float RadiusStart { get; }

    public float RadiusEnd { get; }

    public float BoundingRadius { get; }

    public float Distance(Vector3 p)
    {
        Vector3 rel = p - A;
        Vector2 p2 = Project2D(rel, _u, _v);
        float pz = Vector3.Dot(rel, _w);
        (float d2Sq, float t) = ClosestPoint2D(p2, _b2, _c2);
        float r = float.Lerp(RadiusStart, RadiusEnd, t);
        return MathF.Sqrt(d2Sq + (pz * pz)) - r;
    }

    public ISdfShape MirroredX() => new QuadraticBezierShape(
        A with { X = -A.X },
        B with { X = -B.X },
        C with { X = -C.X },
        RadiusStart,
        RadiusEnd);

    private static Vector2 Project2D(Vector3 v, Vector3 ax, Vector3 ay) =>
        new(Vector3.Dot(v, ax), Vector3.Dot(v, ay));

    private static (Vector3 U, Vector3 V, Vector3 W) BuildBasis(Vector3 ab, Vector3 ac)
    {
        Vector3 primary = ac.LengthSquared() >= ab.LengthSquared() ? ac : ab;
        Vector3 u = primary.LengthSquared() > 1e-10f ? Vector3.Normalize(primary) : Vector3.UnitX;
        Vector3 normal = Vector3.Cross(ab, ac);
        if (normal.LengthSquared() < 1e-10f)
        {
            Vector3 fallback = MathF.Abs(u.Y) < 0.9f ? Vector3.UnitY : Vector3.UnitZ;
            Vector3 w0 = Vector3.Normalize(Vector3.Cross(u, fallback));
            return (u, Vector3.Cross(w0, u), w0);
        }

        Vector3 w = Vector3.Normalize(normal);
        Vector3 v = Vector3.Cross(w, u);
        return (u, v, w);
    }

    private static (float DistSq, float T) ClosestPoint2D(Vector2 pos, Vector2 b, Vector2 c)
    {
        Vector2 aCoeff = b;
        Vector2 bCoeff = c - (2f * b);
        Vector2 dCoeff = -pos;
        float bb = Vector2.Dot(bCoeff, bCoeff);
        if (bb < 1e-8f)
        {
            float cc = Vector2.Dot(c, c);
            float tLin = cc > 1e-10f ? Math.Clamp(Vector2.Dot(pos, c) / cc, 0f, 1f) : 0f;
            Vector2 delta = pos - (c * tLin);
            return (delta.LengthSquared(), tLin);
        }

        Vector2 cCoeff = 2f * aCoeff;
        float kk = 1f / bb;
        float kx = kk * Vector2.Dot(aCoeff, bCoeff);
        float ky = kk * ((2f * Vector2.Dot(aCoeff, aCoeff)) + Vector2.Dot(dCoeff, bCoeff)) / 3f;
        float kz = kk * Vector2.Dot(dCoeff, aCoeff);
        float p = ky - (kx * kx);
        float q = (kx * ((2f * kx * kx) - (3f * ky))) + kz;
        float h = (q * q) + (4f * p * p * p);
        if (h >= 0f)
        {
            return SingleRoot(dCoeff, cCoeff, bCoeff, kx, q, h);
        }

        return ThreeRoots(dCoeff, cCoeff, bCoeff, kx, p, q);
    }

    private static (float DistSq, float T) SingleRoot(Vector2 d, Vector2 c, Vector2 b, float kx, float q, float h)
    {
        float root = MathF.Sqrt(h);
        float x0 = (root - q) * 0.5f;
        float x1 = (-root - q) * 0.5f;
        float u0 = MathF.CopySign(MathF.Cbrt(MathF.Abs(x0)), x0);
        float u1 = MathF.CopySign(MathF.Cbrt(MathF.Abs(x1)), x1);
        float t = Math.Clamp(u0 + u1 - kx, 0f, 1f);
        Vector2 qv = d + ((c + (b * t)) * t);
        return (qv.LengthSquared(), t);
    }

    private static (float DistSq, float T) ThreeRoots(Vector2 d, Vector2 c, Vector2 b, float kx, float p, float q)
    {
        float z = MathF.Sqrt(-p);
        float v = MathF.Acos(Math.Clamp(q / (p * z * 2f), -1f, 1f)) / 3f;
        float m = MathF.Cos(v);
        float n = MathF.Sin(v) * 1.732050808f;
        float t0 = Math.Clamp(((m + m) * z) - kx, 0f, 1f);
        float t1 = Math.Clamp(((-n - m) * z) - kx, 0f, 1f);
        float d0 = (d + ((c + (b * t0)) * t0)).LengthSquared();
        float d1 = (d + ((c + (b * t1)) * t1)).LengthSquared();
        return d0 <= d1 ? (d0, t0) : (d1, t1);
    }
}
