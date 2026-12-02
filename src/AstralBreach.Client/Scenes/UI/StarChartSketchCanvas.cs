using System.Collections.Immutable;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Slay the Spire 2–style freehand cartographer sketch layer over the expedition folio.
/// Always supports Right-Click Drag anywhere inside the folio, and also Left-Click Drag
/// over the chart when Sketch Pen mode is explicitly toggled ON (never blocking Legend/Dossier UI).
/// </summary>
internal sealed partial class StarChartSketchCanvas : Control
{
    private static readonly ImmutableArray<Color> InkPalette =
    [
        new(0.72f, 0.16f, 0.16f, 0.88f), // Crimson Wax
        new(0.78f, 0.54f, 0.12f, 0.90f), // Burnished Gold
        new(0.14f, 0.28f, 0.48f, 0.88f)  // Deep Indigo
    ];

    private readonly List<(Color Color, List<Vector2> Points)> _strokes = [];
    private ICanvas _canvas;
    private List<Vector2>? _activeStroke;
    private Rect2 _bounds;
    private int _colorIndex;
    private bool _sketchModeEnabled;

    public event Action<int>? StrokeCountChanged;

    public StarChartSketchCanvas()
    {
        _canvas = new ItemCanvas(this);
        MouseFilter = MouseFilterEnum.Ignore;
        SetAnchorsPreset(LayoutPreset.FullRect);
        GuiInput += OnGuiInput;
    }

    /// <summary>
    /// Makes the sketch layer draw through <paramref name="canvas"/> instead of straight onto itself: the act map golden's,
    /// which records each call before passing it on.
    /// </summary>
    internal void DrawOn(ICanvas canvas)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        _canvas = canvas;
    }

    public void SetBounds(Rect2 bounds)
    {
        _bounds = bounds;
    }

    public void SetSketchMode(bool enabled)
    {
        _sketchModeEnabled = enabled;
        MouseFilter = enabled ? MouseFilterEnum.Stop : MouseFilterEnum.Ignore;
        MouseDefaultCursorShape = enabled ? CursorShape.Cross : CursorShape.Arrow;
        if (!enabled)
        {
            _activeStroke = null;
        }
    }

    public void SetInkColorIndex(int index)
    {
        _colorIndex = Math.Clamp(index, 0, InkPalette.Length - 1);
    }

    public void UndoStroke()
    {
        if (_strokes.Count == 0)
        {
            return;
        }

        _strokes.RemoveAt(_strokes.Count - 1);
        _activeStroke = null;
        StrokeCountChanged?.Invoke(_strokes.Count);
        QueueRedraw();
    }

    public void ClearStrokes()
    {
        if (_strokes.Count == 0)
        {
            return;
        }

        _strokes.Clear();
        _activeStroke = null;
        StrokeCountChanged?.Invoke(0);
        QueueRedraw();
    }

    public override void _Input(InputEvent @event)
    {
        if (!IsVisibleInTree() || _bounds.Size.X <= 10f)
        {
            return;
        }

        HandlePointerInput(@event, allowLeftButton: false);
    }

    public override void _Draw()
    {
        for (int i = 0; i < _strokes.Count; i++)
        {
            (Color col, List<Vector2> pts) = _strokes[i];
            if (pts.Count == 0)
            {
                continue;
            }

            Color bleed = new(col.R, col.G, col.B, 0.20f);
            if (pts.Count == 1)
            {
                _canvas.DrawCircle(pts[0], 3.4f, bleed, true, -1f, true);
                _canvas.DrawCircle(pts[0], 1.8f, col, true, -1f, true);
                continue;
            }

            Vector2[] arr = pts.ToArray();
            _canvas.DrawPolyline(arr, bleed, 6.2f, true);
            _canvas.DrawPolyline(arr, col, 3.0f, true);
            _canvas.DrawCircle(arr[0], 1.6f, col, true, -1f, true);
            _canvas.DrawCircle(arr[^1], 1.6f, col, true, -1f, true);
        }
    }

    private void OnGuiInput(InputEvent @event)
    {
        if (_sketchModeEnabled && _bounds.Size.X > 10f)
        {
            HandlePointerInput(@event, allowLeftButton: true);
        }
    }

    private void HandlePointerInput(InputEvent @event, bool allowLeftButton)
    {
        if (@event is InputEventMouseButton mb)
        {
            bool validBtn = mb.ButtonIndex == MouseButton.Right || (allowLeftButton && mb.ButtonIndex == MouseButton.Left);
            if (!validBtn)
            {
                return;
            }

            Vector2 local = GetLocalMousePosition();
            if (mb.Pressed && _bounds.HasPoint(local))
            {
                StartStroke(local);
            }
            else if (!mb.Pressed)
            {
                _activeStroke = null;
            }

            return;
        }

        if (@event is InputEventMouseMotion && _activeStroke is not null)
        {
            Vector2 local = GetLocalMousePosition();
            if (_bounds.HasPoint(local))
            {
                AppendPoint(local);
            }
        }
    }

    private void StartStroke(Vector2 pos)
    {
        _activeStroke = [pos];
        _strokes.Add((InkPalette[_colorIndex], _activeStroke));
        StrokeCountChanged?.Invoke(_strokes.Count);
        QueueRedraw();
    }

    private void AppendPoint(Vector2 pos)
    {
        if (_activeStroke is null || _activeStroke.Count == 0)
        {
            return;
        }

        if (_activeStroke[^1].DistanceTo(pos) >= 3.5f)
        {
            _activeStroke.Add(pos);
            QueueRedraw();
        }
    }
}
