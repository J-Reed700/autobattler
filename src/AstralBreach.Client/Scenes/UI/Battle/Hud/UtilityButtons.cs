using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Battle.Hud;

/// <summary>The top bar's uniform ghost utility buttons: playback speed, battle mode, deck, sound and menu.</summary>
internal sealed class UtilityButtons
{
    private const float Height = 32f;
    private const int FontSize = 11;

    private readonly Button _speed;
    private readonly Button _mode;
    private readonly Button _deck;
    private readonly Button _mute;
    private readonly Button _menu;

    /// <summary>Builds the buttons at the end of <paramref name="topRow"/>.</summary>
    public UtilityButtons(HBoxContainer topRow)
    {
        var row = new HBoxContainer
        {
            MouseFilter = Control.MouseFilterEnum.Pass,
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter
        };
        row.AddThemeConstantOverride("separation", 6);
        topRow.AddChild(row);

        _speed = Add(row, "1x");
        _mode = Add(row, string.Empty);
        _deck = Add(row, string.Empty);
        _mute = AstralUiKit.CreateGhostButton(UtilityReadings.Sound(muted: false).Text, minHeight: Height, fontSize: FontSize);
        _mute.TooltipText = "Toggle combat and UI sound effects";
        row.AddChild(_mute);
        _menu = Add(row, "MENU");
    }

    public event Action SpeedPressed { add => _speed.Pressed += value; remove => _speed.Pressed -= value; }

    public event Action ModePressed { add => _mode.Pressed += value; remove => _mode.Pressed -= value; }

    public event Action DeckPressed { add => _deck.Pressed += value; remove => _deck.Pressed -= value; }

    public event Action MutePressed { add => _mute.Pressed += value; remove => _mute.Pressed -= value; }

    public event Action MenuPressed { add => _menu.Pressed += value; remove => _menu.Pressed -= value; }

    public void ShowSpeed(string speed) => _speed.Text = speed;

    public void ShowMode(string mode) => _mode.Text = mode;

    /// <summary>Shows <paramref name="deck"/>, lit in brass while gear waits in the stash.</summary>
    public void ShowDeck(DeckButtonReading deck)
    {
        _deck.Text = deck.Text;
        _deck.AddThemeColorOverride("font_color", deck.HasGear ? AstralPalette.AccentBrass : AstralPalette.TextSecondary);
        _deck.TooltipText = deck.Tooltip;
    }

    /// <summary>Shows whether sound is on as <paramref name="sound"/> reads it, in its color.</summary>
    public void ShowSound(SoundReading sound)
    {
        _mute.Text = sound.Text;
        _mute.AddThemeColorOverride("font_color", BattleScreenPalette.Of(sound.Tone));
    }

    private static Button Add(HBoxContainer row, string text)
    {
        Button button = AstralUiKit.CreateGhostButton(text, minHeight: Height, fontSize: FontSize);
        row.AddChild(button);
        return button;
    }
}
