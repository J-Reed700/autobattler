using Godot;

namespace AstralBreach.Client.Scenes.Board;

/// <summary>The board overlay's canvas in play: every call goes straight to the overlay Control's own draw method.</summary>
internal sealed class ControlBoardCanvas : IBoardCanvas
{
    private readonly CanvasItem _target;

    public ControlBoardCanvas(CanvasItem target)
    {
        ArgumentNullException.ThrowIfNull(target);
        _target = target;
    }

    public void DrawRect(Rect2 rect, Color color) => _target.DrawRect(rect, color);

    public void DrawRect(Rect2 rect, Color color, bool filled, float width) => _target.DrawRect(rect, color, filled, width);

    public void DrawString(Font font, Vector2 position, string text, HorizontalAlignment alignment, float width, int fontSize, Color modulate) =>
        _target.DrawString(font, position, text, alignment, width, fontSize, modulate);

    public void DrawColoredPolygon(Vector2[] points, Color color) => _target.DrawColoredPolygon(points, color);

    public void DrawPolyline(Vector2[] points, Color color, float width, bool antialiased) =>
        _target.DrawPolyline(points, color, width, antialiased);

    public void DrawCircle(Vector2 position, float radius, Color color) => _target.DrawCircle(position, radius, color);

    public void DrawLine(Vector2 from, Vector2 to, Color color, float width, bool antialiased) =>
        _target.DrawLine(from, to, color, width, antialiased);
}
