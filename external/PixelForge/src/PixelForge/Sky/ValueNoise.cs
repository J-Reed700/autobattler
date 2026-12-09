using System.Numerics;

namespace PixelForge.Sky;

/// <summary>Deterministic lattice hashing and smoothed value noise; the same seed always paints the same sky.</summary>
public static class ValueNoise
{
    /// <summary>A hash of a lattice point and seed, in [0, 1).</summary>
    public static float Hash(int x, int y, uint seed)
    {
        uint h = unchecked(((uint)x * 0x8da6b343u) ^ ((uint)y * 0xd8163841u) ^ (seed * 0xcb1ab31fu));
        h ^= h >> 13;
        h = unchecked(h * 0x5bd1e995u);
        h ^= h >> 15;
        return (h & 0xFFFFFFu) / 16777216f;
    }

    public static float Sample(Vector2 p, uint seed)
    {
        int x0 = (int)MathF.Floor(p.X);
        int y0 = (int)MathF.Floor(p.Y);
        float fx = Smooth(p.X - x0);
        float fy = Smooth(p.Y - y0);
        float top = float.Lerp(Hash(x0, y0, seed), Hash(x0 + 1, y0, seed), fx);
        float bottom = float.Lerp(Hash(x0, y0 + 1, seed), Hash(x0 + 1, y0 + 1, seed), fx);
        return float.Lerp(top, bottom, fy);
    }

    /// <summary>Fractal sum of rotated octaves, normalised to roughly [0, 1].</summary>
    public static float Fbm(Vector2 p, uint seed, int octaves)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(octaves);
        float sum = 0f;
        float amplitude = 0.5f;
        float total = 0f;
        for (int i = 0; i < octaves; i++)
        {
            sum += amplitude * Sample(p, seed + (uint)i);
            total += amplitude;
            p = new Vector2((p.X * 1.6f) - (p.Y * 1.2f), (p.X * 1.2f) + (p.Y * 1.6f)) + new Vector2(5.2f, 1.3f);
            amplitude *= 0.5f;
        }

        return sum / total;
    }

    /// <summary>Quilez's domain warp: noise sampled at a point pushed around by more noise, which curls it into gas.</summary>
    public static float Warped(Vector2 p, uint seed)
    {
        var warp = new Vector2(Fbm(p, seed + 11u, 4), Fbm(p + new Vector2(5.2f, 1.3f), seed + 23u, 4));
        return Fbm(p + (warp * 2.2f), seed, 5);
    }

    private static float Smooth(float t) => t * t * (3f - (2f * t));
}
