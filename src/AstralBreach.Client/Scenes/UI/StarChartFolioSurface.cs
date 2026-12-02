using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Physical expedition parchment folio with procedural deckled-edge shader surface and
/// hand-drafted cartography: double-ruled framing, corner astrolabe rosettes, 16-point compass rose,
/// rhumb lines, deterministic topographic contours, and engraved sector/floor scales.
/// </summary>
internal sealed partial class StarChartFolioSurface : Control
{
    private const string FolioShaderPath = "res://Shaders/map_folio_surface.gdshader";

    private readonly ColorRect _paperRect;
    private readonly ShaderMaterial? _material;
    private ICanvas _canvas;

    private int _actNumber = 1;
    private int _totalFloors = 12;
    private int _currentFloor = -1;
    private HashSet<int> _reachableFloors = [];
    private int _seedHash = 1;

    public StarChartFolioSurface()
    {
        _canvas = new ItemCanvas(this);
        MouseFilter = MouseFilterEnum.Ignore;
        SetAnchorsPreset(LayoutPreset.FullRect);

        _paperRect = new ColorRect
        {
            Color = Colors.White,
            MouseFilter = MouseFilterEnum.Ignore,
            ShowBehindParent = true
        };
        _paperRect.SetAnchorsPreset(LayoutPreset.FullRect);

        if (ArtRegistry.LoadShaderSafe(FolioShaderPath) is { } shader)
        {
            _material = new ShaderMaterial { Shader = shader };
            _paperRect.Material = _material;
        }
        else
        {
            _paperRect.Color = StarChartTheme.GetFolioPaperLight(1);
        }

        AddChild(_paperRect);
        ApplyThemeUniforms();
    }

    /// <summary>
    /// Makes the folio draw through <paramref name="canvas"/> instead of straight onto itself: the act map golden's,
    /// which records each call before passing it on.
    /// </summary>
    internal void DrawOn(ICanvas canvas)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        _canvas = canvas;
    }

    public void SetChartState(int actNumber, int totalFloors, int currentFloor, HashSet<int> reachableFloors, int seedHash)
    {
        _actNumber = actNumber;
        _totalFloors = Math.Max(1, totalFloors);
        _currentFloor = currentFloor;
        _reachableFloors = reachableFloors;
        _seedHash = seedHash;
        ApplyThemeUniforms();
        QueueRedraw();
    }

    public override void _Draw()
    {
        if (Size.X <= 40f || Size.Y <= 40f)
        {
            return;
        }

        Rect2 folio = StarChartLayoutSolver.GetFolioRect(Size);
        Color ink = StarChartTheme.GetFolioInkColor(_actNumber);
        DrawDoubleBorderFrame(folio, ink);
        DrawCompassRoseAndRhumbs(folio, ink);
        DrawContoursAndStarCrosses(folio, ink);
        DrawEngravedTopScale(folio, ink);
    }

    private void ApplyThemeUniforms()
    {
        if (_material is null)
        {
            return;
        }

        float offset = (Math.Abs(_seedHash) % 97) + _actNumber * 7.3f;
        _material.SetShaderParameter("paper_light", StarChartTheme.GetFolioPaperLight(_actNumber));
        _material.SetShaderParameter("paper_dark", StarChartTheme.GetFolioPaperDark(_actNumber));
        _material.SetShaderParameter("edge_tint", StarChartTheme.GetFolioEdgeTint(_actNumber));
        _material.SetShaderParameter("ink_color", StarChartTheme.GetFolioInkColor(_actNumber));
        _material.SetShaderParameter("seed_offset", offset);
    }

    private void DrawDoubleBorderFrame(Rect2 folio, Color ink)
    {
        Rect2 outer = folio.Grow(-10f);
        Rect2 inner = folio.Grow(-15f);
        Color outerCol = WithAlpha(ink, 0.56f);
        Color innerCol = WithAlpha(ink, 0.30f);

        _canvas.DrawRect(outer, outerCol, false, 1.5f, true);
        _canvas.DrawRect(inner, innerCol, false, 1.0f, true);

        DrawCornerRosette(inner.Position, ink);
        DrawCornerRosette(new Vector2(inner.End.X, inner.Position.Y), ink);
        DrawCornerRosette(new Vector2(inner.Position.X, inner.End.Y), ink);
        DrawCornerRosette(inner.End, ink);
    }

    private void DrawCornerRosette(Vector2 corner, Color ink)
    {
        Color ringCol = WithAlpha(ink, 0.48f);
        Color fillCol = new Color(0.76f, 0.55f, 0.18f, 0.55f);
        _canvas.DrawArc(new CanvasArc(corner, 9f, 0f, Mathf.Tau, 24), ringCol, 1.1f, true);
        _canvas.DrawCircle(corner, 2.8f, fillCol, true, -1f, true);
    }

    private void DrawCompassRoseAndRhumbs(Rect2 folio, Color ink)
    {
        Vector2 center = new(folio.Position.X + folio.Size.X * 0.105f, folio.Position.Y + folio.Size.Y * 0.74f);
        float radius = 38f;

        Color rhumbCol = WithAlpha(ink, 0.065f);
        for (int i = 0; i < 16; i++)
        {
            float a = i * Mathf.Tau / 16f;
            Vector2 dir = new(Mathf.Cos(a), Mathf.Sin(a));
            _canvas.DrawLine(center + dir * (radius + 6f), center + dir * 920f, rhumbCol, 0.9f, true);
        }

        _canvas.DrawArc(new CanvasArc(center, radius, 0f, Mathf.Tau, 48), WithAlpha(ink, 0.22f), 1.2f, true);
        _canvas.DrawArc(new CanvasArc(center, radius - 5f, 0f, Mathf.Tau, 48), WithAlpha(ink, 0.14f), 0.9f, true);
        DrawCompassPoints(center, radius, ink);
    }

    private void DrawCompassPoints(Vector2 center, float radius, Color ink)
    {
        Color dark = WithAlpha(ink, 0.24f);
        Color light = WithAlpha(ink, 0.09f);
        for (int i = 0; i < 16; i++)
        {
            float a = -Mathf.Pi * 0.5f + i * Mathf.Tau / 16f;
            float tipLen = (i % 4 == 0) ? radius : (i % 2 == 0) ? radius * 0.74f : radius * 0.50f;
            float baseLen = radius * 0.22f;
            Vector2 tip = center + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * tipLen;
            Vector2 left = center + new Vector2(Mathf.Cos(a - 0.24f), Mathf.Sin(a - 0.24f)) * baseLen;
            Vector2 right = center + new Vector2(Mathf.Cos(a + 0.24f), Mathf.Sin(a + 0.24f)) * baseLen;
            _canvas.DrawColoredPolygon([center, left, tip], dark);
            _canvas.DrawColoredPolygon([center, tip, right], light);
        }

        Font font = ArtRegistry.DisplayBoldFont ?? GetThemeDefaultFont();
        _canvas.DrawString(font, center + new Vector2(-5f, -radius - 6f), "N", HorizontalAlignment.Center, 10f, 9, WithAlpha(ink, 0.34f));
        _canvas.DrawString(font, center + new Vector2(-5f, radius + 14f), "S", HorizontalAlignment.Center, 10f, 9, WithAlpha(ink, 0.26f));
        _canvas.DrawString(font, center + new Vector2(radius + 6f, 4f), "E", HorizontalAlignment.Left, 12f, 9, WithAlpha(ink, 0.26f));
        _canvas.DrawString(font, center + new Vector2(-radius - 16f, 4f), "W", HorizontalAlignment.Right, 12f, 9, WithAlpha(ink, 0.26f));
    }

    private void DrawContoursAndStarCrosses(Rect2 folio, Color ink)
    {
        Color contourCol = WithAlpha(ink, 0.085f);
        DrawContourCluster(folio.Position + new Vector2(folio.Size.X * 0.17f, folio.Size.Y * 0.22f), 52f, 0.3f, contourCol);
        DrawContourCluster(folio.Position + new Vector2(folio.Size.X * 0.54f, folio.Size.Y * 0.80f), 64f, 1.1f, contourCol);
        DrawContourCluster(folio.Position + new Vector2(folio.Size.X * 0.82f, folio.Size.Y * 0.23f), 58f, 2.0f, contourCol);

        Color starCol = WithAlpha(ink, 0.20f);
        for (int i = 0; i < 14; i++)
        {
            float px = HashUnit(_seedHash, i * 11 + 3);
            float py = HashUnit(_seedHash, i * 19 + 7);
            Vector2 pos = folio.Position + new Vector2(0.06f + px * 0.88f, 0.14f + py * 0.72f) * folio.Size;
            float r = 2.6f + (i % 3) * 1.1f;
            _canvas.DrawLine(pos - new Vector2(r, 0f), pos + new Vector2(r, 0f), starCol, 1.0f, true);
            _canvas.DrawLine(pos - new Vector2(0f, r), pos + new Vector2(0f, r), starCol, 1.0f, true);
        }
    }

    private void DrawContourCluster(Vector2 center, float baseR, float phaseOffset, Color col)
    {
        float seedShift = ((_seedHash & 31) * 0.11f) + phaseOffset;
        for (int ring = 0; ring < 3; ring++)
        {
            float r = baseR + ring * 18f;
            var pts = new Vector2[33];
            for (int k = 0; k <= 32; k++)
            {
                float a = k * Mathf.Tau / 32f;
                float wobble = 1.0f + 0.14f * Mathf.Sin(a * 3f + seedShift) + 0.08f * Mathf.Cos(a * 5f - seedShift);
                pts[k] = center + new Vector2(Mathf.Cos(a) * 1.35f, Mathf.Sin(a) * 0.78f) * (r * wobble);
            }

            _canvas.DrawPolyline(pts, col, 1.0f, true);
        }
    }

    private void DrawEngravedTopScale(Rect2 folio, Color ink)
    {
        Font displayFont = ArtRegistry.DisplayBoldFont ?? GetThemeDefaultFont();
        Font monoFont = ArtRegistry.MonoBoldFont ?? GetThemeDefaultFont();
        float railY = folio.Position.Y + 46f;
        _canvas.DrawLine(new Vector2(folio.Position.X + 34f, railY), new Vector2(folio.End.X - 34f, railY), WithAlpha(ink, 0.26f), 1.0f, true);

        DrawSectorTitles(folio, displayFont, ink);
        DrawMilestoneGuideline(6, folio, ink);
        DrawMilestoneGuideline(10, folio, ink);

        for (int f = 0; f < _totalFloors; f++)
        {
            DrawEngravedFloorTick(f, railY, monoFont, ink);
        }
    }

    private void DrawSectorTitles(Rect2 folio, Font font, Color ink)
    {
        float textY = folio.Position.Y + 31f;
        Color titleCol = WithAlpha(ink, 0.68f);
        for (int s = 0; s < StarChartLayoutSolver.SectorSpanCount; s++)
        {
            (string title, int startFloor, int endFloor) = StarChartTheme.GetSectorSpan(_actNumber, s);
            if (startFloor >= _totalFloors)
            {
                continue;
            }

            float x1 = StarChartLayoutSolver.GetFloorX(startFloor, _totalFloors, Size) - 14f;
            float x2 = StarChartLayoutSolver.GetFloorX(Math.Min(endFloor, _totalFloors - 1), _totalFloors, Size) + 14f;
            float width = Math.Max(78f, x2 - x1);
            _canvas.DrawString(font, new Vector2((x1 + x2 - width) * 0.5f, textY), title, HorizontalAlignment.Center, width, 10, titleCol);
        }
    }

    private void DrawMilestoneGuideline(int floor, Rect2 folio, Color ink)
    {
        if (floor >= _totalFloors - 1)
        {
            return;
        }

        float x = StarChartLayoutSolver.GetFloorX(floor, _totalFloors, Size);
        Color guide = WithAlpha(ink, 0.13f);
        _canvas.DrawLine(new Vector2(x, folio.Position.Y + 52f), new Vector2(x, folio.End.Y - 26f), guide, 1.0f, true);
    }

    private void DrawEngravedFloorTick(int floor, float railY, Font font, Color ink)
    {
        float x = StarChartLayoutSolver.GetFloorX(floor, _totalFloors, Size);
        bool isCurrent = floor == _currentFloor;
        bool isReachable = _reachableFloors.Contains(floor);
        bool isBoss = floor == _totalFloors - 1;

        Color col = isReachable || isCurrent
            ? new Color(0.62f, 0.15f, 0.12f, 0.94f)
            : isBoss
                ? new Color(0.56f, 0.14f, 0.16f, 0.85f)
                : WithAlpha(ink, 0.58f);

        _canvas.DrawLine(new Vector2(x, railY - 3f), new Vector2(x, railY + 3f), col, 1.2f, true);
        if (isReachable || isCurrent)
        {
            Vector2 d = new(x, railY + 8f);
            _canvas.DrawColoredPolygon([d + new Vector2(0, -4), d + new Vector2(4, 0), d + new Vector2(0, 4), d + new Vector2(-4, 0)], col);
        }

        string label = isBoss ? $"{floor + 1:00} BOSS" : $"{floor + 1:00}";
        float w = isBoss ? 64f : 28f;
        _canvas.DrawString(font, new Vector2(x - w * 0.5f, railY - 5f), label, HorizontalAlignment.Center, w, 10, col);
    }

    private static Color WithAlpha(Color c, float alpha) => new(c.R, c.G, c.B, alpha);

    private static float HashUnit(int seed, int salt)
    {
        uint h = (uint)(seed * 747796405 + salt * 2891336453);
        h = ((h >> 16) ^ h) * 0x45d9f3bu;
        h ^= h >> 16;
        return (h & 0xFFFFu) / 65535.0f;
    }
}
