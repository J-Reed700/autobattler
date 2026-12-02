using Godot;

namespace AstralBreach.Client.Scenes.Board;

/// <summary>
/// Where the board's 2D tactical overlay draws: the overlay Control's own canvas, which the board golden wraps in a
/// recorder that passes every call on, since a headless run keeps no canvas commands to read back. Each member mirrors
/// the <see cref="CanvasItem"/> draw call of the same name with the arguments the overlay passes.
/// </summary>
internal interface IBoardCanvas
{
    void DrawRect(Rect2 rect, Color color);

    void DrawRect(Rect2 rect, Color color, bool filled, float width);

    void DrawString(Font font, Vector2 position, string text, HorizontalAlignment alignment, float width, int fontSize, Color modulate);

    void DrawColoredPolygon(Vector2[] points, Color color);

    void DrawPolyline(Vector2[] points, Color color, float width, bool antialiased);

    void DrawCircle(Vector2 position, float radius, Color color);

    void DrawLine(Vector2 from, Vector2 to, Color color, float width, bool antialiased);
}
