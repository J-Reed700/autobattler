using AstralBreach.Client.Scenes.Board.Geometry;
using AstralBreach.Client.Scenes.Board.Highlight;
using AstralBreach.Client.Scenes.Board.Interaction;
using AstralBreach.Client.Scenes.Board.Overlay;
using AstralBreach.Client.Scenes.Board.Scene;
using AstralBreach.Client.Scenes.Board.Standees;
using Godot;

namespace AstralBreach.Client.Scenes.Board;

/// <summary>Brings the board's visuals back in line with the player's interaction and the bound battle after either changes.</summary>
internal sealed class BoardRefresh
{
    private readonly StandeeRoster _roster;
    private readonly HexSlabs _slabs;
    private readonly BoardOverlay _overlay;
    private readonly BoardInteraction _interaction;
    private readonly BoundBattle _battle;
    private readonly Func<BoardSpace> _currentSpace;

    public BoardRefresh(
        StandeeRoster roster,
        HexSlabs slabs,
        BoardOverlay overlay,
        BoardInteraction interaction,
        BoundBattle battle,
        Func<BoardSpace> currentSpace)
    {
        _roster = roster;
        _slabs = slabs;
        _overlay = overlay;
        _interaction = interaction;
        _battle = battle;
        _currentSpace = currentSpace;
    }

    /// <summary>Lifts the picked-up unit's standee, hovering it over the hex a drag would drop it on when it may move there.</summary>
    public void Pickup()
    {
        Vector3? dragPreview = null;
        if (_interaction.Selection.PickedUpUnitId.HasValue && _interaction.Gesture.IsDragging && _interaction.Gesture.HoveredHex.HasValue && _battle.Rules is not null &&
            _battle.Rules.IsValidRepositionDestination(_interaction.Selection.PickedUpUnitId.Value, _interaction.Gesture.HoveredHex.Value))
        {
            dragPreview = _currentSpace().FloorOf(_interaction.Gesture.HoveredHex.Value);
        }

        _roster.ShowPickup(_interaction.Selection.PickedUpUnitId, dragPreview);
    }

    /// <summary>Lights the slabs for the current selection, the hovered hex, the breaches due, and commander consecration.</summary>
    public void Tiles() =>
        _slabs.Show(
            new HexHighlighter(_battle.Rules, _battle.Snapshot, _interaction.Selection),
            _interaction.Gesture.HoveredHex,
            _battle.Snapshot,
            _roster.CommanderConsecrationColor);

    public void Overlay() => _overlay.Redraw();

    /// <summary>Brings the pickup, the slabs and the overlay back in line, after the selection or the battle changed.</summary>
    public void All()
    {
        Pickup();
        Tiles();
        Overlay();
    }
}
