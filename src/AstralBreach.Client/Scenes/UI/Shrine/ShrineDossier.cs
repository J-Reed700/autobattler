using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Shrine;

/// <summary>The shrine's dossier: a scrolling, centered panel under the shrine's accent strip.</summary>
internal static class ShrineDossier
{
    /// <summary>Adds the dossier to <paramref name="shrine"/> and returns the column its contents stack in.</summary>
    public static VBoxContainer Create(Control shrine)
    {
        ArgumentNullException.ThrowIfNull(shrine);
        return AddPanel(AddCenter(shrine));
    }

    // The scroll the dossier sits in, padded, and the container that centers it.
    private static CenterContainer AddCenter(Control shrine)
    {
        var scroll = new ScrollContainer
        {
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            VerticalScrollMode = ScrollContainer.ScrollMode.Auto
        };
        scroll.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        shrine.AddChild(scroll);

        var centerMargin = new MarginContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        centerMargin.AddThemeConstantOverride("margin_left", 60);
        centerMargin.AddThemeConstantOverride("margin_right", 60);
        centerMargin.AddThemeConstantOverride("margin_top", 40);
        centerMargin.AddThemeConstantOverride("margin_bottom", 40);
        scroll.AddChild(centerMargin);

        var center = new CenterContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        centerMargin.AddChild(center);
        return center;
    }

    private static VBoxContainer AddPanel(CenterContainer center)
    {
        var shrinePanel = new PanelContainer
        {
            CustomMinimumSize = new Vector2(820f, 0f)
        };
        shrinePanel.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(AnomalyShrinePalette.PanelFill, AstralPalette.HairlineStrong, 3, 1, 18));
        center.AddChild(shrinePanel);

        var shellCol = new VBoxContainer();
        shellCol.AddThemeConstantOverride("separation", 0);
        shrinePanel.AddChild(shellCol);

        // 2px top muted amethyst/brass strip
        shellCol.AddChild(AstralUiKit.CreateAccentStrip(AnomalyShrinePalette.Accent, 2f));

        var innerMargin = new MarginContainer();
        innerMargin.AddThemeConstantOverride("margin_left", 32);
        innerMargin.AddThemeConstantOverride("margin_right", 32);
        innerMargin.AddThemeConstantOverride("margin_top", 24);
        innerMargin.AddThemeConstantOverride("margin_bottom", 28);
        shellCol.AddChild(innerMargin);

        var rootCol = new VBoxContainer();
        rootCol.AddThemeConstantOverride("separation", 16);
        innerMargin.AddChild(rootCol);
        return rootCol;
    }
}
