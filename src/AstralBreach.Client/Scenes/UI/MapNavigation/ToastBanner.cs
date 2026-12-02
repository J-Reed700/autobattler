using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>The toast over the top of the chart: the run's last event, edged in brass, with a ✕ that dismisses it.</summary>
internal sealed class ToastBanner
{
    private readonly PanelContainer _banner;
    private readonly Label _text;

    /// <summary>Builds the toast, hidden, over <paramref name="area"/>, its ✕ calling <paramref name="dismiss"/>.</summary>
    public ToastBanner(Control area, Action dismiss)
    {
        ArgumentNullException.ThrowIfNull(area);
        ArgumentNullException.ThrowIfNull(dismiss);
        var topCenter = new MarginContainer { Visible = true, MouseFilter = Control.MouseFilterEnum.Ignore };
        topCenter.SetAnchorsPreset(Control.LayoutPreset.TopWide);
        topCenter.AddThemeConstantOverride("margin_left", 160);
        topCenter.AddThemeConstantOverride("margin_right", 160);
        topCenter.AddThemeConstantOverride("margin_top", 56);
        area.AddChild(topCenter);

        _banner = new PanelContainer
        {
            Visible = false,
            SizeFlagsHorizontal = Control.SizeFlags.ShrinkCenter,
            MouseFilter = Control.MouseFilterEnum.Stop
        };
        _banner.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(AstralPalette.SurfaceBase, AstralPalette.HairlineStrong, cornerRadius: 3, borderWidth: 1, shadowSize: 12));
        topCenter.AddChild(_banner);

        HBoxContainer row = AddRow(_banner);
        _text = AddMessage(row);
        Button dismissButton = AstralUiKit.CreateGhostButton("✕", 26f, 11);
        dismissButton.CustomMinimumSize = new Vector2(28f, 26f);
        dismissButton.Pressed += dismiss;
        row.AddChild(dismissButton);
    }

    /// <summary>Shows <paramref name="text"/>; with null, hides the toast, keeping the text it last showed.</summary>
    public void Show(string? text)
    {
        if (text is null)
        {
            _banner.Visible = false;
            return;
        }

        _text.Text = text;
        _banner.Visible = true;
    }

    /// <summary>Hides the toast.</summary>
    public void Hide() => _banner.Visible = false;

    // The brass strip over the padded row the message fills.
    private static HBoxContainer AddRow(PanelContainer banner)
    {
        var stack = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        stack.AddThemeConstantOverride("separation", 0);
        banner.AddChild(stack);
        stack.AddChild(AstralUiKit.CreateAccentStrip(AstralPalette.AccentBrass, 2f));

        var margin = new MarginContainer();
        margin.AddThemeConstantOverride("margin_left", 14);
        margin.AddThemeConstantOverride("margin_right", 10);
        margin.AddThemeConstantOverride("margin_top", 7);
        margin.AddThemeConstantOverride("margin_bottom", 7);
        stack.AddChild(margin);

        var row = new HBoxContainer();
        row.AddThemeConstantOverride("separation", 10);
        margin.AddChild(row);
        return row;
    }

    // The ◈ mark, then the label the event's summary wraps in.
    private static Label AddMessage(HBoxContainer row)
    {
        var star = new Label { Text = "◈", VerticalAlignment = VerticalAlignment.Center, MouseFilter = Control.MouseFilterEnum.Ignore };
        AstralUiKit.StyleMonoLabel(star, 12, AstralPalette.AccentBrass, bold: true);
        row.AddChild(star);

        var text = new Label
        {
            Text = string.Empty,
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
            CustomMinimumSize = new Vector2(220f, 0f)
        };
        AstralUiKit.StyleBodyLabel(text, 13, AstralPalette.TextPrimary, semiBold: true);
        row.AddChild(text);
        return text;
    }
}
