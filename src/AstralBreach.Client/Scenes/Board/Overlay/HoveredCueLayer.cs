using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Highlight;
using AstralBreach.Client.Scenes.Board.Interaction;
using AstralBreach.Domain.Primitives;
using Godot;
using static AstralBreach.Client.Scenes.Board.Geometry.BoardGeometry;

namespace AstralBreach.Client.Scenes.Board.Overlay;

/// <summary>A label over the hovered hex saying what a click there does: deploy, cast, step, move, swap or drag.</summary>
internal sealed class HoveredCueLayer : IOverlayLayer
{
    private readonly BoardInteraction _interaction;
    private readonly BoundBattle _battle;

    public HoveredCueLayer(BoardInteraction interaction, BoundBattle battle)
    {
        _interaction = interaction;
        _battle = battle;
    }

    public void Paint(OverlayFrame frame)
    {
        if (_interaction.Gesture.HoveredHex is not HexCoord hovered || _battle.Rules is null)
        {
            return;
        }

        HexHighlightKind highlight = new HexHighlighter(_battle.Rules, frame.Snapshot, _interaction.Selection).Classify(hovered);
        if (HoveredCue.For(highlight, _interaction.Selection, frame.Snapshot.Battlefield.UnitAt(hovered)) is not HoveredCue cue ||
            !frame.TryProject(Above(frame.Space.HexToWorld3D(hovered), HexTopY + 0.35f), out Vector2 pt))
        {
            return;
        }

        var rect = new Rect2(pt + new Vector2(-46.0f, -12.0f), new Vector2(92.0f, 20.0f));
        frame.Canvas.DrawRect(rect, new Color(AstralPalette.SurfaceBase.R, AstralPalette.SurfaceBase.G, AstralPalette.SurfaceBase.B, 0.94f));
        frame.Canvas.DrawRect(rect, cue.Color, false, 1.0f);
        frame.Canvas.DrawString(frame.Font, pt + new Vector2(-46.0f, 2.0f), cue.Text, HorizontalAlignment.Center, 92.0f, 10, cue.Color);
    }
}
