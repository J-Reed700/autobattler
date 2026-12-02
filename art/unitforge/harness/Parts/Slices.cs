using System.Numerics;
using PixelForge.Sdf;

/// <summary>
/// A solid described as a stack of level slices, each an ellipse given by its height, its front and back edges and its half
/// width: the way to wrap a mass round a head, where the front edge may sit behind the face (a hairline, open cheeks) while
/// the back edge still covers the skull. The rings stay level however far the slices lean, and both ends are capped.
/// </summary>
public static class Slices
{
    public static Shape Solid(MaterialSlot slot, (float Y, float Front, float Back, float Half)[] slices, int sides = 16)
    {
        int n = slices.Length;
        var ring = new Vector3[n, sides];
        for (int k = 0; k < n; k++)
        {
            var (y, front, back, half) = slices[k];
            float mid = (front + back) * 0.5f, depth = MathF.Max(0.001f, (front - back) * 0.5f);
            for (int j = 0; j < sides; j++)
            {
                float a = MathF.Tau * j / sides;
                ring[k, j] = new Vector3(half * MathF.Cos(a), y, mid + (depth * MathF.Sin(a)));
            }
        }
        var shape = new Shape(slot);
        for (int k = 0; k < n - 1; k++)
        {
            for (int j = 0; j < sides; j++)
            {
                int m = (j + 1) % sides;
                shape.Tri(ring[k, j], ring[k + 1, j], ring[k + 1, m], Normal(ring, slices, k, j), Normal(ring, slices, k + 1, j), Normal(ring, slices, k + 1, m));
                shape.Tri(ring[k, j], ring[k + 1, m], ring[k, m], Normal(ring, slices, k, j), Normal(ring, slices, k + 1, m), Normal(ring, slices, k, m));
            }
        }
        Cap(shape, ring, slices, 0);
        Cap(shape, ring, slices, n - 1);
        return shape;
    }

    /// <summary>The smooth normal at ring <paramref name="k"/>, point <paramref name="j"/>, turned away from the slice's centre.</summary>
    private static Vector3 Normal(Vector3[,] ring, (float Y, float Front, float Back, float Half)[] slices, int k, int j)
    {
        int n = ring.GetLength(0), sides = ring.GetLength(1);
        Vector3 along = ring[Math.Min(n - 1, k + 1), j] - ring[Math.Max(0, k - 1), j];
        Vector3 around = ring[k, (j + 1) % sides] - ring[k, (j + sides - 1) % sides];
        Vector3 c = Vector3.Cross(around, along);
        Vector3 outward = ring[k, j] - new Vector3(0, slices[k].Y, (slices[k].Front + slices[k].Back) * 0.5f);
        if (c.LengthSquared() < 1e-14f) return Vector3.Normalize(outward + new Vector3(0, 1e-4f, 0));
        return Vector3.Normalize(Vector3.Dot(c, outward) < 0 ? -c : c);
    }

    private static void Cap(Shape shape, Vector3[,] ring, (float Y, float Front, float Back, float Half)[] slices, int k)
    {
        int sides = ring.GetLength(1);
        var (y, front, back, _) = slices[k];
        var centre = new Vector3(0, y, (front + back) * 0.5f);
        Vector3 away = new(0, k == 0 ? MathF.Sign(slices[0].Y - slices[1].Y) : MathF.Sign(slices[k].Y - slices[k - 1].Y), 0);
        for (int j = 0; j < sides; j++) shape.Flat(centre, ring[k, j], ring[k, (j + 1) % sides], away);
    }
}
