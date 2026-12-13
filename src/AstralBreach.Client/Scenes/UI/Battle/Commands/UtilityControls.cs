using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.Battle.Hud;

namespace AstralBreach.Client.Scenes.UI.Battle.Commands;

/// <summary>
/// What the top bar's utility buttons do: the clash speed, tactical freeze, single-tick step, the battle mode, the
/// deck, the sound and save and menu. Switching the mode rebinds the screen, so the battle reopens in the new mode.
/// </summary>
internal sealed class UtilityControls
{
    private readonly BattleScreenState _state;
    private readonly UtilityButtons _buttons;
    private readonly ClashControl _clash;
    private readonly BattleSignals _signals;
    private readonly Action<BattleBinding, HeroCosmeticsSnapshot> _rebind;

    /// <param name="state">The bound run, its sounds and the clash's pace.</param>
    /// <param name="buttons">The buttons, which show the speed, pause state and sound.</param>
    /// <param name="clash">Toggles tactical freeze and steps one tick while frozen.</param>
    /// <param name="signals">Tells the game the player opened the deck or asked to save and go to the menu.</param>
    /// <param name="rebind">Binds the screen to its run again.</param>
    public UtilityControls(
        BattleScreenState state,
        UtilityButtons buttons,
        ClashControl clash,
        BattleSignals signals,
        Action<BattleBinding, HeroCosmeticsSnapshot> rebind)
    {
        _state = state;
        _buttons = buttons;
        _clash = clash;
        _signals = signals;
        _rebind = rebind;
    }

    /// <summary>Wires each button to what it does.</summary>
    public void Connect()
    {
        _buttons.SpeedPressed += CycleSpeed;
        _buttons.PausePressed += _clash.TogglePause;
        _buttons.StepPressed += _clash.StepOneTick;
        _buttons.ModePressed += SwitchMode;
        _buttons.DeckPressed += ViewDeck;
        _buttons.MutePressed += ToggleMute;
        _buttons.MenuPressed += SaveAndMenu;
    }

    /// <summary>Selects speed tier <paramref name="tierIndex"/> directly from a keyboard shortcut and updates the button.</summary>
    public void SelectSpeedTier(int tierIndex)
    {
        _state.Sfx?.PlayUiClick();
        _state.Pace.SetSpeedTier(tierIndex);
        _buttons.ShowSpeed(_state.Pace.SpeedText);
    }

    private void CycleSpeed()
    {
        _state.Sfx?.PlayUiClick();
        _state.Pace.CycleSpeed();
        _buttons.ShowSpeed(_state.Pace.SpeedText);
    }

    private void SwitchMode()
    {
        if (_state.Binding.Presenter.SwitchMode())
        {
            _state.Sfx?.PlayUiClick();
            _rebind(_state.Binding, _state.Cosmetics);
        }
    }

    private void ViewDeck()
    {
        _state.Sfx?.PlayUiClick();
        _signals.ViewDeckRequested();
    }

    private void ToggleMute()
    {
        if (_state.Sfx is not { } sfx)
        {
            return;
        }

        sfx.Muted = !sfx.Muted;
        _buttons.ShowSound(UtilityReadings.Sound(sfx.Muted));
        if (!sfx.Muted)
        {
            sfx.PlayUiClick();
        }
    }

    private void SaveAndMenu()
    {
        _state.Sfx?.PlayUiClick();
        _signals.SaveAndMenuRequested();
    }
}
