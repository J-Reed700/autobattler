using AstralBreach.Client.Scenes.UI;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Drawing;

/// <summary>
/// A golden's canvas for one Control that draws itself in <c>_Draw</c>: it writes each call of the Control's latest
/// draw, in order, with its arguments in canonical text, then passes it on to the canvas the Control would have drawn on
/// without it. A draw starts on the Control's own draw signal, which the engine raises just before it calls
/// <c>_Draw</c>, so every draw the engine makes is counted, and only those.
/// </summary>
internal sealed class RecordingCanvas : ICanvas
{
    private readonly ICanvas _inner;
    private List<string> _calls = [];

    /// <param name="item">The Control that draws, whose draw signal starts each recording.</param>
    /// <param name="inner">The canvas every call is passed on to.</param>
    public RecordingCanvas(CanvasItem item, ICanvas inner)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(inner);
        _inner = inner;
        item.Draw += StartDraw;
    }

    /// <summary>How many times the engine has drawn the Control.</summary>
    public int Draws { get; private set; }

    /// <summary>The calls of the Control's latest draw, in order.</summary>
    public IReadOnlyList<string> LastDraw => _calls;

    public void DrawRect(Rect2 rect, Color color, bool filled, float width, bool antialiased)
    {
        _calls.Add($"rect {VariantText.Box(rect)} {VariantText.Colour(color)} filled={filled} {Stroke(width, antialiased)}");
        _inner.DrawRect(rect, color, filled, width, antialiased);
    }

    public void DrawArc(CanvasArc arc, Color color, float width, bool antialiased)
    {
        _calls.Add(
            $"arc {VariantText.Vector(arc.Center)} radius={VariantText.Real(arc.Radius)} from={VariantText.Real(arc.StartAngle)} " +
            $"to={VariantText.Real(arc.EndAngle)} points={arc.PointCount} {VariantText.Colour(color)} {Stroke(width, antialiased)}");
        _inner.DrawArc(arc, color, width, antialiased);
    }

    public void DrawCircle(Vector2 position, float radius, Color color, bool filled, float width, bool antialiased)
    {
        _calls.Add(
            $"circle {VariantText.Vector(position)} radius={VariantText.Real(radius)} {VariantText.Colour(color)} filled={filled} " +
            Stroke(width, antialiased));
        _inner.DrawCircle(position, radius, color, filled, width, antialiased);
    }

    public void DrawLine(Vector2 from, Vector2 to, Color color, float width, bool antialiased)
    {
        _calls.Add($"line {VariantText.Vector(from)} {VariantText.Vector(to)} {VariantText.Colour(color)} {Stroke(width, antialiased)}");
        _inner.DrawLine(from, to, color, width, antialiased);
    }

    public void DrawColoredPolygon(Vector2[] points, Color color)
    {
        _calls.Add($"polygon {VariantText.Points(points)} {VariantText.Colour(color)}");
        _inner.DrawColoredPolygon(points, color);
    }

    public void DrawPolyline(Vector2[] points, Color color, float width, bool antialiased)
    {
        _calls.Add($"polyline {VariantText.Points(points)} {VariantText.Colour(color)} {Stroke(width, antialiased)}");
        _inner.DrawPolyline(points, color, width, antialiased);
    }

    public void DrawString(Font font, Vector2 position, string text, HorizontalAlignment alignment, float width, int fontSize, Color modulate)
    {
        _calls.Add(
            $"string {FontName(font)} {VariantText.Vector(position)} {VariantText.Text(text)} {alignment} " +
            $"width={VariantText.Real(width)} size={fontSize} {VariantText.Colour(modulate)}");
        _inner.DrawString(font, position, text, alignment, width, fontSize, modulate);
    }

    private static string Stroke(float width, bool antialiased) => $"width={VariantText.Real(width)} antialiased={antialiased}";

    private static string FontName(Font font) =>
        font == ThemeDB.FallbackFont ? "fallback-font" : $"{font.GetClass()} {VariantText.Text(font.ResourcePath)}";

    // A draw of the Control starts: the calls of the one before are dropped.
    private void StartDraw()
    {
        Draws++;
        _calls = [];
    }
}
