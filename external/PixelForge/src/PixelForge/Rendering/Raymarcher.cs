using System.Numerics;
using PixelForge.Sdf;

namespace PixelForge.Rendering;

/// <summary>Sphere-traces an <see cref="SdfModel"/> through an <see cref="OrthoCamera"/> into a <see cref="GBuffer"/>.</summary>
public sealed class Raymarcher
{
    private const float PixelCoverage = 0.28f;
    private const float SubPixelCoverage = 0.10f;
    private static readonly (float Dx, float Dy)[] RgssOffsets = [(-0.125f, -0.375f), (0.375f, -0.125f), (-0.375f, 0.125f), (0.125f, 0.375f)];

    private readonly SdfModel _model;
    private readonly MarchSettings _settings;
    private readonly Vector3 _toKeyLight;

    public Raymarcher(SdfModel model, MarchSettings settings, Vector3 toKeyLight)
    {
        _model = model ?? throw new ArgumentNullException(nameof(model));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _toKeyLight = Vector3.Normalize(toKeyLight);
    }

    public GBuffer Render(OrthoCamera camera)
    {
        ArgumentNullException.ThrowIfNull(camera);
        var buffer = new GBuffer(camera.Width, camera.Height);
        float footprint = MathF.Max(_settings.HitEpsilon, camera.PixelWorldSize * PixelCoverage);
        Parallel.For(0, camera.Height, y =>
        {
            for (int x = 0; x < camera.Width; x++)
            {
                (Vector3 origin, Vector3 direction) = camera.RayFor(x, y);
                buffer[x, y] = Trace(origin, direction, footprint);
            }
        });

        RefineBoundaries(buffer, camera);
        return buffer;
    }

    private void RefineBoundaries(GBuffer buffer, OrthoCamera camera)
    {
        GBuffer snapshot = CloneBuffer(buffer);
        float subFootprint = MathF.Max(_settings.HitEpsilon, camera.PixelWorldSize * SubPixelCoverage);
        Parallel.For(0, camera.Height, y =>
        {
            for (int x = 0; x < camera.Width; x++)
            {
                if (!HasDifferentOrthoNeighbor(snapshot, x, y))
                {
                    continue;
                }

                RefineBoundaryTexel(buffer, snapshot, camera, x, y, subFootprint);
            }
        });
    }

    private void RefineBoundaryTexel(GBuffer buffer, GBuffer snapshot, OrthoCamera camera, int x, int y, float subFootprint)
    {
        int hits = 0;
        float nearestDepth = float.MaxValue;
        Vector3 bestPos = Vector3.Zero;
        MaterialSlot bestMat = MaterialSlot.None;
        int bestGroup = 0;
        int bestBias = 0;
        foreach ((float dx, float dy) in RgssOffsets)
        {
            (Vector3 origin, Vector3 direction) = camera.RayForOffset(x + 0.5f + dx, y + 0.5f + dy);
            if (TraceHitOnly(origin, direction, subFootprint, out float depth, out Vector3 pos, out MaterialSlot mat, out int group, out int bias))
            {
                hits++;
                if (depth < nearestDepth)
                {
                    nearestDepth = depth;
                    bestPos = pos;
                    bestMat = mat;
                    bestGroup = group;
                    bestBias = bias;
                }
            }
        }

        if (!snapshot[x, y].Hit && hits >= 3)
        {
            buffer[x, y] = Shade(bestPos, nearestDepth, bestMat, bestGroup, bestBias);
        }
        else if (snapshot[x, y].Hit && hits == 0 && OrthoHitCount(snapshot, x, y) >= 2)
        {
            buffer[x, y] = GBufferTexel.Miss;
        }
    }

    private static GBuffer CloneBuffer(GBuffer source)
    {
        var copy = new GBuffer(source.Width, source.Height);
        for (int y = 0; y < source.Height; y++)
        {
            for (int x = 0; x < source.Width; x++)
            {
                copy[x, y] = source[x, y];
            }
        }

        return copy;
    }

    private static bool HasDifferentOrthoNeighbor(GBuffer buffer, int x, int y)
    {
        bool hit = buffer[x, y].Hit;
        return buffer.At(x + 1, y).Hit != hit
            || buffer.At(x - 1, y).Hit != hit
            || buffer.At(x, y + 1).Hit != hit
            || buffer.At(x, y - 1).Hit != hit;
    }

    private static int OrthoHitCount(GBuffer buffer, int x, int y) =>
        (buffer.At(x + 1, y).Hit ? 1 : 0)
        + (buffer.At(x - 1, y).Hit ? 1 : 0)
        + (buffer.At(x, y + 1).Hit ? 1 : 0)
        + (buffer.At(x, y - 1).Hit ? 1 : 0);

    private bool TraceHitOnly(
        Vector3 origin,
        Vector3 direction,
        float footprint,
        out float depth,
        out Vector3 position,
        out MaterialSlot material,
        out int groupId,
        out int toneBias)
    {
        depth = 0f;
        position = Vector3.Zero;
        material = MaterialSlot.None;
        groupId = 0;
        toneBias = 0;
        if (!_model.IntersectBounds(origin, direction, footprint, out float tEnter, out float tExit))
        {
            return false;
        }

        float t = MathF.Max(0f, tEnter);
        float maxT = MathF.Min(OrthoCamera.MaxDistance, tExit);
        for (int step = 0; step < _settings.MaxSteps && t <= maxT; step++)
        {
            Vector3 p = origin + (direction * t);
            SdfSample sample = _model.Sample(p);
            if (sample.Distance < footprint)
            {
                depth = t;
                position = p;
                material = sample.Material;
                groupId = sample.GroupId;
                toneBias = sample.ToneBias;
                return true;
            }

            t += MathF.Max(sample.Distance, _settings.HitEpsilon * 0.5f);
        }

        return false;
    }

    private GBufferTexel Trace(Vector3 origin, Vector3 direction, float footprint)
    {
        if (!TraceHitOnly(origin, direction, footprint, out float depth, out Vector3 position, out MaterialSlot material, out int groupId, out int toneBias))
        {
            return GBufferTexel.Miss;
        }

        return Shade(position, depth, material, groupId, toneBias);
    }

    private GBufferTexel Shade(Vector3 p, float depth, MaterialSlot material, int groupId, int toneBias)
    {
        Vector3 normal = Normal(p);
        float occlusion = Occlusion(p, normal);
        float shadow = Shadow(p + (normal * (_settings.NormalEpsilon * 3f)));
        return new GBufferTexel(true, depth, p, normal, material, occlusion, shadow, groupId, toneBias);
    }

    /// <summary>The tetrahedral four-tap gradient: one fewer sample than central differences, no axis bias.</summary>
    private Vector3 Normal(Vector3 p)
    {
        float h = _settings.NormalEpsilon;
        var k0 = new Vector3(1f, -1f, -1f);
        var k1 = new Vector3(-1f, -1f, 1f);
        var k2 = new Vector3(-1f, 1f, -1f);
        var k3 = new Vector3(1f, 1f, 1f);
        Vector3 n = (k0 * _model.Distance(p + (k0 * h))) + (k1 * _model.Distance(p + (k1 * h))) +
                    (k2 * _model.Distance(p + (k2 * h))) + (k3 * _model.Distance(p + (k3 * h)));
        return n.LengthSquared() < 1e-12f ? Vector3.UnitY : Vector3.Normalize(n);
    }

    /// <summary>Five probes along the normal; each probe that finds geometry closer than expected darkens the point.</summary>
    private float Occlusion(Vector3 p, Vector3 n)
    {
        float occluded = 0f;
        float weight = 1f;
        for (int i = 1; i <= 5; i++)
        {
            float h = 0.02f + (0.07f * i);
            occluded += (h - _model.Distance(p + (n * h))) * weight;
            weight *= 0.72f;
        }

        return Math.Clamp(1f - (1.6f * occluded), 0f, 1f);
    }

    /// <summary>Quilez's penumbra estimate toward the key light: 1 is fully lit, 0 fully shadowed.</summary>
    private float Shadow(Vector3 p)
    {
        if (!_model.IntersectBounds(p, _toKeyLight, 0.01f, out _, out float tExit) || tExit <= 0.01f)
        {
            return 1f;
        }

        float lit = 1f;
        float t = 0.01f;
        float maxT = MathF.Min(6f, tExit);
        for (int i = 0; i < _settings.ShadowSteps && t <= maxT; i++)
        {
            float d = _model.Distance(p + (_toKeyLight * t));
            if (d < 0.0005f)
            {
                return 0f;
            }

            lit = MathF.Min(lit, _settings.ShadowSoftness * d / t);
            t += Math.Clamp(d, 0.01f, 0.25f);
        }

        return Math.Clamp(lit, 0f, 1f);
    }
}
