using Godot;

namespace AstralBreach.Client.Scenes.Board.Overlay;

/// <summary>A dashed quadratic Bézier arc whose dashes march from its start to its end.</summary>
internal static class DashedBezier
{
    private const int Segments = 18;

    public static void Draw(OverlayFrame frame, Vector2 p0, Vector2 p1, Vector2 p2, Color color, float width)
    {
        float dashPhase = (frame.AnimTime * 2.5f) % 1.0f;
        for (int i = 0; i < Segments; i++)
        {
            float t0 = (float)i / Segments;
            float t1 = (i + 0.58f) / Segments;
            float s0 = Mathf.Clamp(t0 + (dashPhase / Segments), 0.0f, 1.0f);
            float s1 = Mathf.Clamp(t1 + (dashPhase / Segments), 0.0f, 1.0f);
            if (s1 <= s0)
            {
                continue;
            }

            Vector2 a = QuadraticBezier.At(p0, p1, p2, s0);
            Vector2 b = QuadraticBezier.At(p0, p1, p2, s1);
            frame.Canvas.DrawLine(a, b, color, width, true);
        }
    }
}
