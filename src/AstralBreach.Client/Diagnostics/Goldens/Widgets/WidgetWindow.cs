using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Widgets;

/// <summary>GameApp's place for a widget golden: the game's window, and the themed Control that fills it.</summary>
internal static class WidgetWindow
{
    /// <summary>
    /// Sizes <paramref name="scene"/>'s window as the game opens its own, at the project's size, and adds the Control
    /// that fills it, as Main.tscn roots GameApp and its _Ready themes it. GameApp stops the pointer; this one lets it
    /// through, so the sentinel sees every event the widget lets through.
    /// </summary>
    /// <returns>The full-window Control, to hold the widget's screen.</returns>
    public static Control AddMain(Node scene)
    {
        ArgumentNullException.ThrowIfNull(scene);
        scene.GetWindow().Size = new Vector2I(
            ProjectSettings.GetSetting("display/window/size/viewport_width").AsInt32(),
            ProjectSettings.GetSetting("display/window/size/viewport_height").AsInt32());
        var app = new Control
        {
            Name = "Main",
            MouseFilter = Control.MouseFilterEnum.Ignore,
            GrowHorizontal = Control.GrowDirection.Both,
            GrowVertical = Control.GrowDirection.Both,
        };
        app.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        scene.AddChild(app);
        app.Theme = AstralUiKit.BuildGlobalTheme();
        return app;
    }
}
