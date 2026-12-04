using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Market;

/// <summary>The Chassis Purge's tray under its heading: the purge's status, and the toggle that opens the deck picker.</summary>
internal sealed class ChassisPurgeTray
{
    private readonly Label _status;
    private readonly Button _toggle;

    /// <summary>Adds the tray to the <paramref name="bottomRow"/> it shares with the relics.</summary>
    public ChassisPurgeTray(HBoxContainer bottomRow, Action toggle)
    {
        ArgumentNullException.ThrowIfNull(bottomRow);
        ArgumentNullException.ThrowIfNull(toggle);
        VBoxContainer purgeInner = AddTray(bottomRow);

        _status = new Label
        {
            Text = "Permanently remove a card from your deck.",
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        AstralUiKit.StyleBodyLabel(_status, 13, AstralPalette.TextSecondary);
        purgeInner.AddChild(_status);

        _toggle = AstralUiKit.CreateSecondaryButton("PURGE A CARD", minHeight: 38f, fontSize: 12);
        _toggle.Pressed += toggle;
        purgeInner.AddChild(_toggle);
    }

    public void Show(ChassisPurgeModel purge)
    {
        ArgumentNullException.ThrowIfNull(purge);
        _status.Text = purge.Status;
        _toggle.Text = purge.Toggle;
        _toggle.Disabled = !purge.ToggleEnabled;
    }

    // Adds the heading and the tray, and returns the column the status and toggle go in.
    private static VBoxContainer AddTray(HBoxContainer bottomRow)
    {
        // Chassis Purge Service Tray
        var purgeCol = new VBoxContainer { CustomMinimumSize = new Vector2(320f, 0f) };
        purgeCol.AddThemeConstantOverride("separation", 8);
        bottomRow.AddChild(purgeCol);

        purgeCol.AddChild(MarketSectionHeader.Create("CHASSIS PURGE"));

        var purgePanel = new PanelContainer { CustomMinimumSize = new Vector2(0f, 168f) };
        purgePanel.AddThemeStyleboxOverride("panel", AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, 3));
        purgeCol.AddChild(purgePanel);

        var purgeMargin = new MarginContainer();
        purgeMargin.AddThemeConstantOverride("margin_left", 14);
        purgeMargin.AddThemeConstantOverride("margin_right", 14);
        purgeMargin.AddThemeConstantOverride("margin_top", 12);
        purgeMargin.AddThemeConstantOverride("margin_bottom", 12);
        purgePanel.AddChild(purgeMargin);

        var purgeInner = new VBoxContainer();
        purgeInner.AddThemeConstantOverride("separation", 10);
        purgeMargin.AddChild(purgeInner);
        return purgeInner;
    }
}
