using AstralBreach.Application.Snapshots;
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
    private readonly UnitInspectorPanel _inspector;
    private readonly TopBar _topBar;
    private readonly CommanderBarkOverlay _barks;
    private readonly MomentCallout _callout;
    private readonly RewardModal _reward;
    private readonly RunLook _look;

    /// <param name="state">What the screen keeps while it shows the run.</param>
    /// <param name="inspector">Looks units up in the run's catalog.</param>
    /// <param name="topBar">Shows the run's readouts.</param>
    /// <param name="barks">Starts the battle's barks afresh.</param>
    /// <param name="callout">Drops any callout still showing.</param>
    /// <param name="reward">Closes the reward modal.</param>
    /// <param name="look">Gives the screen the commander's cosmetics, faction and the act's theme.</param>
    public RunBinder(
        BattleScreenState state,
        UnitInspectorPanel inspector,
        TopBar topBar,
        CommanderBarkOverlay barks,
        MomentCallout callout,
        RewardModal reward,
        RunLook look)
    {
        _state = state;
        _inspector = inspector;
        _topBar = topBar;
        _barks = barks;
        _callout = callout;
        _reward = reward;
        _look = look;
    }

    /// <summary>Binds the screen to <paramref name="binding"/>'s run, whose player owns and wears <paramref name="cosmetics"/>.</summary>
    public void Bind(BattleBinding binding, HeroCosmeticsSnapshot cosmetics)
    {
        _state.Bind(binding, cosmetics);
        RunSnapshot run = binding.Run.GetSnapshot();
        _inspector.BindCatalog(binding.Catalog);
        _inspector.Clear();
        _look.Dress(run);
        _reward.Close();
        _callout.Stop();
        _look.Theme(run);
        _topBar.Utilities.ShowSound(UtilityReadings.Sound(binding.Sfx?.Muted == true));
        _barks.ResetForBattle();
        _topBar.ShowRun(run);
    }

    /// <summary>Takes up <paramref name="cosmetics"/>, the cosmetics the player now owns and wears, and dresses the commander in them once bound.</summary>
    public void Redress(HeroCosmeticsSnapshot cosmetics)
    {
        _state.Redress(cosmetics);
        if (_state.IsBound)
        {
            _look.Dress(_state.Binding.Run.GetSnapshot());
        }
    }
}
