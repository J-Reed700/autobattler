using System.Collections.Immutable;
using System.Numerics;

namespace PixelForge.Sdf;

/// <summary>
/// Arbitrary 2D polygon in the XY plane extruded along ±Z with optional bevel rounding.
/// </summary>
public sealed record PolygonExtrudeShape : ISdfShape
{
    /// <summary>Gets the 2D vertices defining the polygon silhouette in the XY plane.</summary>
    public ImmutableArray<Vector2> Vertices { get; }

    /// <summary>Gets the half-thickness of the extrusion along the Z axis.</summary>
    public float HalfDepth { get; }

    /// <summary>Gets the edge bevel radius.</summary>
    public float Bevel { get; }

    /// <inheritdoc />
    public float BoundingRadius { get; }

    /// <summary>
    /// Initializes a new <see cref="PolygonExtrudeShape"/>.
    /// </summary>
    /// <param name="vertices">At least three 2D vertices defining the closed polygon.</param>
    /// <param name="halfDepth">Half-extent along ±Z (must be positive).</param>
    /// <param name="bevel">Edge bevel rounding radius.</param>
    public PolygonExtrudeShape(ImmutableArray<Vector2> vertices, float halfDepth, float bevel = 0f)
    {
        if (vertices.IsDefault || vertices.Length < 3)
            throw new ArgumentException("PolygonExtrudeShape requires at least 3 vertices.", nameof(vertices));
        if (halfDepth <= 0f)
            throw new ArgumentOutOfRangeException(nameof(halfDepth), halfDepth, "HalfDepth must be positive.");

        Vertices = vertices;
        HalfDepth = halfDepth;
        Bevel = Math.Clamp(bevel, 0f, halfDepth * 0.99f);
        BoundingRadius = MathF.Sqrt(MaxRadiusSquared(vertices) + (HalfDepth * HalfDepth)) + Bevel + 0.01f;
    }

    /// <inheritdoc />
    public float Distance(Vector3 p)
    {
        float d2 = Poly2D(Vertices, new Vector2(p.X, p.Y)) + Bevel;
        Vector2 w = new(d2, MathF.Abs(p.Z) - HalfDepth + Bevel);
        return MathF.Min(MathF.Max(w.X, w.Y), 0f) + Vector2.Max(w, Vector2.Zero).Length() - Bevel;
    }

    /// <inheritdoc />
    public ISdfShape MirroredX()
    {
        var flipped = ImmutableArray.CreateBuilder<Vector2>(Vertices.Length);
        for (int i = Vertices.Length - 1; i >= 0; i--)
            flipped.Add(new Vector2(-Vertices[i].X, Vertices[i].Y));
        return new PolygonExtrudeShape(flipped.MoveToImmutable(), HalfDepth, Bevel);
    }

    /// <summary>
    /// Computes the exact signed distance from <paramref name="p"/> to a closed 2D polygon
    /// (negative inside, positive outside).
    /// </summary>
    internal static float Poly2D(ImmutableArray<Vector2> v, Vector2 p)
    {
        int n = v.Length;
        float d = (p - v[0]).LengthSquared();
        float s = 1f;
        for (int i = 0, j = n - 1; i < n; j = i, i++)
        {
            Vector2 e = v[j] - v[i];
            Vector2 w = p - v[i];
            float ee = Vector2.Dot(e, e);
            if (ee > 1e-12f)
            {
                Vector2 b = w - (e * Math.Clamp(Vector2.Dot(w, e) / ee, 0f, 1f));
                d = MathF.Min(d, b.LengthSquared());
            }
            if (CrossesEdge(p, v[i], v[j], e, w))
                s = -s;
        }
        return s * MathF.Sqrt(d);
    }

    internal static float MaxRadiusSquared(ImmutableArray<Vector2> v)
    {
        float max = 0f;
        for (int i = 0; i < v.Length; i++)
            max = MathF.Max(max, v[i].LengthSquared());
        return max;
    }

    private static bool CrossesEdge(Vector2 p, Vector2 vi, Vector2 vj, Vector2 e, Vector2 w)
    {
        bool c0 = p.Y >= vi.Y;
        bool c1 = p.Y < vj.Y;
        bool c2 = (e.X * w.Y) > (e.Y * w.X);
        return (c0 && c1 && c2) || (!c0 && !c1 && !c2);
    }
}
