using AstralBreach.Client.Scenes.Board.Camera;
using AstralBreach.Client.Scenes.Board.Interaction;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Pointer;

/// <summary>
/// Turns the pointer on the board into the player's intent: hovering hexes, clicking them, and pressing a unit placed
/// this round to drag it somewhere else, or to pick it up with a quick click.
/// </summary>
internal sealed class BoardInput
{
    private readonly BoardInteraction _interaction;
    private readonly BoundBattle _battle;
    private readonly BoardProjection _projection;
    private readonly BoardRefresh _refresh;
    private readonly BoardSignals _signals;

    public BoardInput(BoardInteraction interaction, BoundBattle battle, BoardProjection projection, BoardRefresh refresh, BoardSignals signals)
    {
        _interaction = interaction;
        _battle = battle;
        _projection = projection;
        _refresh = refresh;
        _signals = signals;
    }

    public void Handle(InputEvent inputEvent)
    {
        if (inputEvent is InputEventMouseMotion motion)
        {
            Move(motion.Position);
        }
        else if (inputEvent is InputEventMouseButton { ButtonIndex: MouseButton.Left } left)
        {
            _interaction.Gesture.PointAt(left.Position);
            UpdateHover(left.Position);
            if (left.Pressed)
            {
                Press(left.Position);
            }
            else if (_interaction.Gesture.DragCandidate is UnitId candidate)
            {
                Release(candidate);
            }
        }
        else if (inputEvent is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Right })
        {
            CancelPickup();
        }
    }

    /// <summary>Clears the hovered hex once the pointer leaves the board.</summary>
    public void PointerLeft()
    {
        if (_interaction.Gesture.HoveredHex.HasValue)
        {
            ChangeHover(null);
        }
    }

    /// <summary>Tracks a dragged hand card's pointer in board coordinates so highlights and sightlines stay live.</summary>
    public void UpdateDragPointer(Vector2 localPosition)
    {
        _interaction.Gesture.PointAt(localPosition);
        UpdateHover(localPosition);
        _refresh.Overlay();
    }

    /// <summary>Picks the board hex under <paramref name="localPosition"/>, or null when no hex lies there.</summary>
    public HexCoord? PickHexAt(Vector2 localPosition) =>
        _battle.Rules is not null && _projection.TryPickHex(localPosition, out HexCoord? hex) ? hex : null;

    private void Move(Vector2 position)
    {
        _interaction.Gesture.PointAt(position);
        UpdateHover(position);

        if (_interaction.Gesture.ShouldStartDragging(position))
        {
            _interaction.StartDragging();
            _signals.UnitPickupChanged(_interaction.Selection.PickedUpUnitId);
            _refresh.Pickup();
            _refresh.Tiles();
        }

        if (_interaction.Gesture.IsDragging)
        {
            _refresh.Pickup();
        }

        if (_interaction.Selection.SelectedCard is not null || _interaction.Selection.PickedUpUnitId.HasValue)
        {
            _refresh.Overlay();
        }
    }

    private void Press(Vector2 position)
    {
        if (_interaction.Gesture.HoveredHex is not HexCoord hovered)
        {
            return;
        }

        // Start a drag/click candidate when pressing on a repositionable unit placed this round.
        if (_interaction.Selection.IsFreeToDrag && _battle.Snapshot?.Battlefield.UnitAt(hovered) is { Condition.CanReposition: true } candidate)
        {
            _interaction.Gesture.ArmDrag(candidate.Id, hovered, position);
            return;
        }

        _signals.HexClicked(hovered);
    }

    private void Release(UnitId candidate)
    {
        HexCoord origin = _interaction.Gesture.DragOrigin;
        bool wasDrag = _interaction.Gesture.IsDragging;
        _interaction.Gesture.DisarmDrag();

        if (!wasDrag)
        {
            // Quick click without dragging -> click-to-pickup flow in BattleScreen.
            _signals.HexClicked(origin);
        }
        else if (_interaction.Gesture.HoveredHex is HexCoord hovered && hovered != origin)
        {
            _signals.UnitRepositionRequested(candidate, hovered);
        }
        else
        {
            _interaction.Selection.DropPickup();
            _signals.UnitPickupChanged(null);
            _refresh.All();
        }
    }

    private void CancelPickup()
    {
        if (!_interaction.Selection.PickedUpUnitId.HasValue && !_interaction.Gesture.DragCandidate.HasValue)
        {
            return;
        }

        _interaction.CancelPickup();
        _signals.UnitPickupChanged(null);
        _refresh.All();
    }

    private void UpdateHover(Vector2 position)
    {
        if (_battle.Rules is not null && _projection.TryPickHex(position, out HexCoord? hex) && hex != _interaction.Gesture.HoveredHex)
        {
            ChangeHover(hex);
        }
    }

    private void ChangeHover(HexCoord? hex)
    {
        _interaction.Gesture.Hover(hex);
        _signals.HexHovered(hex);
        _refresh.Tiles();
        _refresh.Overlay();
    }
}
