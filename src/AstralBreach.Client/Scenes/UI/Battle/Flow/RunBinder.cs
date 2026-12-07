using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board;
using AstralBreach.Client.Scenes.UI.Battle.Callouts;
using AstralBreach.Client.Scenes.UI.Battle.Hud;
using AstralBreach.Client.Scenes.UI.Battle.Reward;

namespace AstralBreach.Client.Scenes.UI.Battle.Flow;

/// <summary>
/// Binds the battle screen to a run, ready to open its battle or show its reward: the screen starts with nothing
/// aimed and no overlay up, and the commander's faction, cosmetics and act set the screen's look.
/// </summary>
internal sealed class RunBinder
{
    private readonly BattleScreenState _state;
    private readonly HexBoard3DView _board;
    private readonly MomentCallout _callout;
    private readonly RewardModal _reward;
    private readonly BattleCosmeticTargets _cosmeticTargets;

    /// <param name="state">What the screen keeps while it shows the run.</param>
    /// <param name="board">Wears the commander's cosmetics and the act's theme.</param>
    /// <param name="callout">Drops any callout still showing.</param>
    /// <param name="reward">Closes the reward modal.</param>
    /// <param name="cosmeticTargets">Battle UI views styled with the commander's equipped cosmetics.</param>
    public RunBinder(
        BattleScreenState state,
        HexBoard3DView board,
        MomentCallout callout,
        RewardModal reward,
        BattleCosmeticTargets cosmeticTargets)
    {
        _state = state;
        _board = board;
        _callout = callout;
        _reward = reward;
        _cosmeticTargets = cosmeticTargets;
    }

    /// <summary>Binds the screen to <paramref name="binding"/>'s run, whose player owns and wears <paramref name="cosmetics"/>.</summary>
    public void Bind(BattleBinding binding, HeroCosmeticsSnapshot cosmetics)
    {
        _state.Bind(binding, cosmetics);
        RunSnapshot run = binding.Run.GetSnapshot();
        _cosmeticTargets.Inspector.BindCatalog(binding.Catalog);
        _cosmeticTargets.Inspector.Clear();
        Dress(run);
        _reward.Close();
        _callout.Stop();
        _cosmeticTargets.TopBar.ApplyTheme(run.Commander.Definition.FactionTag);
        _cosmeticTargets.TopBar.Utilities.ShowSound(UtilityReadings.Sound(binding.Sfx?.Muted == true));
        _cosmeticTargets.Barks.ResetForBattle();
        _board.SetActTheme(run.Progress.ActNumber);
        _cosmeticTargets.TopBar.ShowRun(run);
    }

    /// <summary>Takes up <paramref name="cosmetics"/>, the cosmetics the player now owns and wears, and dresses the commander in them once bound.</summary>
    public void Redress(HeroCosmeticsSnapshot cosmetics)
    {
        _state.Redress(cosmetics);
        if (_state.IsBound)
        {
            Dress(_state.Binding.Run.GetSnapshot());
        }
    }

    private void Dress(RunSnapshot run)
    {
        CommanderCosmeticLook look = CommanderCosmeticLook.From(_state.Cosmetics, run.Commander.Definition.Id, _state.Binding.Catalog);
        _board.SetPlayerCommanderCosmetics(look.EquippedList());
        _board.SetPlayerCommanderSetResonance(look.ActiveSet);
        _cosmeticTargets.TopBar.ApplyCosmetics(look);
        _cosmeticTargets.Barks.SetCommanderCosmetics(look);
        _cosmeticTargets.Inspector.SetCommanderCosmetics(look);
        _cosmeticTargets.Hand.SetCommanderCosmetics(look.Frame, look.ActiveSet);
    }
}
