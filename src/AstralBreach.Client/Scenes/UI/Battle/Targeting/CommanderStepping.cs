using AstralBreach.Application.Commands;
using AstralBreach.Application.Services;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Battle.Flow;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Battle.Targeting;

/// <summary>
/// The commander's step: aimed with M, the step button or a click on the commander, then taken by clicking an
/// adjacent highlighted hex.
/// </summary>
internal sealed class CommanderStepping
{
    private readonly BattleScreenState _state;
    private readonly Action<string> _toast;
    private readonly BattleRefresh _refresh;

    /// <param name="state">The bound battle and the player's selection.</param>
    /// <param name="toast">Shows a toast under the energy core.</param>
    /// <param name="refresh">Shows the battle with the step aimed or taken.</param>
    public CommanderStepping(BattleScreenState state, Action<string> toast, BattleRefresh refresh)
    {
        _state = state;
        _toast = toast;
        _refresh = refresh;
    }

    /// <summary>Starts aiming the commander's step, or stops; nothing happens while the commander can't step.</summary>
    public void Toggle()
    {
        if (_state.Session is not { } session || !session.GetSnapshot().Commander.StepAvailable)
        {
            return;
        }

        _state.Sfx?.PlayUiClick();
        _state.Selection.ToggleCommanderStep();
        _refresh.Refresh(resetActors: false);
        _toast(_state.Selection.CommanderStepMode
            ? "Click an adjacent highlighted hex to step Commander."
            : "Commander step cancelled.");
    }

    /// <summary>Steps the commander of <paramref name="battle"/> to <paramref name="hex"/>, or says why it can't.</summary>
    public void StepTo(BattleSession battle, HexCoord hex)
    {
        CommandResult result = battle.Execute(new MoveCommanderCommand(hex));
        _toast(result.Succeeded ? "Commander repositioned." : BattleCommandErrorText.ForCommanderStep(result.Error));
        if (!result.Succeeded)
        {
            return;
        }

        _state.Sfx?.PlayDeploy();
        _state.Selection.EndCommanderStep();
        _refresh.Refresh(resetActors: false);
    }
}
