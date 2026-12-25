using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Interaction;
using AstralBreach.Domain.Primitives;
using Godot;
using static AstralBreach.Client.Scenes.Board.Geometry.BoardGeometry;

namespace AstralBreach.Client.Scenes.Board.Overlay;

/// <summary>
/// The arc the player aims along: from a picked-up unit to where it would land, or from the selected card to the
/// pointer.
/// </summary>
internal sealed class TargetingArcLayer : IOverlayLayer
{
    private const int CardArcSegments = 24;

    private readonly Control _board;
    private readonly BoardInteraction _interaction;
    private readonly BoundBattle _battle;
    private readonly Vector2[] _arcPoints = new Vector2[CardArcSegments + 1];

    public TargetingArcLayer(Control board, BoardInteraction interaction, BoundBattle battle)
    {
        _board = board;
        _interaction = interaction;
        _battle = battle;
    }

    public void Paint(OverlayFrame frame)
    {
        if (_interaction.Selection.PickedUpUnitId is UnitId pickedUp)
        {
            PaintPickupArc(frame, pickedUp);
            return;
        }

        if (_interaction.Selection.SelectedCard is CardSnapshot card && _interaction.Selection.CardOriginGlobal is Vector2 cardOrigin)
        {
            PaintCardArc(frame, card, cardOrigin - _board.GlobalPosition);
        }
    }

    private void PaintPickupArc(OverlayFrame frame, UnitId pickedUp)
    {
        UnitSnapshot? pickedUnit = frame.Snapshot.Battlefield.Units.FirstOrDefault(u => u.Id == pickedUp);
        if (pickedUnit is null || !frame.TryProject(Above(frame.Space.HexToWorld3D(pickedUnit.Position), HexTopY + 0.35f), out Vector2 originScreen))
        {
            return;
        }

        Vector2 targetScreen = PickupTarget(frame, pickedUp);
        Vector2 arcMid = ((originScreen + targetScreen) * 0.5f) + new Vector2(0.0f, -48.0f);
        Color arcCol = AstralPalette.AccentBrass;
        DashedBezier.Draw(frame, originScreen, arcMid, targetScreen, arcCol, 2.5f);
        frame.Canvas.DrawCircle(targetScreen, 5.5f, arcCol);
    }

    // The arc snaps to the hovered hex once the unit may move there, and otherwise follows the pointer.
    private Vector2 PickupTarget(OverlayFrame frame, UnitId pickedUp)
    {
        if (_interaction.Gesture.HoveredHex is HexCoord hovered &&
            _battle.Rules is not null &&
            _battle.Rules.IsValidRepositionDestination(pickedUp, hovered) &&
            frame.TryProject(Above(frame.Space.HexToWorld3D(hovered), HexTopY + 0.12f), out Vector2 snappedScreen))
        {
            return snappedScreen;
        }

        return _interaction.Gesture.PointerPosition;
    }

    private void PaintCardArc(OverlayFrame frame, CardSnapshot card, Vector2 localOrigin)
    {
        Vector2 pointer = _interaction.Gesture.PointerPosition;
        Vector2 mid = ((localOrigin + pointer) * 0.5f) + new Vector2(0.0f, -65.0f);
        Color arcColor = AstralPalette.ForCardType(card.Profile.CardType);

        for (int i = 0; i <= CardArcSegments; i++)
        {
            _arcPoints[i] = QuadraticBezier.At(localOrigin, mid, pointer, (float)i / CardArcSegments);
        }

        frame.Canvas.DrawPolyline(_arcPoints, AstralPalette.WithAlpha(arcColor, 0.35f), 7.0f, true);
        frame.Canvas.DrawPolyline(_arcPoints, arcColor, 3.0f, true);
        frame.Canvas.DrawCircle(pointer, 6.5f, arcColor);
    }
}
