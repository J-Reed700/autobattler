using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.Board.Effects;
using AstralBreach.Domain.Primitives;
using Godot;
using static AstralBreach.Client.Scenes.Board.Geometry.BoardGeometry;

namespace AstralBreach.Client.Scenes.Board.Overlay;

/// <summary>
/// While the player commands, a dashed arc from each enemy to the hex it means to strike, with the damage it predicts.
/// </summary>
internal sealed class EnemyIntentLayer : IOverlayLayer
{
    private readonly IBoardUnits _units;

    public EnemyIntentLayer(IBoardUnits units)
    {
        _units = units;
    }

    public void Paint(OverlayFrame frame)
    {
        if (frame.Snapshot.Flow.Phase != BattlePhase.Command)
        {
            return;
        }

        foreach (EnemyIntentSnapshot intent in frame.Snapshot.Forecast.EnemyIntents)
        {
            if (!intent.TargetPosition.HasValue)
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

    private static void PaintIntent(OverlayFrame frame, EnemyIntentSnapshot intent, Vector2 fromPx, Vector2 toPx)
    {
        float dist = fromPx.DistanceTo(toPx);
        Vector2 mid = ((fromPx + toPx) * 0.5f) + new Vector2(0.0f, -(24.0f + (dist * 0.12f)));
        Color arcCol = intent.WillCastAbilitySoon ? BoardPalette.IntentAbilityArc : BoardPalette.IntentAttackArc;

        DashedBezier.Draw(frame, fromPx, mid, toPx, arcCol, 2.2f);

        // Arrowhead at target
        Vector2 dir = (toPx - mid).Normalized();
        Vector2 perp = new(-dir.Y, dir.X);
        Vector2[] arrow =
        [
            toPx,
            toPx - (dir * 10.0f) + (perp * 5.0f),
            toPx - (dir * 10.0f) - (perp * 5.0f)
        ];
        frame.Canvas.DrawColoredPolygon(arrow, arcCol);

        // Damage badge near curve apex
        Vector2 badgePos = (0.25f * fromPx) + (0.5f * mid) + (0.25f * toPx);
        string badgeText = intent.WillCastAbilitySoon ? $"★ {intent.PredictedDamage}" : $"{intent.PredictedDamage} DMG";
        var pill = new Rect2(badgePos + new Vector2(-27.0f, -10.0f), new Vector2(54.0f, 18.0f));
        frame.Canvas.DrawRect(pill, BoardPalette.IntentBadgeFill);
        frame.Canvas.DrawRect(pill, arcCol, false, 1.2f);
        frame.Canvas.DrawString(frame.Font, badgePos + new Vector2(-27.0f, 3.0f), badgeText, HorizontalAlignment.Center, 54.0f, 11, Colors.White);
    }
}
