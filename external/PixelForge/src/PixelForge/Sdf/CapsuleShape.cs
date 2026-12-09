using System.Numerics;

namespace PixelForge.Sdf;

/// <summary>A segment from <paramref name="A"/> to <paramref name="B"/> swept by a sphere of <paramref name="Radius"/>.</summary>
public sealed record CapsuleShape(Vector3 A, Vector3 B, float Radius) : ISdfShape
{
    public float BoundingRadius => MathF.Max(A.Length(), B.Length()) + Radius;

    public float Distance(Vector3 p)
    {
        Vector3 pa = p - A;
        Vector3 ba = B - A;
        float l2 = Vector3.Dot(ba, ba);
        if (l2 < 1e-12f)
        {
            return pa.Length() - Radius;
        }

        float h = Math.Clamp(Vector3.Dot(pa, ba) / l2, 0f, 1f);
        return (pa - (ba * h)).Length() - Radius;
    }

    public ISdfShape MirroredX() => new CapsuleShape(A with { X = -A.X }, B with { X = -B.X }, Radius);
}
