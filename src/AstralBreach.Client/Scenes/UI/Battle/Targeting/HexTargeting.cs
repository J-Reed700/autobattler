using AstralBreach.Client.Scenes.UI.Battle.Flow;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Battle.Targeting;

/// <summary>Handles a click on a board hex, as <see cref="HexClick"/> decides it, through the part that owns the action.</summary>
internal sealed class HexTargeting
{
    private readonly BattleScreenState _state;
    private readonly CardTargeting _cards;
    private readonly UnitTargeting _units;
    private readonly CommanderStepping _commander;
    private readonly Action<string> _toast;
    private readonly BattleRefresh _refresh;

    /// <param name="state">The bound battle and the player's selection.</param>
    /// <param name="cards">Plays the selected card.</param>
    /// <param name="units">Picks up and moves the player's units.</param>
    /// <param name="commander">Aims and takes the commander's step.</param>
    /// <param name="toast">Shows a toast under the energy core.</param>
    /// <param name="refresh">Drops the aim when a picked-up unit is put back.</param>
    public HexTargeting(
        BattleScreenState state,
        CardTargeting cards,
        UnitTargeting units,
        CommanderStepping commander,
        Action<string> toast,
        BattleRefresh refresh)
    {
        _state = state;
        _cards = cards;
        _units = units;
        _commander = commander;
        _toast = toast;
        _refresh = refresh;
    }

    /// <summary>Handles a click on <paramref name="hex"/>.</summary>
    public void Click(HexCoord hex)
    {
        if (_state.Session is not { } session)
        {
            return;
        }

        switch (HexClick.For(session.GetSnapshot(), hex, _state.Selection))
        {
            case { Kind: HexClickKind.PutBack }:
                _refresh.ClearSelection();
                _toast("Placement unchanged.");
                break;
            case { Kind: HexClickKind.Reposition, Unit: { } pickedUp }:
                _units.Reposition(pickedUp.Id, hex);
                break;
            case { Kind: HexClickKind.StepCommander }:
                _commander.StepTo(session, hex);
                break;
            case { Kind: HexClickKind.PlayCard }:
                _cards.PlayOn(hex);
                break;
            case { Kind: HexClickKind.PickUp, Unit: { } unit }:
                _units.PickUp(unit);
                break;
            case { Kind: HexClickKind.ToggleStep }:
                _commander.Toggle();
                break;
        }
    }
}
