using Godot;

namespace AstralBreach.Client.Scenes.Board.Overlay;

/// <summary>Points along the quadratic Bézier curves the overlay's arcs follow.</summary>
internal static class QuadraticBezier
{
    /// <summary>The point at <paramref name="t"/> (0 to 1) along the curve from <paramref name="p0"/> to <paramref name="p2"/>, pulled toward <paramref name="p1"/>.</summary>
    public static Vector2 At(Vector2 p0, Vector2 p1, Vector2 p2, float t)
    {
        float u = 1.0f - t;
        return (u * u * p0) + (2.0f * u * t * p1) + (t * t * p2);
    }
}
