using AstralBreach.Client.Scenes.Board;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Board;

/// <summary>
/// The board golden's overlay canvas for one draw: it writes each draw call, in order, with its arguments in canonical
/// text, then passes it on to the canvas the board would have drawn on without it.
/// </summary>
internal sealed class RecordingBoardCanvas : IBoardCanvas
{
    private readonly IBoardCanvas _inner;
    private readonly List<string> _calls = [];

    public RecordingBoardCanvas(IBoardCanvas inner)
    {
        ArgumentNullException.ThrowIfNull(inner);
        _inner = inner;
    }

    public IReadOnlyList<string> Calls => _calls;

    public void DrawRect(Rect2 rect, Color color)
    {
        _calls.Add($"rect {VariantText.Box(rect)} {VariantText.Colour(color)}");
        _inner.DrawRect(rect, color);
    }

    public void DrawRect(Rect2 rect, Color color, bool filled, float width)
    {
        _calls.Add($"rect {VariantText.Box(rect)} {VariantText.Colour(color)} filled={filled} width={VariantText.Real(width)}");
        _inner.DrawRect(rect, color, filled, width);
    }

    public void DrawString(Font font, Vector2 position, string text, HorizontalAlignment alignment, float width, int fontSize, Color modulate)
    {
        _calls.Add(
            $"string {FontName(font)} {VariantText.Vector(position)} {VariantText.Text(text)} {alignment} " +
            $"width={VariantText.Real(width)} size={fontSize} {VariantText.Colour(modulate)}");
        _inner.DrawString(font, position, text, alignment, width, fontSize, modulate);
    }

    public void DrawColoredPolygon(Vector2[] points, Color color)
    {
        _calls.Add($"polygon {VariantText.Points(points)} {VariantText.Colour(color)}");
        _inner.DrawColoredPolygon(points, color);
    }

    public void DrawPolyline(Vector2[] points, Color color, float width, bool antialiased)
    {
        _calls.Add($"polyline {VariantText.Points(points)} {VariantText.Colour(color)} width={VariantText.Real(width)} antialiased={antialiased}");
        _inner.DrawPolyline(points, color, width, antialiased);
    }

    public void DrawCircle(Vector2 position, float radius, Color color)
    {
        _calls.Add($"circle {VariantText.Vector(position)} radius={VariantText.Real(radius)} {VariantText.Colour(color)}");
        _inner.DrawCircle(position, radius, color);
    }

    public void DrawLine(Vector2 from, Vector2 to, Color color, float width, bool antialiased)
    {
        _calls.Add(
            $"line {VariantText.Vector(from)} {VariantText.Vector(to)} {VariantText.Colour(color)} " +
            $"width={VariantText.Real(width)} antialiased={antialiased}");
        _inner.DrawLine(from, to, color, width, antialiased);
    }

    private static string FontName(Font font) =>
        font == ThemeDB.FallbackFont ? "fallback-font" : $"{font.GetClass()} {VariantText.Text(font.ResourcePath)}";
}
