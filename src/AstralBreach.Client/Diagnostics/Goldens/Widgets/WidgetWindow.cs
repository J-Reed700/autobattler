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
        Control app = MainRoot.Build(scene);
        app.MouseFilter = Control.MouseFilterEnum.Ignore;
        return app;
    }
}
