using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Where a Control that draws itself in <c>_Draw</c> draws: its own canvas, which a client golden wraps in a recorder
/// that passes every call on, since a headless run keeps no canvas commands to read back. Each member mirrors the
/// <see cref="CanvasItem"/> draw call of the same name, with an arc's place and sweep grouped in a <see cref="CanvasArc"/>.
/// </summary>
internal interface ICanvas
{
    void DrawRect(Rect2 rect, Color color, bool filled, float width, bool antialiased);

    void DrawArc(CanvasArc arc, Color color, float width, bool antialiased);

    void DrawCircle(Vector2 position, float radius, Color color, bool filled, float width, bool antialiased);

    void DrawLine(Vector2 from, Vector2 to, Color color, float width, bool antialiased);

    void DrawColoredPolygon(Vector2[] points, Color color);

    void DrawPolyline(Vector2[] points, Color color, float width, bool antialiased);

    void DrawString(Font font, Vector2 position, string text, HorizontalAlignment alignment, float width, int fontSize, Color modulate);
}
