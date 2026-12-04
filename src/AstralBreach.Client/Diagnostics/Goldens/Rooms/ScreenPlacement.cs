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
        ArgumentNullException.ThrowIfNull(screen);
        Control app = MainRoot.Build(scene);

        // As GameApp's AddScreen adds a screen.
        screen.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        screen.Visible = false;
        app.AddChild(screen);
    }
}
