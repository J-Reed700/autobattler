using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Interaction;
using AstralBreach.Client.Scenes.Board.Overlay.Preview;
using AstralBreach.Domain.Primitives;
using Godot;
using static AstralBreach.Client.Scenes.Board.Geometry.BoardGeometry;

namespace AstralBreach.Client.Scenes.Board.Overlay;

/// <summary>
/// Predictive tactical sightlines painted while aiming or dragging a unit card over a valid hex: attack reach ring,
/// Phase Stalker opening blink hop, projected first target arc, redirected enemy intent arcs, Bulwark Commander guard
/// tether, and trait synergy tier-breakthrough pill.
/// </summary>
internal sealed class DeploymentPreviewLayer : IOverlayLayer
{
    private const float ArrowLength = 8.0f;
    private const float ArrowHalfWidth = 4.5f;

    private readonly BoardInteraction _interaction;
    private readonly BoundBattle _battle;
    private (BattleSnapshot Snapshot, CardInstanceId CardId, HexCoord Hex, CardPlayPreviewSnapshot? Preview)? _cached;

    public DeploymentPreviewLayer(BoardInteraction interaction, BoundBattle battle)
    {
        _interaction = interaction;
        _battle = battle;
    }

    public void Paint(OverlayFrame frame)
    {
        if (_interaction.Selection.SelectedCard is not CardSnapshot card ||
            _interaction.Gesture.HoveredHex is not HexCoord hovered ||
            ResolvePreview(frame.Snapshot, card.InstanceId, hovered) is not CardPlayPreviewSnapshot preview)
        {
            return;
        }

        PaintReachEnvelope(frame, preview);
        PaintBlinkHop(frame, preview);
        PaintProjectedTarget(frame, preview);
        PaintRedirectedEnemies(frame, preview);
        PaintCommanderGuard(frame, preview);
        PaintSynergyPill(frame, preview);
    }

    private CardPlayPreviewSnapshot? ResolvePreview(BattleSnapshot snapshot, CardInstanceId cardId, HexCoord hex)
    {
        if (_cached is { } hit && ReferenceEquals(hit.Snapshot, snapshot) && hit.CardId == cardId && hit.Hex == hex)
        {
            return hit.Preview;
        }

        CardPlayPreviewSnapshot? preview = _battle.Rules?.PreviewCardPlay(cardId, hex);
        _cached = (snapshot, cardId, hex, preview);
        return preview;
    }

    private static void PaintReachEnvelope(OverlayFrame frame, CardPlayPreviewSnapshot preview)
    {
        Color ring = new(AstralPalette.AccentBrass.R, AstralPalette.AccentBrass.G, AstralPalette.AccentBrass.B, 0.36f);
        foreach (HexCoord hex in preview.ReachHexes)
        {
            HexOutlinePainter.Draw(frame, hex, ring, 1.4f);
        }
    }

    private static void PaintBlinkHop(OverlayFrame frame, CardPlayPreviewSnapshot preview)
    {
        if (preview.Action.BlinkLandingHex is not HexCoord landing)
        {
            return;
        }

        Color violet = AstralPalette.FluxViolet;
        HexOutlinePainter.Draw(frame, landing, new Color(violet.R, violet.G, violet.B, 0.90f), 2.2f);
        if (TryProjectEndpoints(frame, preview.TargetHex, landing, out Vector2 fromPx, out Vector2 toPx))
        {
            DrawArcWithPill(frame, fromPx, toPx, violet, "BLINK", 54.0f, arcLift: 38.0f);
        }
    }

    private static void PaintProjectedTarget(OverlayFrame frame, CardPlayPreviewSnapshot preview)
    {
        if (preview.Action.ProjectedTarget is not UnitTargetSnapshot target)
        {
            return;
        }

        HexCoord origin = preview.Action.BlinkLandingHex ?? preview.TargetHex;
        if (!TryProjectEndpoints(frame, origin, target.TargetPosition, out Vector2 fromPx, out Vector2 toPx))
        {
            return;
        }

        string caption = target.IsInRange ? "FIRST TARGET" : "CLOSING";
        DrawArcWithPill(frame, fromPx, toPx, AstralPalette.AccentBrassBright, caption, 92.0f, arcLift: 30.0f);
    }

    private static void PaintRedirectedEnemies(OverlayFrame frame, CardPlayPreviewSnapshot preview)
    {
        foreach (RedirectedIntentSnapshot redirect in preview.RedirectedEnemies)
        {
            if (TryProjectEndpoints(frame, redirect.EnemyPosition, preview.TargetHex, out Vector2 fromPx, out Vector2 toPx))
            {
                string caption = DeploymentPreviewBadges.RedirectCaption(redirect.NewReason);
                DrawArcWithPill(frame, fromPx, toPx, AstralPalette.ShieldCyan, caption, 84.0f, arcLift: 24.0f);
            }
        }
    }

    private static void PaintCommanderGuard(OverlayFrame frame, CardPlayPreviewSnapshot preview)
    {
        if (preview.Action.GuardedCommanderHex is not HexCoord cmdHex ||
            !TryProjectEndpoints(frame, preview.TargetHex, cmdHex, out Vector2 fromPx, out Vector2 toPx))
        {
            return;
        }

        DrawArcWithPill(frame, fromPx, toPx, AstralPalette.HpGreen, "GUARDS CMD", 82.0f, arcLift: 18.0f);
    }

    private static void PaintSynergyPill(OverlayFrame frame, CardPlayPreviewSnapshot preview)
    {
        if (DeploymentPreviewBadges.SynergyBreakthroughCaption(preview.SynergyDeltas) is not string caption ||
            !frame.TryProject(Above(frame.Space.HexToWorld3D(preview.TargetHex), HexTopY + 0.72f), out Vector2 pt))
        {
            return;
        }

        float pillW = MathF.Max(118.0f, (caption.Length * 6.5f) + 18.0f);
        DrawPill(frame, pt + new Vector2(0.0f, -18.0f), pillW, caption, AstralPalette.TierApexGold);
    }

    private static void DrawArcWithPill(
        OverlayFrame frame,
        Vector2 fromPx,
        Vector2 toPx,
        Color color,
        string caption,
        float pillWidth,
        float arcLift)
    {
        float dist = fromPx.DistanceTo(toPx);
        Vector2 mid = ((fromPx + toPx) * 0.5f) + new Vector2(0.0f, -(arcLift + (dist * 0.10f)));
        DashedBezier.Draw(frame, fromPx, mid, toPx, new Color(color.R, color.G, color.B, 0.90f), 2.2f);
        DrawArrowhead(frame, mid, toPx, color);

        Vector2 badgePos = (0.25f * fromPx) + (0.5f * mid) + (0.25f * toPx);
        DrawPill(frame, badgePos, pillWidth, caption, color);
    }

    private static void DrawPill(OverlayFrame frame, Vector2 center, float width, string text, Color accent)
    {
        var rect = new Rect2(center + new Vector2(-width * 0.5f, -10.0f), new Vector2(width, 18.0f));
        frame.Canvas.DrawRect(rect, new Color(AstralPalette.SurfaceBase.R, AstralPalette.SurfaceBase.G, AstralPalette.SurfaceBase.B, 0.94f));
        frame.Canvas.DrawRect(rect, new Color(accent.R, accent.G, accent.B, 0.85f), filled: false, 1.1f);
        frame.Canvas.DrawString(frame.Font, center + new Vector2(-width * 0.5f, 3.0f), text, HorizontalAlignment.Center, width, 10, accent);
    }

    private static bool TryProjectEndpoints(OverlayFrame frame, HexCoord fromHex, HexCoord toHex, out Vector2 fromPx, out Vector2 toPx)
    {
        fromPx = default;
        toPx = default;
        return frame.TryProject(Above(frame.Space.HexToWorld3D(fromHex), HexTopY + 0.35f), out fromPx) &&
            frame.TryProject(Above(frame.Space.HexToWorld3D(toHex), HexTopY + 0.35f), out toPx);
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
