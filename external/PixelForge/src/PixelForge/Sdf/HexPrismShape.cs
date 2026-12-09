using System.Numerics;

namespace PixelForge.Sdf;

/// <summary>A hexagonal prism along local Y, flat sides facing ±X (the board's hex plinth).</summary>
public sealed record HexPrismShape(float Apothem, float HalfHeight) : ISdfShape
{
    private static readonly Vector3 K = new(-0.8660254f, 0.5f, 0.57735f);

    public float BoundingRadius => MathF.Sqrt((Apothem * Apothem * 1.34f) + (HalfHeight * HalfHeight));

    public float Distance(Vector3 p)
    {
        var q = new Vector2(MathF.Abs(p.X), MathF.Abs(p.Z));
        float fold = 2f * MathF.Min(Vector2.Dot(new Vector2(K.X, K.Y), q), 0f);
        q -= fold * new Vector2(K.X, K.Y);
        float clampX = Math.Clamp(q.X, -K.Z * Apothem, K.Z * Apothem);
        var edge = new Vector2(q.X - clampX, q.Y - Apothem);
        float side = edge.Length() * MathF.Sign(q.Y - Apothem);
        float cap = MathF.Abs(p.Y) - HalfHeight;
        return MathF.Min(MathF.Max(side, cap), 0f) + new Vector2(MathF.Max(side, 0f), MathF.Max(cap, 0f)).Length();
    }
}
