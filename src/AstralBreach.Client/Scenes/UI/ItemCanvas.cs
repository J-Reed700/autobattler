using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>A Control's canvas in play: every call goes straight to the item's own draw method.</summary>
internal sealed class ItemCanvas : ICanvas
{
    private readonly CanvasItem _target;

    public ItemCanvas(CanvasItem target)
    {
        ArgumentNullException.ThrowIfNull(target);
        _target = target;
    }

    public void DrawRect(Rect2 rect, Color color, bool filled, float width, bool antialiased) =>
        _target.DrawRect(rect, color, filled, width, antialiased);

    public void DrawArc(CanvasArc arc, Color color, float width, bool antialiased) =>
        _target.DrawArc(arc.Center, arc.Radius, arc.StartAngle, arc.EndAngle, arc.PointCount, color, width, antialiased);

    public void DrawCircle(Vector2 position, float radius, Color color, bool filled, float width, bool antialiased) =>
        _target.DrawCircle(position, radius, color, filled, width, antialiased);

    public void DrawLine(Vector2 from, Vector2 to, Color color, float width, bool antialiased) =>
        _target.DrawLine(from, to, color, width, antialiased);

    public void DrawColoredPolygon(Vector2[] points, Color color) => _target.DrawColoredPolygon(points, color);

    public void DrawPolyline(Vector2[] points, Color color, float width, bool antialiased) =>
        _target.DrawPolyline(points, color, width, antialiased);

    public void DrawString(Font font, Vector2 position, string text, HorizontalAlignment alignment, float width, int fontSize, Color modulate) =>
        _target.DrawString(font, position, text, alignment, width, fontSize, modulate);
}
