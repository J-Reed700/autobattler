using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Effects;
using AstralBreach.Client.Scenes.Board.Interaction;
using AstralBreach.Domain.Primitives;
using Godot;
using static AstralBreach.Client.Scenes.Board.Geometry.BoardGeometry;

namespace AstralBreach.Client.Scenes.Board.Overlay;

/// <summary>
/// Paints calm dashed intent arcs and tactical reason badges (Taunt, Guard, Aggro, Hunt, or Damage/Ability) across all
/// enemies during Command Phase, snapping into focus on hover, and shows hovered aggro links during active combat.
/// </summary>
internal sealed class EnemyIntentLayer : IOverlayLayer
{
    private const float AmbientArcAlpha = 0.42f;
    private const float FocusedArcAlpha = 1.0f;
    private const float DimmedArcAlpha = 0.16f;
    private const float AmbientArcWidth = 1.6f;
    private const float FocusedArcWidth = 2.6f;
    private const float DimmedArcWidth = 1.2f;
    private const float AmbientPillAlpha = 0.72f;
    private const float FocusedPillAlpha = 0.96f;

    private const float ArrowLength = 9.0f;
    private const float ArrowHalfWidth = 4.5f;

    // The damage badge: its widths, height, how far it rises above its anchor, and how far down its text sits from the anchor.
    private const float BadgeWidth = 54.0f;
    private const float ReasonBadgeWidth = 68.0f;
    private const float AbilityReasonBadgeWidth = 76.0f;
    private const float BadgeHeight = 18.0f;
    private const float BadgeRise = 10.0f;
    private const float BadgeTextDrop = 3.0f;

    private readonly IBoardUnits _units;
    private readonly BoardInteraction _interaction;
    private readonly Vector2[] _arrowPoints = new Vector2[3];

    public EnemyIntentLayer(IBoardUnits units, BoardInteraction interaction)
    {
        _units = units;
        _interaction = interaction;
    }

    public void Paint(OverlayFrame frame)
    {
        bool isCommand = frame.Snapshot.Flow.Phase == BattlePhase.Command;
        HexCoord? hovered = _interaction.Gesture.HoveredHex;
        if (!isCommand && !hovered.HasValue)
        {
            return;
        }

        UnitSnapshot? hoveredUnit = hovered.HasValue ? frame.Snapshot.Battlefield.UnitAt(hovered.Value) : null;
        bool hasHoverFocus = isCommand && hovered.HasValue && HasMatchingIntent(frame.Snapshot.Forecast.EnemyIntents, hovered.Value, hoveredUnit);

        foreach (EnemyIntentSnapshot intent in frame.Snapshot.Forecast.EnemyIntents)
        {
            if (intent.TargetPosition is not HexCoord target || !intent.Reason.HasValue)
            {
                continue;
            }

            bool focused = hovered.HasValue && MatchesHover(intent, hovered.Value, hoveredUnit);
            if (!isCommand && !focused)
            {
                continue;
            }

            if (TryProjectEndpoints(frame, intent, target, out Vector2 fromPx, out Vector2 toPx))
            {
                PaintIntent(frame, intent, fromPx, toPx, !isCommand || focused, hasHoverFocus);
            }
        }
    }

    private bool TryProjectEndpoints(
        OverlayFrame frame,
        EnemyIntentSnapshot intent,
        HexCoord target,
        out Vector2 fromPx,
        out Vector2 toPx)
    {
        Vector3 fromWorld = Above(_units.LocateOr(intent.EnemyUnitId, intent.EnemyPosition), 0.85f);
        Vector3 toWorld = Above(frame.Space.HexToWorld3D(target), HexTopY + 0.55f);
        toPx = default;
        return frame.TryProject(fromWorld, out fromPx) && frame.TryProject(toWorld, out toPx);
    }

    internal static string BadgeText(EnemyIntentSnapshot intent) =>
        intent.Reason is { } reason
            ? BoardOverlayText.ForIntent(reason, intent.PredictedDamage, intent.WillCastAbilitySoon)
            : string.Empty;

    private static bool HasMatchingIntent(IReadOnlyList<EnemyIntentSnapshot> intents, HexCoord hovered, UnitSnapshot? hoveredUnit) =>
        intents.Any(intent => intent.TargetPosition.HasValue && intent.Reason.HasValue && MatchesHover(intent, hovered, hoveredUnit));

    private static bool MatchesHover(EnemyIntentSnapshot intent, HexCoord hovered, UnitSnapshot? hoveredUnit) =>
        intent.EnemyPosition == hovered ||
        intent.TargetPosition == hovered ||
        (hoveredUnit is not null && (intent.EnemyUnitId == hoveredUnit.Id || intent.TargetUnitId == hoveredUnit.Id));

    private void PaintIntent(
        OverlayFrame frame,
        EnemyIntentSnapshot intent,
        Vector2 fromPx,
        Vector2 toPx,
        bool focused,
        bool hasHoverFocus)
    {
        float arcAlpha = focused ? FocusedArcAlpha : hasHoverFocus ? DimmedArcAlpha : AmbientArcAlpha;
        float arcWidth = focused ? FocusedArcWidth : hasHoverFocus ? DimmedArcWidth : AmbientArcWidth;

        float dist = fromPx.DistanceTo(toPx);
        Vector2 mid = ((fromPx + toPx) * 0.5f) + new Vector2(0.0f, -(24.0f + (dist * 0.12f)));
        Color baseArcCol = ArcColorFor(intent);
        Color arcCol = AstralPalette.WithAlpha(baseArcCol, baseArcCol.A * arcAlpha);

        DashedBezier.Draw(frame, fromPx, mid, toPx, arcCol, arcWidth);
        DrawArrowhead(frame, mid, toPx, arcCol);

        if (hasHoverFocus && !focused)
        {
            return;
        }

        DrawBadge(frame, intent, fromPx, mid, toPx, baseArcCol, focused ? FocusedPillAlpha : AmbientPillAlpha);
    }

    private static Color ArcColorFor(EnemyIntentSnapshot intent) =>
        intent.Reason switch
        {
            TargetReason.Taunted or TargetReason.Guarded or TargetReason.CommanderDefense => BoardPalette.IntentGuardArc,
            TargetReason.Threat => BoardPalette.IntentThreatArc,
            TargetReason.CommanderHunt => BoardPalette.IntentHuntArc,
            TargetReason.Role => intent.WillCastAbilitySoon ? BoardPalette.IntentAbilityArc : BoardPalette.IntentAttackArc,
            _ => throw new ArgumentOutOfRangeException(nameof(intent), intent.Reason, "Unhandled target reason.")
        };

    private void DrawArrowhead(OverlayFrame frame, Vector2 mid, Vector2 toPx, Color arcCol)
    {
        Vector2 dir = (toPx - mid).Normalized();
        Vector2 perp = new(-dir.Y, dir.X);
        _arrowPoints[0] = toPx;
        _arrowPoints[1] = toPx - (dir * ArrowLength) + (perp * ArrowHalfWidth);
        _arrowPoints[2] = toPx - (dir * ArrowLength) - (perp * ArrowHalfWidth);
        frame.Canvas.DrawColoredPolygon(_arrowPoints, arcCol);
    }

    private static void DrawBadge(
        OverlayFrame frame,
        EnemyIntentSnapshot intent,
        Vector2 fromPx,
        Vector2 mid,
        Vector2 toPx,
        Color baseArcCol,
        float alpha)
    {
        Vector2 badgePos = (0.25f * fromPx) + (0.5f * mid) + (0.25f * toPx);
        string badgeText = BadgeText(intent);
        float pillW = intent.Reason == TargetReason.Role
            ? BadgeWidth
            : intent.WillCastAbilitySoon ? AbilityReasonBadgeWidth : ReasonBadgeWidth;
        var pill = new Rect2(badgePos + new Vector2(-pillW * 0.5f, -BadgeRise), new Vector2(pillW, BadgeHeight));
        Color fill = BoardPalette.IntentBadgeFill;
        frame.Canvas.DrawRect(pill, AstralPalette.WithAlpha(fill, fill.A * alpha));
        frame.Canvas.DrawRect(pill, AstralPalette.WithAlpha(baseArcCol, alpha), false, 1.2f);
        frame.Canvas.DrawString(frame.Font, badgePos + new Vector2(-pillW * 0.5f, BadgeTextDrop), badgeText, HorizontalAlignment.Center, pillW, 11, AstralPalette.WithAlpha(Colors.White, alpha));
    }
}
