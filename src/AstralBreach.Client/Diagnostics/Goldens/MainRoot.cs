using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens;

/// <summary>The golden harnesses' stand-in for Main.tscn's root, which the game's screens sit in.</summary>
internal static class MainRoot
{
    /// <summary>The size the game's window opens at, which Main.tscn's root fills.</summary>
    public static Vector2I WindowSize => new(
        ProjectSettings.GetSetting("display/window/size/viewport_width").AsInt32(),
        ProjectSettings.GetSetting("display/window/size/viewport_height").AsInt32());

    /// <summary>
    /// Opens <paramref name="scene"/>'s window at the size the game is laid out for, and adds the full-window Control
    /// that Main.tscn roots GameApp with, themed as GameApp's _Ready themes it. A headless run's window is whatever its
    /// display server makes, which would squeeze the layout.
    /// </summary>
    /// <returns>The full-window Control, which holds the golden's screen.</returns>
    public static Control Build(Node scene)
    {
        ArgumentNullException.ThrowIfNull(scene);
        scene.GetWindow().Size = WindowSize;
        var app = new Control
        {
            Name = "Main",
            GrowHorizontal = Control.GrowDirection.Both,
            GrowVertical = Control.GrowDirection.Both,
        };
        app.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        scene.AddChild(app);
        app.Theme = AstralUiKit.BuildGlobalTheme();
        return app;
    }
}
