using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Inspector;

/// <summary>
/// The dossier's frame: a top strip in the accent of what it shows, over a scrolling column that holds what it shows.
/// </summary>
internal sealed class DossierFrame
{
    private readonly PanelContainer _panel;
    private readonly ColorRect _topStrip;

    /// <summary>Builds the frame inside <paramref name="panel"/>, which it restyles each time it shows something new.</summary>
    public DossierFrame(PanelContainer panel)
    {
        _panel = panel;
        var outerVBox = new VBoxContainer
        {
            MouseFilter = Control.MouseFilterEnum.Pass,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        outerVBox.AddThemeConstantOverride("separation", 0);
        panel.AddChild(outerVBox);

        _topStrip = AstralUiKit.CreateAccentStrip(AstralPalette.HairlineStrong, thickness: 2.0f);
        outerVBox.AddChild(_topStrip);

        MarginContainer margin = Margin();
        outerVBox.AddChild(margin);

        var scroll = new ScrollContainer
        {
            MouseFilter = Control.MouseFilterEnum.Pass,
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        margin.AddChild(scroll);

        Content = new VBoxContainer
        {
            MouseFilter = Control.MouseFilterEnum.Pass,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        Content.AddThemeConstantOverride("separation", 7);
        scroll.AddChild(Content);
    }

    /// <summary>The column that holds what the dossier shows.</summary>
    public VBoxContainer Content { get; }

    /// <summary>Empties the column, and tints the top strip with <paramref name="accent"/>.</summary>
    public void Reset(Color accent)
    {
        NodeChildren.Clear(Content);
        StyleBoxFlat style = AstralUiKit.MakeTacticalPanel(
            DossierPalette.Backdrop,
            AstralPalette.Hairline,
            cornerRadius: 3,
            borderWidth: 1,
            shadowSize: 10);
        style.ContentMarginLeft = 1.0f;
        style.ContentMarginRight = 1.0f;
        style.ContentMarginTop = 1.0f;
        style.ContentMarginBottom = 1.0f;
        _panel.AddThemeStyleboxOverride("panel", style);
        _topStrip.Color = accent;
    }

    private static MarginContainer Margin()
    {
        var margin = new MarginContainer
        {
            MouseFilter = Control.MouseFilterEnum.Pass,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        margin.AddThemeConstantOverride("margin_left", 12);
        margin.AddThemeConstantOverride("margin_right", 12);
        margin.AddThemeConstantOverride("margin_top", 10);
        margin.AddThemeConstantOverride("margin_bottom", 10);
        return margin;
    }
}
