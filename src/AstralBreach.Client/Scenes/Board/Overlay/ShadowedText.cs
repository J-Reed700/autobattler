using Godot;

namespace AstralBreach.Client.Scenes.Board.Overlay;

/// <summary>Overlay text drawn over a copy of itself in a shadow colour, nudged right and down, so it reads on any ground.</summary>
internal static class ShadowedText
{
    private static readonly Vector2 ShadowNudge = new(1.0f, 1.0f);

    /// <summary>
    /// Draws <paramref name="text"/> in <paramref name="color"/> over its <paramref name="shadow"/>, centred in a column
    /// <paramref name="width"/> wide that starts at <paramref name="origin"/>.
    /// </summary>
    public static void Draw(OverlayFrame frame, Vector2 origin, string text, float width, int fontSize, Color color, Color shadow)
    {
        frame.Canvas.DrawString(frame.Font, origin + ShadowNudge, text, HorizontalAlignment.Center, width, fontSize, shadow);
        frame.Canvas.DrawString(frame.Font, origin, text, HorizontalAlignment.Center, width, fontSize, color);
    }
}
