using System.Numerics;
using PixelForge.Sdf;

/// <summary>
/// Local-space triangles (three corners each, with per-corner normals) in one material. The primitives are the
/// hard-surface vocabulary of the unit designs: chamfered boxes, lathed shells, swept tubes and bevelled extrusions.
/// </summary>
public sealed class Shape
{
    public Shape(MaterialSlot slot) => Slot = slot;

    public MaterialSlot Slot { get; }

    public List<Vector3> P { get; } = [];

    public List<Vector3> N { get; } = [];

    public Shape Tri(Vector3 a, Vector3 b, Vector3 c, Vector3 na, Vector3 nb, Vector3 nc)
    {
        P.Add(a); P.Add(b); P.Add(c);
        N.Add(na); N.Add(nb); N.Add(nc);
        return this;
    }

    public Shape Flat(Vector3 a, Vector3 b, Vector3 c, Vector3 outward)
    {
        Vector3 n = Vector3.Cross(b - a, c - a);
        if (n.LengthSquared() < 1e-14f) return this;
        n = Vector3.Normalize(n);
        if (Vector3.Dot(n, outward) < 0) n = -n;
        return Tri(a, b, c, n, n, n);
    }

    public Shape Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 outward) => Flat(a, b, c, outward).Flat(a, c, d, outward);

    /// <summary>A copy moved by <paramref name="m"/>; normals use the inverse transpose so scaled shapes stay lit correctly.</summary>
    public Shape Moved(Matrix4x4 m)
    {
        Matrix4x4.Invert(m, out Matrix4x4 inv);
        Matrix4x4 nm = Matrix4x4.Transpose(inv);
        bool flip = m.GetDeterminant() < 0;
        var s = new Shape(Slot);
        for (int i = 0; i < P.Count; i += 3)
        {
            int b = flip ? i + 2 : i + 1, c = flip ? i + 1 : i + 2;
            s.Tri(Vector3.Transform(P[i], m), Vector3.Transform(P[b], m), Vector3.Transform(P[c], m),
                Dir(N[i], nm), Dir(N[b], nm), Dir(N[c], nm));
        }
        return s;
    }

    public Shape Append(Shape other)
    {
        P.AddRange(other.P); N.AddRange(other.N);
        return this;
    }

    private static Vector3 Dir(Vector3 n, Matrix4x4 nm)
    {
        Vector3 v = Vector3.TransformNormal(n, nm);
        return v.LengthSquared() > 1e-14f ? Vector3.Normalize(v) : n;
    }

    /// <summary>A box of full extents <paramref name="size"/> centred on the origin, every edge cut by a flat chamfer.</summary>
    public static Shape Box(MaterialSlot slot, Vector3 size, float bevel)
    {
        var s = new Shape(slot);
        Vector3 h = size * 0.5f;
        float b = MathF.Min(bevel, MathF.Min(h.X, MathF.Min(h.Y, h.Z)) * 0.45f);
        Vector3 i = h - new Vector3(b);
        for (int axis = 0; axis < 3; axis++)
        {
            for (int sign = -1; sign <= 1; sign += 2)
            {
                int u = (axis + 1) % 3, v = (axis + 2) % 3;
                Vector3 V(float fu, float fv) => Compose(axis, sign * Get(h, axis), u, fu * Get(i, u), v, fv * Get(i, v));
                s.Quad(V(-1, -1), V(1, -1), V(1, 1), V(-1, 1), Compose(axis, sign, u, 0, v, 0));
            }
        }
        for (int e = 0; e < 3; e++)
        {
            int a = (e + 1) % 3, c = (e + 2) % 3;
            foreach (int sa in new[] { -1, 1 })
            {
                foreach (int sc in new[] { -1, 1 })
                {
                    Vector3 P1(float t) => Compose(a, sa * Get(h, a), c, sc * Get(i, c), e, t * Get(i, e));
                    Vector3 P2(float t) => Compose(a, sa * Get(i, a), c, sc * Get(h, c), e, t * Get(i, e));
                    s.Quad(P1(-1), P1(1), P2(1), P2(-1), Compose(a, sa, c, sc, e, 0));
                }
            }
        }
        foreach (int sx in new[] { -1, 1 })
        {
            foreach (int sy in new[] { -1, 1 })
            {
                foreach (int sz in new[] { -1, 1 })
                {
                    s.Flat(new(sx * h.X, sy * i.Y, sz * i.Z), new(sx * i.X, sy * h.Y, sz * i.Z), new(sx * i.X, sy * i.Y, sz * h.Z), new(sx, sy, sz));
                }
            }
        }
        return s;
    }

    private static float Get(Vector3 v, int axis) => axis == 0 ? v.X : axis == 1 ? v.Y : v.Z;

    private static Vector3 Compose(int a, float va, int b, float vb, int c, float vc)
    {
        var r = new float[3];
        r[a] = va; r[b] = vb; r[c] = vc;
        return new Vector3(r[0], r[1], r[2]);
    }

    /// <summary>
    /// Revolves a (radius, height) profile, bottom to top, about local Y. Facets stay hard along the profile unless
    /// <paramref name="smoothProfile"/>; around the axis they are smooth unless <paramref name="faceted"/>.
    /// <paramref name="radii"/> squashes the revolution into an ellipse (X, Z); a sweep below 360 leaves an open shell.
    /// </summary>
    public static Shape Lathe(MaterialSlot slot, IReadOnlyList<Vector2> profile, int segments, bool smoothProfile = false,
        bool faceted = false, Vector2? radii = null, float sweepDegrees = 360f, float startDegrees = 0f,
        Func<int, float, float>? dipY = null)
    {
        var s = new Shape(slot);
        Vector2 e = radii ?? Vector2.One;
        int n = profile.Count;
        var segNormal = new Vector2[n - 1];
        for (int k = 0; k < n - 1; k++)
        {
            Vector2 t = profile[k + 1] - profile[k];
            segNormal[k] = t.LengthSquared() > 1e-12f ? Vector2.Normalize(new Vector2(t.Y, -t.X)) : Vector2.UnitX;
        }
        Vector2 VertexNormal(int k, int seg)
        {
            if (!smoothProfile) return segNormal[seg];
            Vector2 sum = segNormal[Math.Clamp(k - 1, 0, n - 2)] + segNormal[Math.Clamp(k, 0, n - 2)];
            return sum.LengthSquared() > 1e-12f ? Vector2.Normalize(sum) : segNormal[seg];
        }
        Vector3 At(Vector2 p, float ang, int k) =>
            new(p.X * MathF.Cos(ang) * e.X, p.Y - (dipY?.Invoke(k, ang) ?? 0f), p.X * MathF.Sin(ang) * e.Y);
        Vector3 Nrm(Vector2 nn, float ang) => Vector3.Normalize(new Vector3(nn.X * MathF.Cos(ang) / e.X, nn.Y, nn.X * MathF.Sin(ang) / e.Y));
        float start = startDegrees * MathF.PI / 180f, sweep = sweepDegrees * MathF.PI / 180f;
        for (int j = 0; j < segments; j++)
        {
            float a0 = start + (sweep * j / segments), a1 = start + (sweep * (j + 1) / segments), am = (a0 + a1) * 0.5f;
            for (int k = 0; k < n - 1; k++)
            {
                Vector2 p0 = profile[k], p1 = profile[k + 1];
                Vector2 n0 = VertexNormal(k, k), n1 = VertexNormal(k + 1, k);
                Vector3 A = At(p0, a0, k), B = At(p1, a0, k + 1), C = At(p1, a1, k + 1), D = At(p0, a1, k);
                Vector3 nA = Nrm(n0, faceted ? am : a0), nB = Nrm(n1, faceted ? am : a0), nC = Nrm(n1, faceted ? am : a1), nD = Nrm(n0, faceted ? am : a1);
                if (Vector3.DistanceSquared(B, C) > 1e-12f) s.Tri(A, B, C, nA, nB, nC);
                if (Vector3.DistanceSquared(A, D) > 1e-12f) s.Tri(A, C, D, nA, nC, nD);
            }
        }
        return s;
    }

    public static Shape Ellipsoid(MaterialSlot slot, Vector3 radii, int segments = 14, int rings = 8)
    {
        var profile = new List<Vector2>();
        for (int k = 0; k <= rings; k++)
        {
            float a = -MathF.PI / 2 + (MathF.PI * k / rings);
            profile.Add(new Vector2(MathF.Cos(a), MathF.Sin(a)));
        }
        return Lathe(slot, profile, segments, smoothProfile: true).Moved(Matrix4x4.CreateScale(radii));
    }

    /// <summary>
    /// Sweeps an elliptical cross-section along a path with per-point radii; <paramref name="flatten"/> squashes the
    /// section across <paramref name="up"/> (1 = round, 0.2 = a strap or blade). Ends with radius above zero are capped.
    /// </summary>
    public static Shape Tube(MaterialSlot slot, IReadOnlyList<Vector3> path, IReadOnlyList<float> radius, int sides,
        float flatten = 1f, Vector3? up = null, bool faceted = false)
    {
        var s = new Shape(slot);
        int n = path.Count;
        var tangents = new Vector3[n];
        for (int k = 0; k < n; k++) tangents[k] = Vector3.Normalize(path[Math.Min(n - 1, k + 1)] - path[Math.Max(0, k - 1)]);
        Vector3 refUp = up ?? (MathF.Abs(tangents[0].Y) > 0.9f ? Vector3.UnitZ : Vector3.UnitY);
        var nAxis = new Vector3[n];
        var bAxis = new Vector3[n];
        Vector3 prev = Vector3.Normalize(refUp - (Vector3.Dot(refUp, tangents[0]) * tangents[0]));
        for (int k = 0; k < n; k++)
        {
            Vector3 t = tangents[k];
            Vector3 nn = prev - (Vector3.Dot(prev, t) * t);
            nn = nn.LengthSquared() > 1e-10f ? Vector3.Normalize(nn) : prev;
            nAxis[k] = nn;
            bAxis[k] = Vector3.Cross(t, nn);
            prev = nn;
        }
        Vector3 Ring(int k, float phi) => path[k] + (radius[k] * ((MathF.Cos(phi) * bAxis[k]) + (flatten * MathF.Sin(phi) * nAxis[k])));
        Vector3 RingN(int k, float phi) => Vector3.Normalize((flatten * MathF.Cos(phi) * bAxis[k]) + (MathF.Sin(phi) * nAxis[k]));
        for (int k = 0; k < n - 1; k++)
        {
            for (int j = 0; j < sides; j++)
            {
                float p0 = MathF.Tau * j / sides, p1 = MathF.Tau * (j + 1) / sides, pm = (p0 + p1) / 2;
                Vector3 A = Ring(k, p0), B = Ring(k + 1, p0), C = Ring(k + 1, p1), D = Ring(k, p1);
                if (faceted)
                {
                    Vector3 o = RingN(k, pm);
                    s.Quad(A, B, C, D, o);
                }
                else
                {
                    s.Tri(A, B, C, RingN(k, p0), RingN(k + 1, p0), RingN(k + 1, p1));
                    s.Tri(A, C, D, RingN(k, p0), RingN(k + 1, p1), RingN(k, p1));
                }
            }
        }
        Cap(s, 0, -tangents[0]);
        Cap(s, n - 1, tangents[n - 1]);
        return s;

        void Cap(Shape shape, int k, Vector3 normal)
        {
            if (radius[k] <= 1e-5f) return;
            for (int j = 0; j < sides; j++)
            {
                float p0 = MathF.Tau * j / sides, p1 = MathF.Tau * (j + 1) / sides;
                shape.Flat(path[k], Ring(k, p0), Ring(k, p1), normal);
            }
        }
    }

    /// <summary>
    /// Sweeps an elliptical section with per-point half-width (across <paramref name="up"/>) and half-height (along it):
    /// creature torsos with a deep chest and a tucked belly, muzzles, tapering necks.
    /// </summary>
    public static Shape Sweep(MaterialSlot slot, IReadOnlyList<Vector3> path, IReadOnlyList<float> halfWidth, IReadOnlyList<float> halfHeight, int sides, Vector3 up)
    {
        var s = new Shape(slot);
        int n = path.Count;
        var t = new Vector3[n];
        var nn = new Vector3[n];
        var bb = new Vector3[n];
        for (int k = 0; k < n; k++)
        {
            t[k] = Vector3.Normalize(path[Math.Min(n - 1, k + 1)] - path[Math.Max(0, k - 1)]);
            Vector3 u = up - (Vector3.Dot(up, t[k]) * t[k]);
            nn[k] = Vector3.Normalize(u);
            bb[k] = Vector3.Cross(t[k], nn[k]);
        }
        var ring = new Vector3[n, sides];
        for (int k = 0; k < n; k++)
        {
            for (int j = 0; j < sides; j++)
            {
                float phi = MathF.Tau * j / sides;
                ring[k, j] = path[k] + (halfWidth[k] * MathF.Cos(phi) * bb[k]) + (halfHeight[k] * MathF.Sin(phi) * nn[k]);
            }
        }
        var normal = new Vector3[n, sides];
        for (int k = 0; k < n; k++)
        {
            for (int j = 0; j < sides; j++)
            {
                Vector3 along = ring[Math.Min(n - 1, k + 1), j] - ring[Math.Max(0, k - 1), j];
                Vector3 around = ring[k, (j + 1) % sides] - ring[k, (j + sides - 1) % sides];
                Vector3 c = Vector3.Cross(around, along);
                Vector3 outward = ring[k, j] - path[k];
                normal[k, j] = c.LengthSquared() > 1e-14f ? Vector3.Normalize(Vector3.Dot(c, outward) < 0 ? -c : c) : Vector3.Normalize(outward);
            }
        }
        for (int k = 0; k < n - 1; k++)
        {
            for (int j = 0; j < sides; j++)
            {
                int m = (j + 1) % sides;
                s.Tri(ring[k, j], ring[k + 1, j], ring[k + 1, m], normal[k, j], normal[k + 1, j], normal[k + 1, m]);
                s.Tri(ring[k, j], ring[k + 1, m], ring[k, m], normal[k, j], normal[k + 1, m], normal[k, m]);
            }
        }
        for (int j = 0; j < sides; j++)
        {
            int m = (j + 1) % sides;
            s.Flat(path[0], ring[0, j], ring[0, m], -t[0]);
            s.Flat(path[n - 1], ring[n - 1, j], ring[n - 1, m], t[n - 1]);
        }
        return s;
    }

    /// <summary>A flat wall-less front/back inlay polygon with strictly flat ±Z normals.</summary>
    public static Shape Inlay(MaterialSlot slot, IReadOnlyList<Vector2> outline, float depth)
    {
        var s = new Shape(slot);
        var p = outline.ToList();
        if (SignedArea(p) < 0) p.Reverse();
        float h = depth * 0.5f;
        foreach (var (i0, i1, i2) in Triangulate(p))
        {
            s.Tri(V(p[i0], h), V(p[i1], h), V(p[i2], h), Vector3.UnitZ, Vector3.UnitZ, Vector3.UnitZ);
            s.Tri(V(p[i0], -h), V(p[i2], -h), V(p[i1], -h), -Vector3.UnitZ, -Vector3.UnitZ, -Vector3.UnitZ);
        }
        return s;

        static Vector3 V(Vector2 q, float z) => new(q.X, q.Y, z);
    }

    /// <summary>A flat-faced blade or shield slab: crisp front/back inlay faces plus split perimeter side quads carrying strictly flat ±Z normals.</summary>
    public static Shape BladeSlab(MaterialSlot slot, IReadOnlyList<Vector2> outline, float depth)
    {
        var s = Inlay(slot, outline, depth);
        var p = outline.ToList();
        if (SignedArea(p) < 0) p.Reverse();
        float h = depth * 0.5f;
        for (int k = 0; k < p.Count; k++)
        {
            int m = (k + 1) % p.Count;
            Vector3 f0 = new(p[k].X, p[k].Y, h), f1 = new(p[m].X, p[m].Y, h);
            Vector3 m0 = new(p[k].X, p[k].Y, 0f), m1 = new(p[m].X, p[m].Y, 0f);
            Vector3 b0 = new(p[k].X, p[k].Y, -h), b1 = new(p[m].X, p[m].Y, -h);
            s.Tri(f0, m0, m1, Vector3.UnitZ, Vector3.UnitZ, Vector3.UnitZ);
            s.Tri(f0, m1, f1, Vector3.UnitZ, Vector3.UnitZ, Vector3.UnitZ);
            s.Tri(m0, b0, b1, -Vector3.UnitZ, -Vector3.UnitZ, -Vector3.UnitZ);
            s.Tri(m0, b1, m1, -Vector3.UnitZ, -Vector3.UnitZ, -Vector3.UnitZ);
        }
        return s;
    }

    /// <summary>A bevelled slab: the outline (any simple polygon, in X/Y) extruded <paramref name="depth"/> along Z, centred.</summary>
    public static Shape Extrude(MaterialSlot slot, IReadOnlyList<Vector2> outline, float depth, float bevel)
    {
        var s = new Shape(slot);
        var p = outline.ToList();
        if (SignedArea(p) < 0) p.Reverse();
        float h = depth * 0.5f, b = MathF.Min(bevel, h * 0.9f);
        var inner = b > 0 ? Inset(p, b) : p;
        int n = p.Count;
        foreach (var (i0, i1, i2) in Triangulate(inner))
        {
            s.Flat(V(inner[i0], h), V(inner[i1], h), V(inner[i2], h), Vector3.UnitZ);
            s.Flat(V(inner[i0], -h), V(inner[i2], -h), V(inner[i1], -h), -Vector3.UnitZ);
        }
        for (int k = 0; k < n; k++)
        {
            int m = (k + 1) % n;
            Vector2 edge = p[m] - p[k];
            Vector3 outward = new(edge.Y, -edge.X, 0);
            if (b > 0)
            {
                s.Quad(V(inner[k], h), V(inner[m], h), V(p[m], h - b), V(p[k], h - b), outward + new Vector3(0, 0, outward.Length()));
                s.Quad(V(p[k], -h + b), V(p[m], -h + b), V(inner[m], -h), V(inner[k], -h), outward - new Vector3(0, 0, outward.Length()));
            }
            s.Quad(V(p[k], h - b), V(p[m], h - b), V(p[m], -h + b), V(p[k], -h + b), outward);
        }
        return s;

        static Vector3 V(Vector2 q, float z) => new(q.X, q.Y, z);
    }

    private static float SignedArea(IReadOnlyList<Vector2> p)
    {
        float a = 0;
        for (int k = 0; k < p.Count; k++) { Vector2 u = p[k], v = p[(k + 1) % p.Count]; a += (u.X * v.Y) - (v.X * u.Y); }
        return a * 0.5f;
    }

    private static List<Vector2> Inset(IReadOnlyList<Vector2> p, float d)
    {
        int n = p.Count;
        var r = new List<Vector2>(n);
        for (int k = 0; k < n; k++)
        {
            Vector2 a = p[(k + n - 1) % n], c = p[k], e = p[(k + 1) % n];
            Vector2 n1 = Vector2.Normalize(new Vector2(-(c - a).Y, (c - a).X)), n2 = Vector2.Normalize(new Vector2(-(e - c).Y, (e - c).X));
            Vector2 m = n1 + n2;
            m = m.LengthSquared() > 1e-8f ? Vector2.Normalize(m) : n1;
            float len = d / MathF.Max(0.35f, Vector2.Dot(m, n1));
            r.Add(c + (m * len));
        }
        return r;
    }

    private static IEnumerable<(int, int, int)> Triangulate(IReadOnlyList<Vector2> p)
    {
        var idx = Enumerable.Range(0, p.Count).ToList();
        int guard = 0;
        while (idx.Count > 3 && guard++ < 1000)
        {
            bool cut = false;
            for (int k = 0; k < idx.Count; k++)
            {
                int a = idx[(k + idx.Count - 1) % idx.Count], b = idx[k], c = idx[(k + 1) % idx.Count];
                if (Cross(p[b] - p[a], p[c] - p[b]) <= 0) continue;
                bool inside = idx.Any(o => o != a && o != b && o != c && InTri(p[o], p[a], p[b], p[c]));
                if (inside) continue;
                yield return (a, b, c);
                idx.RemoveAt(k);
                cut = true;
                break;
            }
            if (!cut) break;
        }
        if (idx.Count == 3) yield return (idx[0], idx[1], idx[2]);
    }

    private static float Cross(Vector2 a, Vector2 b) => (a.X * b.Y) - (a.Y * b.X);

    private static bool InTri(Vector2 q, Vector2 a, Vector2 b, Vector2 c) =>
        Cross(b - a, q - a) > 0 && Cross(c - b, q - b) > 0 && Cross(a - c, q - c) > 0;
}
