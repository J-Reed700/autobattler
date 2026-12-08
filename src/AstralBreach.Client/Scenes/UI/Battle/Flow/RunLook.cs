using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board;
using AstralBreach.Client.Scenes.UI.Battle.Hud;

namespace AstralBreach.Client.Scenes.UI.Battle.Flow;

/// <summary>
/// Gives the battle screen the look its run asks for: the commander's cosmetics on every surface that shows the
/// commander, and the commander's faction and the act's theme on the bar and the board.
/// </summary>
internal sealed class RunLook
{
    private readonly BattleScreenState _state;
    private readonly HexBoard3DView _board;
    private readonly TopBar _topBar;
    private readonly CommanderBarkOverlay _barks;
    private readonly UnitInspectorPanel _inspector;
    private readonly CardHandView _hand;

    /// <param name="state">What the screen keeps while it shows the run: the cosmetics the player owns and wears.</param>
    /// <param name="board">Wears the commander's cosmetics and the act's theme.</param>
    /// <param name="topBar">Wears the commander's faction and cosmetics.</param>
    /// <param name="barks">Shows the commander's portrait in its cosmetics.</param>
    /// <param name="inspector">Shows the commander's dossier in its cosmetics.</param>
    /// <param name="hand">Styles Heroic cards by the commander's frame and set.</param>
    public RunLook(
        BattleScreenState state,
        HexBoard3DView board,
        TopBar topBar,
        CommanderBarkOverlay barks,
        UnitInspectorPanel inspector,
        CardHandView hand)
    {
        _state = state;
        _board = board;
        _topBar = topBar;
        _barks = barks;
        _inspector = inspector;
        _hand = hand;
    }

    /// <summary>Dresses <paramref name="run"/>'s commander in the cosmetics the state holds.</summary>
    public void Dress(RunSnapshot run)
    {
        CommanderCosmeticLook look = CommanderCosmeticLook.From(_state.Cosmetics, run.Commander.Definition.Id, _state.Binding.Catalog);
        _board.SetPlayerCommanderCosmetics(look.EquippedList());
        _board.SetPlayerCommanderSetResonance(look.ActiveSet);
        _topBar.ApplyCosmetics(look);
        _barks.SetCommanderCosmetics(look);
        _inspector.SetCommanderCosmetics(look);
        _hand.SetCommanderCosmetics(look.Frame, look.ActiveSet);
    }

    /// <summary>Themes the bar by <paramref name="run"/>'s commander and the board by its act.</summary>
    public void Theme(RunSnapshot run)
    {
        _topBar.ApplyTheme(run.Commander.Definition.FactionTag);
        _board.SetActTheme(run.Progress.ActNumber);
    }
}
