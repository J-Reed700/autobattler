using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Deterministic Cubic Bezier trail geometry &amp; hash perturbation helpers for hand-inked map paths.
/// </summary>
internal static class StarChartTrailMath
{
    public const int CurveSegments = 24;

    public static Vector2[] SampleBezier(Vector2 from, Vector2 to, uint seed)
    {
        (Vector2 c1, Vector2 c2) = GetBezierControls(from, to, seed);
        var pts = new Vector2[CurveSegments + 1];
        for (int i = 0; i <= CurveSegments; i++)
        {
            pts[i] = EvalBezier(from, c1, c2, to, i / (float)CurveSegments);
        }

        return pts;
    }

    public static (Vector2 C1, Vector2 C2) GetBezierControls(Vector2 from, Vector2 to, uint seed)
    {
        Vector2 delta = to - from;
        float len = Math.Max(1f, delta.Length());
        float bowScale = Math.Min(1.0f, len / 150f);
        Vector2 perp = new Vector2(-delta.Y, delta.X) / len;
        float bow = HashSigned(seed, 71u) * 18f * bowScale;
        float bow2 = HashSigned(seed, 113u) * 14f * bowScale;
        float dx = delta.X * 0.46f;
        return (new Vector2(from.X + dx, from.Y) + perp * bow, new Vector2(to.X - dx, to.Y) + perp * bow2);
    }

    public static Vector2 EvalBezier(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, float t)
    {
        float u = 1f - t;
        return (u * u * u) * p0 + (3f * u * u * t) * p1 + (3f * u * t * t) * p2 + (t * t * t) * p3;
    }

    public static float HashSigned(uint seed, uint salt, int shift = 16)
    {
        uint h = (seed ^ salt) * 2654435761u;
        h ^= h >> shift;
        h *= 0x85ebca6bu;
        return ((h & 0xFFFFu) / 32767.5f) - 1.0f;
    }
}
