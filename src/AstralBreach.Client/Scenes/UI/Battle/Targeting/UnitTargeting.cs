using AstralBreach.Application.Commands;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Battle.Flow;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Battle.Targeting;

/// <summary>
/// Inspects and moves the units on the board: a hover shows the unit under the pointer in the inspector, a click or a
/// drag picks up one of the player's units, and the picked-up unit moves to the hex it is dropped on, or swaps with
/// the unit there.
/// </summary>
internal sealed class UnitTargeting
{
    private readonly BattleScreenState _state;
    private readonly SelectionView _aim;
    private readonly UnitInspectorPanel _inspector;
    private readonly Action<string> _toast;
    private readonly BattleRefresh _refresh;

    /// <param name="state">The bound battle and the player's selection.</param>
    /// <param name="aim">Shows the picked-up unit's moves on the board.</param>
    /// <param name="inspector">Shows the unit picked up or under the pointer.</param>
    /// <param name="toast">Shows a toast under the energy core.</param>
    /// <param name="refresh">Shows the battle once a unit has moved.</param>
    public UnitTargeting(
        BattleScreenState state,
        SelectionView aim,
        UnitInspectorPanel inspector,
        Action<string> toast,
        BattleRefresh refresh)
    {
        _state = state;
        _aim = aim;
        _inspector = inspector;
        _toast = toast;
        _refresh = refresh;
    }

    /// <summary>Shows the unit on <paramref name="hex"/>, now under the pointer, in the inspector; null once the pointer leaves the board.</summary>
    public void Inspect(HexCoord? hex)
    {
        if (hex is not { } hovered || _state.Session is not { } session)
        {
            return;
        }

        UnitSnapshot? unit = session.GetSnapshot().Battlefield.Units.FirstOrDefault(u => u.Position == hovered);
        if (unit is not null)
        {
            ShowInInspector(unit);
        }
    }

    /// <summary>Picks up <paramref name="unit"/>, clicked on the board.</summary>
    public void PickUp(UnitSnapshot unit)
    {
        _state.Sfx?.PlayCardSelect();
        _state.Selection.PickUp(unit.Id);
        ShowInInspector(unit);
        _aim.ShowOnBoard();
        _toast($"Picked up {unit.Profile.Name} — click a highlighted hex to move or swap (Right-click / ESC to cancel).");
    }

    /// <summary>Takes up the board's pickup: <paramref name="unitId"/>, picked up by a drag, or none when it is null.</summary>
    public void TakePickup(UnitId? unitId)
    {
        _state.Selection.PickUp(unitId);
        if (unitId is not { } pickedUp || _state.Session is not { } session)
        {
            return;
        }

        _state.Sfx?.PlayCardSelect();
        UnitSnapshot? unit = session.GetSnapshot().Battlefield.Units.FirstOrDefault(u => u.Id == pickedUp);
        if (unit is not null)
        {
            ShowInInspector(unit);
            _toast($"Moving {unit.Profile.Name} — drop on any highlighted deploy hex or swap with another placed unit.");
        }
    }

    /// <summary>
    /// Moves <paramref name="unitId"/> to <paramref name="destination"/>, or swaps it with the unit there; the pickup
    /// ends either way, and a refused move says why.
    /// </summary>
    public void Reposition(UnitId unitId, HexCoord destination)
    {
        if (_state.Session is null)
        {
            return;
        }

        CommandResult result = _state.Binding.Presenter.RepositionUnit(unitId, destination);
        if (result.Succeeded)
        {
            _state.Sfx?.PlayDeploy();
        }

        _state.Selection.PickUp(null);
        _toast(result.Succeeded ? "Unit repositioned." : BattleCommandErrorText.ForReposition(result.Error));
        _refresh.Refresh();
    }

    private void ShowInInspector(UnitSnapshot unit)
    {
        _state.InspectUnit(unit.Id);
        _inspector.ShowUnit(unit, _state.Binding.Catalog.GetUnit(unit.Profile.DefId));
    }
}
