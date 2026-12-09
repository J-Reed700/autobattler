using System.Numerics;

namespace PixelForge.Rigging;

/// <summary>Analytical quadratic and cubic Bezier spline evaluators for smooth organic tails, horns and tendrils.</summary>
public static class SplineChain
{
    public static Vector3 QuadraticBezier(Vector3 p0, Vector3 p1, Vector3 p2, float t)
    {
        float u = 1f - t;
        return (u * u * p0) + (2f * u * t * p1) + (t * t * p2);
    }

    public static Vector3 CubicBezier(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
    {
        float u = 1f - t;
        float u2 = u * u;
        float t2 = t * t;
        return (u2 * u * p0) + (3f * u2 * t * p1) + (3f * u * t2 * p2) + (t2 * t * p3);
    }

    public static Vector3[] SampleQuadratic(Vector3 p0, Vector3 p1, Vector3 p2, int segments)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(segments);
        var points = new Vector3[segments + 1];
        for (int i = 0; i <= segments; i++)
        {
            points[i] = QuadraticBezier(p0, p1, p2, i / (float)segments);
        }

        return points;
    }
}
