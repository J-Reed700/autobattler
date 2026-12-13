using AstralBreach.Client.Scenes.UI.Battle.Flow;
using AstralBreach.Client.Scenes.UI.Battle.Reward;
using AstralBreach.Client.Scenes.UI.Battle.Targeting;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Battle.Commands;

/// <summary>
/// The battle's shortcuts, taken from input nothing else handled while the reward modal is closed: right-click or
/// Escape drops the aim, Space starts a clash or toggles Tactical Freeze mid-clash, P toggles pause, period (.) steps
/// one tick while paused, 1-4 pick the speed tier, and M aims the commander's step.
/// </summary>
internal sealed class BattleHotkeys
{
    private readonly RewardModal _reward;
    private readonly BattleRefresh _refresh;
    private readonly ClashControl _clash;
    private readonly CommanderStepping _commander;
    private readonly Action<int> _selectSpeedTier;

    /// <param name="reward">The reward modal, which takes the shortcuts away while it is open.</param>
    /// <param name="refresh">Drops the aim.</param>
    /// <param name="clash">Starts a clash, toggles tactical freeze and steps one tick while paused.</param>
    /// <param name="commander">Aims the commander's step.</param>
    /// <param name="selectSpeedTier">Selects a speed tier by its zero-based index.</param>
    public BattleHotkeys(
        RewardModal reward,
        BattleRefresh refresh,
        ClashControl clash,
        CommanderStepping commander,
        Action<int> selectSpeedTier)
    {
        _reward = reward;
        _refresh = refresh;
        _clash = clash;
        _commander = commander;
        _selectSpeedTier = selectSpeedTier;
    }

    /// <summary>Acts on <paramref name="input"/>, which nothing else handled. The input is left unhandled either way.</summary>
    public void Handle(InputEvent input)
    {
        if (_reward.IsOpen)
        {
            return;
        }

        if (input is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Right })
        {
            _refresh.ClearSelection();
        }
        else if (input is InputEventKey { Pressed: true, Echo: false } key)
        {
            HandleKey(key.Keycode);
        }
    }

    private void HandleKey(Key key)
    {
        switch (key)
        {
            case Key.Escape:
                _refresh.ClearSelection();
                break;
            case Key.Space:
                _clash.StartOrTogglePause();
                break;
            case Key.P:
                _clash.TogglePause();
                break;
            case Key.Period:
                _clash.StepOneTick();
                break;
            case Key.Key1:
                _selectSpeedTier(0);
                break;
            case Key.Key2:
                _selectSpeedTier(1);
                break;
            case Key.Key3:
                _selectSpeedTier(2);
                break;
            case Key.Key4:
                _selectSpeedTier(3);
                break;
            case Key.M:
                _commander.Toggle();
                break;
        }
    }
}
