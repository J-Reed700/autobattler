using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Rooms;

/// <summary>
/// Places a golden's screen as the game places it. It stands in for Main.tscn's GameApp: the full-rect Control with the
/// game's global theme that every screen sits in, with the screen added as GameApp's AddScreen adds it.
/// </summary>
internal static class ScreenPlacement
{
    /// <summary>Opens the window at the game's size and adds <paramref name="screen"/>, hidden, to a stand-in for GameApp.</summary>
    /// <param name="scene">The golden scene, which the stand-in for GameApp is added to.</param>
    /// <param name="screen">The golden's screen, added to the stand-in as GameApp adds it.</param>
    public static void Place(Node scene, Control screen)
    {
        ArgumentNullException.ThrowIfNull(scene);
        ArgumentNullException.ThrowIfNull(screen);

        // The game opens its window at the project's size, which GameApp fills; a headless run's window is whatever its
        // display server makes, so the golden opens it at the game's.
        scene.GetWindow().Size = new Vector2I(
            ProjectSettings.GetSetting("display/window/size/viewport_width").AsInt32(),
            ProjectSettings.GetSetting("display/window/size/viewport_height").AsInt32());

        // As Main.tscn roots GameApp and its _Ready themes it.
        var app = new Control { Name = "Main", GrowHorizontal = Control.GrowDirection.Both, GrowVertical = Control.GrowDirection.Both };
        app.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        scene.AddChild(app);
        app.Theme = AstralUiKit.BuildGlobalTheme();

        // As GameApp's AddScreen adds a screen.
        screen.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        screen.Visible = false;
        app.AddChild(screen);
    }
}
