using System.Numerics;
using PixelForge.Imaging;
using PixelForge.Rendering;
using PixelForge.Sdf;
using PixelForge.Shading;

/// <summary>Rasterises posed triangles into PixelForge's G-buffer, the same contract the SDF raymarcher fills.</summary>
public static class MeshRaster
{
    public static GBuffer Rasterize(IReadOnlyList<MeshTri> tris, OrthoCamera cam, IReadOnlyDictionary<Rgba32, MaterialSlot> map, ShadowMap shadow, int ss) =>
        RasterizeWithPalette(tris, cam, map, shadow, ss, null);

    public static GBuffer RasterizeWithPalette(IReadOnlyList<MeshTri> tris, OrthoCamera cam, IReadOnlyDictionary<Rgba32, MaterialSlot> map, ShadowMap shadow, int ss, ScenePalette? palette)
    {
        int w = cam.Width * ss, h = cam.Height * ss;
        var depth = new float[w * h];
        var owner = new int[w * h];
        var bary = new Vector3[w * h];
        Array.Fill(depth, float.PositiveInfinity);
        Array.Fill(owner, -1);
        float back = OrthoCamera.MaxDistance * 0.5f, inv = 1f / cam.PixelWorldSize;
        Vector3 Project(Vector3 p)
        {
            Vector3 d = p - cam.Target;
            return new(((Vector3.Dot(d, cam.Right) * inv) + (cam.Width * 0.5f)) * ss, ((cam.Height * 0.5f) - (Vector3.Dot(d, cam.Up) * inv)) * ss, Vector3.Dot(d, cam.Forward) + back);
        }
        for (int i = 0; i < tris.Count; i++)
        {
            Fill(Project(tris[i].A), Project(tris[i].B), Project(tris[i].C), i, w, h, depth, owner, bary);
        }
        return Resolve(tris, cam, map, palette, shadow, ss, depth, owner, bary);
    }

    internal static void Fill(Vector3 a, Vector3 b, Vector3 c, int id, int w, int h, float[] depth, int[] owner, Vector3[] bary)
    {
        float area = ((b.X - a.X) * (c.Y - a.Y)) - ((b.Y - a.Y) * (c.X - a.X));
        if (MathF.Abs(area) < 1e-9f) return;
        int x0 = Math.Max(0, (int)MathF.Floor(MathF.Min(a.X, MathF.Min(b.X, c.X))));
        int x1 = Math.Min(w - 1, (int)MathF.Ceiling(MathF.Max(a.X, MathF.Max(b.X, c.X))));
        int y0 = Math.Max(0, (int)MathF.Floor(MathF.Min(a.Y, MathF.Min(b.Y, c.Y))));
        int y1 = Math.Min(h - 1, (int)MathF.Ceiling(MathF.Max(a.Y, MathF.Max(b.Y, c.Y))));
        for (int y = y0; y <= y1; y++)
        {
            float py = y + 0.5f;
            for (int x = x0; x <= x1; x++)
            {
                float px = x + 0.5f;
                float w0 = (((c.X - b.X) * (py - b.Y)) - ((c.Y - b.Y) * (px - b.X))) / area;
                float w1 = (((a.X - c.X) * (py - c.Y)) - ((a.Y - c.Y) * (px - c.X))) / area;
                float w2 = 1f - w0 - w1;
                if (w0 < -1e-5f || w1 < -1e-5f || w2 < -1e-5f) continue;
                float z = (w0 * a.Z) + (w1 * b.Z) + (w2 * c.Z);
                int k = (y * w) + x;
                if (z >= depth[k]) continue;
                depth[k] = z;
                owner[k] = id;
                bary[k] = new Vector3(w0, w1, w2);
            }
        }
    }

    private static GBuffer Resolve(IReadOnlyList<MeshTri> tris, OrthoCamera cam, IReadOnlyDictionary<Rgba32, MaterialSlot> map, ScenePalette? palette, ShadowMap shadow, int ss, float[] depth, int[] owner, Vector3[] bary)
    {
        var buffer = new GBuffer(cam.Width, cam.Height);
        int w = cam.Width * ss, centre = ss / 2;
        float frontTol = cam.PixelWorldSize * 2.5f;
        Parallel.For(0, cam.Height, y =>
        {
            Span<int> sampleIdx = stackalloc int[16];
            for (int x = 0; x < cam.Width; x++)
            {
                int hits = 0;
                float minDepth = float.PositiveInfinity;
                for (int sy = 0; sy < ss; sy++)
                {
                    for (int sx = 0; sx < ss; sx++)
                    {
                        int k = (((y * ss) + sy) * w) + (x * ss) + sx;
                        if (owner[k] < 0) continue;
                        if (hits < sampleIdx.Length) sampleIdx[hits] = k;
                        hits++;
                        if (depth[k] < minDepth) minDepth = depth[k];
                    }
                }
                int c = (((y * ss) + centre) * w) + (x * ss) + centre;
                bool centreHit = owner[c] >= 0;
                if (!centreHit && hits * 2 < ss * ss) continue;
                int maj = PickMajoritySample(sampleIdx[..Math.Min(hits, sampleIdx.Length)], c, minDepth + frontTol, tris, map, palette, depth, owner, out int majCount);
                int pick = maj;
                if (centreHit)
                {
                    MeshTri ct = tris[owner[c]], mt = tris[owner[maj]];
                    MaterialSlot cs = map[ct.Swatch], ms = map[mt.Swatch];
                    bool protectedCentre = cs is MaterialSlot.Skin or MaterialSlot.Abyss || (palette is not null && palette[cs].Emissive);
                    bool overrideSeam = !protectedCentre && hits >= 7 && majCount >= 7 && (ms != cs || mt.GroupId != ct.GroupId);
                    pick = overrideSeam ? maj : c;
                }
                buffer[x, y] = Texel(tris[owner[pick]], bary[pick], depth[pick], cam, map, shadow);
            }
        });
        return buffer;
    }

    private static int PickMajoritySample(ReadOnlySpan<int> samples, int centre, float maxDepth, IReadOnlyList<MeshTri> tris, IReadOnlyDictionary<Rgba32, MaterialSlot> map, ScenePalette? palette, float[] depth, int[] owner, out int bestWeight)
    {
        int bestPick = samples[0];
        bestWeight = -1;
        float bestClusterDepth = float.PositiveInfinity;
        for (int i = 0; i < samples.Length; i++)
        {
            int ki = samples[i];
            if (depth[ki] > maxDepth) continue;
            MeshTri ti = tris[owner[ki]];
            MaterialSlot slot = map[ti.Swatch];
            int grp = ti.GroupId;
            bool emissive = palette is not null && palette[slot].Emissive;
            int count = emissive ? 1 : 0;
            float clusterNearest = depth[ki];
            int clusterRep = ki == centre ? ki : ki;
            for (int j = 0; j < samples.Length; j++)
            {
                int kj = samples[j];
                if (depth[kj] > maxDepth) continue;
                MeshTri tj = tris[owner[kj]];
                if (map[tj.Swatch] == slot && tj.GroupId == grp)
                {
                    count++;
                    if (kj == centre) clusterRep = centre;
                    else if (clusterRep != centre && depth[kj] < clusterNearest) clusterRep = kj;
                    if (depth[kj] < clusterNearest) clusterNearest = depth[kj];
                }
            }
            if (count > bestWeight || (count == bestWeight && clusterNearest < bestClusterDepth))
            {
                bestWeight = count;
                bestClusterDepth = clusterNearest;
                bestPick = clusterRep;
            }
        }
        return bestWeight >= 0 ? bestPick : (owner[centre] >= 0 ? centre : samples[0]);
    }

    private static GBufferTexel Texel(MeshTri t, Vector3 b, float depth, OrthoCamera cam, IReadOnlyDictionary<Rgba32, MaterialSlot> map, ShadowMap shadow)
    {
        Vector3 pos = (t.A * b.X) + (t.B * b.Y) + (t.C * b.Z);
        Vector3 n = (t.NA * b.X) + (t.NB * b.Y) + (t.NC * b.Z);
        n = n.LengthSquared() < 1e-12f ? Vector3.Normalize(Vector3.Cross(t.B - t.A, t.C - t.A)) : Vector3.Normalize(n);
        if (Vector3.Dot(n, cam.Forward) > 0f) n = -n;
        var surface = new SurfaceSample(pos, n, map[t.Swatch], t.GroupId);
        return new GBufferTexel(true, depth, surface, new TexelLighting(1f, shadow.Lit(pos, n)));
    }

    /// <summary>Darkens texels with nearer geometry close around them on screen using normal-aware multi-radius cavity SSAO.</summary>
    public static void ScreenOcclusion(GBuffer buffer, float pixel) => ScreenOcclusionWithPalette(buffer, pixel, null);

    /// <summary>Normal-aware multi-radius cavity SSAO skipping emissive surfaces and softening skin attenuation.</summary>
    public static void ScreenOcclusionWithPalette(GBuffer buffer, float pixel, ScenePalette? palette)
    {
        var src = new GBufferTexel[buffer.Width, buffer.Height];
        for (int y = 0; y < buffer.Height; y++) for (int x = 0; x < buffer.Width; x++) src[x, y] = buffer[x, y];
        (int, int)[] dirs = [(1, 0), (-1, 0), (0, 1), (0, -1), (1, 1), (-1, 1), (1, -1), (-1, -1)];
        int[] radii = [1, 2, 3, 5];
        float radius = pixel * 6.5f;
        for (int y = 0; y < buffer.Height; y++)
        {
            for (int x = 0; x < buffer.Width; x++)
            {
                GBufferTexel t = src[x, y];
                if (!t.Hit || (palette is not null && palette[t.Material].Emissive)) continue;
                float occSum = 0f;
                int samples = 0;
                foreach ((int dx, int dy) in dirs)
                {
                    foreach (int r in radii)
                    {
                        int qx = x + (dx * r), qy = y + (dy * r);
                        if (qx < 0 || qy < 0 || qx >= buffer.Width || qy >= buffer.Height) continue;
                        samples++;
                        GBufferTexel q = src[qx, qy];
                        if (!q.Hit) continue;
                        float gap = t.Depth - q.Depth;
                        if (gap <= pixel * 0.4f) continue;
                        Vector3 v = q.Position - t.Position;
                        float d = v.Length();
                        if (d < 1e-5f || d > radius * 3.5f) continue;
                        float ndot = MathF.Max(0f, Vector3.Dot(t.Normal, v / d) - 0.18f);
                        float falloff = 1f / (1f + ((d / radius) * (d / radius)));
                        occSum += ndot * falloff * 1.75f;
                    }
                }
                float rawOcc = samples == 0 ? 1f : Math.Clamp(1f - (occSum / samples), 0.34f, 1f);
                float occ = t.Material == MaterialSlot.Skin ? float.Lerp(1f, rawOcc, 0.35f) : rawOcc;
                buffer[x, y] = t with { Lighting = t.Lighting with { Occlusion = occ } };
            }
        }
    }
}

/// <summary>Depth from the key light, so arms and helmets cast onto the bodies beneath them.</summary>
public sealed class ShadowMap
{
    private readonly Vector3 _r, _u, _f;
    private readonly float _u0, _v0, _cell;
    private readonly int _n;
    private readonly float[] _z;

    public ShadowMap(IReadOnlyList<MeshTri> tris, Vector3 toLight, int n)
    {
        _f = -Vector3.Normalize(toLight);
        _r = Vector3.Normalize(Vector3.Cross(_f, Vector3.UnitY));
        _u = Vector3.Cross(_r, _f);
        float minU = float.MaxValue, maxU = float.MinValue, minV = float.MaxValue, maxV = float.MinValue;
        foreach (Vector3 p in MeshProto.Points(tris))
        {
            float u = Vector3.Dot(p, _r), v = Vector3.Dot(p, _u);
            minU = MathF.Min(minU, u); maxU = MathF.Max(maxU, u); minV = MathF.Min(minV, v); maxV = MathF.Max(maxV, v);
        }
        _n = n;
        _cell = MathF.Max(maxU - minU, maxV - minV) / (n - 8);
        _u0 = minU - (4 * _cell);
        _v0 = minV - (4 * _cell);
        _z = new float[n * n];
        Array.Fill(_z, float.PositiveInfinity);
        var owner = new int[n * n];
        var bary = new Vector3[n * n];
        for (int i = 0; i < tris.Count; i++) MeshRaster.Fill(ToMap(tris[i].A), ToMap(tris[i].B), ToMap(tris[i].C), i, n, n, _z, owner, bary);
    }

    private Vector3 ToMap(Vector3 p) => new((Vector3.Dot(p, _r) - _u0) / _cell, (Vector3.Dot(p, _u) - _v0) / _cell, Vector3.Dot(p, _f));

    public float Lit(Vector3 p, Vector3 normal)
    {
        Vector3 m = ToMap(p);
        float cos = MathF.Abs(Vector3.Dot(normal, _f));
        float bias = _cell * (1.5f + (4f * (1f - cos)));
        int cx = (int)MathF.Floor(m.X), cy = (int)MathF.Floor(m.Y), lit = 0, total = 0;
        for (int dy = -1; dy <= 1; dy++)
        {
            for (int dx = -1; dx <= 1; dx++)
            {
                int x = cx + dx, y = cy + dy;
                if (x < 0 || y < 0 || x >= _n || y >= _n) continue;
                total++;
                if (m.Z - bias <= _z[(y * _n) + x]) lit++;
            }
        }
        return total == 0 ? 1f : lit / (float)total;
    }
}
