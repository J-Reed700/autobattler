using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Interaction;
using AstralBreach.Client.Scenes.Board.Overlay.HoverCard;
using AstralBreach.Domain.Primitives;
using Godot;
using static AstralBreach.Client.Scenes.Board.Geometry.BoardGeometry;

namespace AstralBreach.Client.Scenes.Board.Overlay;

/// <summary>
/// Floating mid-clash hover tactical card: when hovering any unit with no card or unit pickup active, outlines its
/// attack range, draws its live target sightline, and paints a screen-clamped obsidian readout of vitals, stats,
/// cooldowns, statuses, and AI intent.
/// </summary>
internal sealed class UnitHoverCardLayer : IOverlayLayer
{
    private const float CardWidth = 304.0f;
    private const float CardPadding = 10.0f;
    private const float HeaderHeight = 16.0f;
    private const float SubtitleHeight = 14.0f;
    private const float LineHeight = 15.0f;
    private const float AnchorOffsetX = 36.0f;
    private const float EdgeMargin = 10.0f;
    private const float ArrowLength = 8.0f;
    private const float ArrowHalfWidth = 4.5f;

    private readonly Control _board;
    private readonly BoardInteraction _interaction;
    private (BattleSnapshot Snapshot, UnitId UnitId, UnitHoverCardModel Model)? _cached;

    public UnitHoverCardLayer(Control board, BoardInteraction interaction)
    {
        _board = board;
        _interaction = interaction;
    }

    public void Paint(OverlayFrame frame)
    {
        if (HoveredInspectableUnit(frame.Snapshot.Battlefield) is not UnitSnapshot unit)
        {
            return;
        }

        UnitHoverCardModel model = ResolveModel(frame.Snapshot, unit);
        PaintAttackRange(frame, unit, model);
        PaintTargetSightline(frame, unit, model);
        PaintCard(frame, unit, model);
    }

    private UnitHoverCardModel ResolveModel(BattleSnapshot snapshot, UnitSnapshot unit)
    {
        if (_cached is { } hit && ReferenceEquals(hit.Snapshot, snapshot) && hit.UnitId == unit.Id)
        {
            return hit.Model;
        }

        UnitHoverCardModel model = UnitHoverCardMapper.Map(unit, snapshot.Battlefield);
        _cached = (snapshot, unit.Id, model);
        return model;
    }

    private UnitSnapshot? HoveredInspectableUnit(BattlefieldSnapshot battlefield)
    {
        if (_interaction.Selection.SelectedCard is not null ||
            _interaction.Selection.PickedUpUnitId.HasValue ||
            _interaction.Selection.CommanderStepMode ||
            _interaction.Gesture.HoveredHex is not HexCoord hovered)
        {
            return null;
        }

        return battlefield.UnitAt(hovered);
    }

    private static void PaintAttackRange(OverlayFrame frame, UnitSnapshot unit, UnitHoverCardModel model)
    {
        if (model.AttackRange <= 0)
        {
            return;
        }

        Color ringColor = new(model.Accent.R, model.Accent.G, model.Accent.B, 0.34f);
        foreach (HexCoord hex in frame.Space.Board.Hexes)
        {
            int dist = unit.Position.DistanceTo(hex);
            if (dist > 0 && dist <= model.AttackRange)
            {
                HexOutlinePainter.Draw(frame, hex, ringColor, 1.4f);
            }
        }
    }

    private static void PaintTargetSightline(OverlayFrame frame, UnitSnapshot unit, UnitHoverCardModel model)
    {
        if (model.TargetHex is not HexCoord targetHex ||
            !frame.TryProject(Above(frame.Space.HexToWorld3D(unit.Position), HexTopY + 0.45f), out Vector2 fromPx) ||
            !frame.TryProject(Above(frame.Space.HexToWorld3D(targetHex), HexTopY + 0.45f), out Vector2 toPx))
        {
            return;
        }

        float dist = fromPx.DistanceTo(toPx);
        Vector2 mid = ((fromPx + toPx) * 0.5f) + new Vector2(0.0f, -(28.0f + (dist * 0.10f)));
        Color arcColor = new(model.Accent.R, model.Accent.G, model.Accent.B, 0.88f);
        DashedBezier.Draw(frame, fromPx, mid, toPx, arcColor, 2.2f);
        DrawArrowhead(frame, mid, toPx, arcColor);
    }

    private void PaintCard(OverlayFrame frame, UnitSnapshot unit, UnitHoverCardModel model)
    {
        if (!frame.TryProject(Above(frame.Space.HexToWorld3D(unit.Position), HexTopY + 0.70f), out Vector2 anchor))
        {
            return;
        }

        float height = (CardPadding * 2.0f) + HeaderHeight + SubtitleHeight + 6.0f + (model.Lines.Length * LineHeight);
        Rect2 rect = ClampToBoard(anchor, height);
        frame.Canvas.DrawRect(rect, new Color(AstralPalette.SurfaceBase.R, AstralPalette.SurfaceBase.G, AstralPalette.SurfaceBase.B, 0.95f));
        frame.Canvas.DrawRect(new Rect2(rect.Position, new Vector2(rect.Size.X, 2.5f)), model.Accent);
        frame.Canvas.DrawRect(rect, new Color(model.Accent.R, model.Accent.G, model.Accent.B, 0.65f), filled: false, 1.0f);

        float textX = rect.Position.X + CardPadding;
        float textW = rect.Size.X - (CardPadding * 2.0f);
        float y = rect.Position.Y + CardPadding + 11.0f;
        frame.Canvas.DrawString(frame.Font, new Vector2(textX, y), model.Header, HorizontalAlignment.Left, textW, 12, AstralPalette.TextPrimary);
        y += HeaderHeight;
        frame.Canvas.DrawString(frame.Font, new Vector2(textX, y), model.Subtitle, HorizontalAlignment.Left, textW, 9, model.Accent);
        y += SubtitleHeight + 4.0f;

        foreach (UnitHoverCardLine line in model.Lines)
        {
            frame.Canvas.DrawString(frame.Font, new Vector2(textX, y), line.Text, HorizontalAlignment.Left, textW, 10, line.Color);
            y += LineHeight;
        }
    }

    private Rect2 ClampToBoard(Vector2 anchor, float cardHeight)
    {
        Vector2 boardSize = _board.Size;
        float x = anchor.X + AnchorOffsetX;
        if (boardSize.X > 0.0f && x + CardWidth + EdgeMargin > boardSize.X)
        {
            x = anchor.X - AnchorOffsetX - CardWidth;
        }

        float maxX = MathF.Max(EdgeMargin, boardSize.X - CardWidth - EdgeMargin);
        float maxY = MathF.Max(EdgeMargin, boardSize.Y - cardHeight - EdgeMargin);
        x = Math.Clamp(x, EdgeMargin, maxX);
        float y = Math.Clamp(anchor.Y - (cardHeight * 0.45f), EdgeMargin, maxY);
        return new Rect2(x, y, CardWidth, cardHeight);
    }

    private static void DrawArrowhead(OverlayFrame frame, Vector2 mid, Vector2 toPx, Color color)
    {
        Vector2 dir = (toPx - mid).Normalized();
        Vector2 perp = new(-dir.Y, dir.X);
        Vector2[] arrow =
        [
            toPx,
            toPx - (dir * ArrowLength) + (perp * ArrowHalfWidth),
            toPx - (dir * ArrowLength) - (perp * ArrowHalfWidth)
        ];
        frame.Canvas.DrawColoredPolygon(arrow, color);
    }
}
