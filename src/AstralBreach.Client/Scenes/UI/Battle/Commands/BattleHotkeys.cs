using AstralBreach.Client.Scenes.UI.Battle.Flow;
using AstralBreach.Client.Scenes.UI.Battle.Reward;
using AstralBreach.Client.Scenes.UI.Battle.Targeting;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Battle.Commands;

/// <summary>
/// The battle's shortcuts, taken from input nothing else handled while the reward modal is closed: a right click or
/// Escape drops the aim, Space starts a clash and M aims the commander's step.
/// </summary>
internal sealed class BattleHotkeys
{
    private readonly RewardModal _reward;
    private readonly BattleRefresh _refresh;
    private readonly ClashControl _clash;
    private readonly CommanderStepping _commander;
    private readonly Action _toggleRecount;

    /// <param name="reward">The reward modal, which takes the shortcuts away while it is open.</param>
    /// <param name="refresh">Drops the aim.</param>
    /// <param name="clash">Starts a clash.</param>
    /// <param name="commander">Aims the commander's step.</param>
    /// <param name="toggleRecount">Toggles the live Astral Recount causal telemetry drawer.</param>
    public BattleHotkeys(
        RewardModal reward,
        BattleRefresh refresh,
        ClashControl clash,
        CommanderStepping commander,
        Action toggleRecount)
    {
        _reward = reward;
        _refresh = refresh;
        _clash = clash;
        _commander = commander;
        _toggleRecount = toggleRecount;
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
                _clash.StartClash();
                break;
            case Key.M:
                _commander.Toggle();
                break;
            case Key.Tab:
                _toggleRecount();
                break;
        }
    }
}
