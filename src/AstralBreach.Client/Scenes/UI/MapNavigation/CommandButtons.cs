using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>The header bar's buttons: the battle mode pill, the deck, which counts the gear waiting in the stash, and MENU.</summary>
internal sealed class CommandButtons
{
    private readonly Button _mode;
    private readonly Button _deck;

    /// <summary>Builds the buttons at the end of <paramref name="row"/>, each raising its signal of <paramref name="signals"/>.</summary>
    public CommandButtons(HBoxContainer row, ActMapSignals signals)
    {
        var group = new HBoxContainer { SizeFlagsVertical = Control.SizeFlags.ShrinkCenter, MouseFilter = Control.MouseFilterEnum.Pass };
        group.AddThemeConstantOverride("separation", 6);
        row.AddChild(group);

        _mode = AstralUiKit.CreateGhostButton(string.Empty, minHeight: 32f, fontSize: 11);
        _mode.TooltipText = $"Click to switch between {BattleModeText.Name(BattleModeKind.TacticalClash)} and {BattleModeText.Name(BattleModeKind.RealtimeBlitz)}.";
        _mode.Pressed += signals.ToggleMode;
        group.AddChild(_mode);

        _deck = AstralUiKit.CreateGhostButton(string.Empty, minHeight: 32f, fontSize: 11);
        _deck.Pressed += signals.ViewDeck;
        group.AddChild(_deck);

        Button menu = AstralUiKit.CreateGhostButton("MENU", minHeight: 32f, fontSize: 11);
        menu.TooltipText = "Save & Return to Title";
        menu.Pressed += signals.SaveAndReturnToTitle;
        group.AddChild(menu);
    }

    /// <summary>Shows <paramref name="buttons"/>, the deck button lit in brass while gear waits in the stash.</summary>
    public void Show(CommandButtonsModel buttons)
    {
        _mode.Text = buttons.Mode;
        _deck.Text = buttons.Deck.Text;
        _deck.AddThemeColorOverride("font_color", buttons.Deck.HasGear ? AstralPalette.AccentBrass : AstralPalette.TextSecondary);
        _deck.TooltipText = buttons.Deck.Tooltip;
    }
}
