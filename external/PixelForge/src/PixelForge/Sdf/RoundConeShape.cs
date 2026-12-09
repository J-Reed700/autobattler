using System.Numerics;

namespace PixelForge.Sdf;

/// <summary>A tapered capsule: sphere <paramref name="RadiusA"/> at <paramref name="A"/> hulled with sphere <paramref name="RadiusB"/> at <paramref name="B"/> (Quilez).</summary>
public sealed record RoundConeShape(Vector3 A, Vector3 B, float RadiusA, float RadiusB) : ISdfShape
{
    public float BoundingRadius => MathF.Max(A.Length() + RadiusA, B.Length() + RadiusB);

    public float Distance(Vector3 p)
    {
        Vector3 ba = B - A;
        float l2 = Vector3.Dot(ba, ba);
        float rr = RadiusA - RadiusB;
        float a2 = l2 - (rr * rr);
        if (l2 < 1e-12f || a2 <= 1e-12f)
        {
            return MathF.Min((p - A).Length() - RadiusA, (p - B).Length() - RadiusB);
        }

        float il2 = 1f / l2;
        Vector3 pa = p - A;
        float y = Vector3.Dot(pa, ba);
        float z = y - l2;
        Vector3 xv = (pa * l2) - (ba * y);
        float x2 = Vector3.Dot(xv, xv);
        float y2 = y * y * l2;
        float z2 = z * z * l2;
        float k = MathF.Sign(rr) * rr * rr * x2;
        if (MathF.Sign(z) * a2 * z2 > k)
        {
            return (MathF.Sqrt(x2 + z2) * il2) - RadiusB;
        }

        if (MathF.Sign(y) * a2 * y2 < k)
        {
            return (MathF.Sqrt(x2 + y2) * il2) - RadiusA;
        }

        return ((MathF.Sqrt(x2 * a2 * il2) + (y * rr)) * il2) - RadiusA;
    }

    public ISdfShape MirroredX() => new RoundConeShape(A with { X = -A.X }, B with { X = -B.X }, RadiusA, RadiusB);
}
