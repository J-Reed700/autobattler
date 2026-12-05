using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Effects;
using AstralBreach.Client.Scenes.Board.Interaction;
using AstralBreach.Domain.Primitives;
using Godot;
using static AstralBreach.Client.Scenes.Board.Geometry.BoardGeometry;

namespace AstralBreach.Client.Scenes.Board.Overlay;

/// <summary>
/// Paints dashed intent arcs and tactical reason badges (Taunt, Guard, Aggro, Hunt, or Damage/Ability) across all
/// enemies during Command Phase, and for the hovered unit's aggro links during active combat.
/// </summary>
internal sealed class EnemyIntentLayer : IOverlayLayer
{
    // The damage badge: its size, how far it rises above its anchor, and how far down its text sits from the anchor.
    private const float BadgeWidth = 54.0f;
    private const float ReasonBadgeWidth = 68.0f;
    private const float AbilityReasonBadgeWidth = 76.0f;
    private const float BadgeHeight = 18.0f;
    private const float BadgeRise = 10.0f;
    private const float BadgeTextDrop = 3.0f;

    private readonly IBoardUnits _units;
    private readonly BoardInteraction _interaction;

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
        foreach (EnemyIntentSnapshot intent in frame.Snapshot.Forecast.EnemyIntents)
        {
            if (!intent.TargetPosition.HasValue || !intent.Reason.HasValue)
            {
                continue;
            }

            if (!isCommand && !MatchesHover(intent, hovered!.Value, hoveredUnit))
            {
                continue;
            }

            Vector3 fromWorld = Above(_units.LocateOr(intent.EnemyUnitId, intent.EnemyPosition), 0.85f);
            Vector3 toWorld = Above(HexToWorld3D(intent.TargetPosition.Value), HexTopY + 0.55f);
            if (frame.TryProject(fromWorld, out Vector2 fromPx) && frame.TryProject(toWorld, out Vector2 toPx))
            {
                PaintIntent(frame, intent, fromPx, toPx);
            }
        }
    }

    internal static string BadgeText(EnemyIntentSnapshot intent) =>
        intent.Reason is { } reason
            ? BoardOverlayText.ForIntent(reason, intent.PredictedDamage, intent.WillCastAbilitySoon)
            : string.Empty;

    private static bool MatchesHover(EnemyIntentSnapshot intent, HexCoord hovered, UnitSnapshot? hoveredUnit) =>
        intent.EnemyPosition == hovered ||
        intent.TargetPosition == hovered ||
        (hoveredUnit is not null && (intent.EnemyUnitId == hoveredUnit.Id || intent.TargetUnitId == hoveredUnit.Id));

    private static void PaintIntent(OverlayFrame frame, EnemyIntentSnapshot intent, Vector2 fromPx, Vector2 toPx)
    {
        float dist = fromPx.DistanceTo(toPx);
        Vector2 mid = ((fromPx + toPx) * 0.5f) + new Vector2(0.0f, -(24.0f + (dist * 0.12f)));
        Color arcCol = ArcColorFor(intent);

        DashedBezier.Draw(frame, fromPx, mid, toPx, arcCol, 2.2f);
        DrawArrowhead(frame, mid, toPx, arcCol);
        DrawBadge(frame, intent, fromPx, mid, toPx, arcCol);
    }

    private static Color ArcColorFor(EnemyIntentSnapshot intent) =>
        intent.Reason switch
        {
            TargetReason.Taunted or TargetReason.Guarded => BoardPalette.IntentGuardArc,
            TargetReason.Threat => BoardPalette.IntentThreatArc,
            TargetReason.CommanderHunt => BoardPalette.IntentHuntArc,
            TargetReason.Role => intent.WillCastAbilitySoon ? BoardPalette.IntentAbilityArc : BoardPalette.IntentAttackArc,
            _ => throw new ArgumentOutOfRangeException(nameof(intent), intent.Reason, "Unhandled target reason.")
        };

    private static void DrawArrowhead(OverlayFrame frame, Vector2 mid, Vector2 toPx, Color arcCol)
    {
        Vector2 dir = (toPx - mid).Normalized();
        Vector2 perp = new(-dir.Y, dir.X);
        Vector2[] arrow =
        [
            toPx,
            toPx - (dir * 10.0f) + (perp * 5.0f),
            toPx - (dir * 10.0f) - (perp * 5.0f)
        ];
        frame.Canvas.DrawColoredPolygon(arrow, arcCol);
    }

    private static void DrawBadge(OverlayFrame frame, EnemyIntentSnapshot intent, Vector2 fromPx, Vector2 mid, Vector2 toPx, Color arcCol)
    {
        Vector2 badgePos = (0.25f * fromPx) + (0.5f * mid) + (0.25f * toPx);
        string badgeText = BadgeText(intent);
        float pillW = intent.Reason == TargetReason.Role
            ? BadgeWidth
            : intent.WillCastAbilitySoon ? AbilityReasonBadgeWidth : ReasonBadgeWidth;
        var pill = new Rect2(badgePos + new Vector2(-pillW * 0.5f, -BadgeRise), new Vector2(pillW, BadgeHeight));
        frame.Canvas.DrawRect(pill, BoardPalette.IntentBadgeFill);
        frame.Canvas.DrawRect(pill, arcCol, false, 1.2f);
        frame.Canvas.DrawString(frame.Font, badgePos + new Vector2(-pillW * 0.5f, BadgeTextDrop), badgeText, HorizontalAlignment.Center, pillW, 11, Colors.White);
    }
}
