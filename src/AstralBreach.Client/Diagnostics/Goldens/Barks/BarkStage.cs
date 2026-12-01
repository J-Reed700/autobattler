using System.Reflection;
using AstralBreach.Client.Diagnostics.Goldens.Widgets;
using AstralBreach.Client.Scenes.UI;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Barks;

/// <summary>
/// The overlay's place in the game: GameApp lays the battle screen over its whole window before the screen joins the
/// tree, and the screen, once in the tree, adds the overlay among its layers. A stand-in takes the screen's place and
/// lets the pointer through, so the sentinel sees every event the overlay lets through.
/// </summary>
internal sealed class BarkStage
{
    /// <summary>The index of the commander's slot among the overlay's children; the boss's follows it.</summary>
    public const int CommanderSlot = 0;

    // Any fixed seed: it only has to be the same every run.
    private const int LineSeed = 20261201;

    private readonly Control _screen;

    public BarkStage(Node scene)
    {
        Control app = WidgetWindow.AddMain(scene);

        // As GameApp.AddScreen lays a screen out before it joins the tree.
        _screen = new Control { Name = "BattleScreen", MouseFilter = Control.MouseFilterEnum.Ignore };
        _screen.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        app.AddChild(_screen);

        // As BattleScreen adds it from its _Ready, in the tree.
        Overlay = NewOverlay();
        _screen.AddChild(Overlay);
    }

    /// <summary>The overlay on the screen.</summary>
    public CommanderBarkOverlay Overlay { get; private set; }

    /// <summary>The centre of the bark panel in the slot at <paramref name="slot"/>, in viewport coordinates.</summary>
    public Vector2 BarkCentre(int slot) => Overlay.GetChild<Control>(slot).GetChild<Control>(0).GetGlobalRect().GetCenter();

    /// <summary>
    /// Puts a fresh overlay in the old one's place, given <paramref name="beforeJoining"/>'s asks before it joins the
    /// screen, which no game path does: BattleScreen's overlay joins the tree when built.
    /// </summary>
    public void Replace(Action<CommanderBarkOverlay> beforeJoining)
    {
        _screen.RemoveChild(Overlay);
        Overlay.QueueFree();
        CommanderBarkOverlay fresh = NewOverlay();
        beforeJoining(fresh);
        _screen.AddChild(fresh);
        Overlay = fresh;
    }

    // The overlay picks each table's first line from its own generator, seeded from the clock. It offers no way in, so
    // the golden seeds the generator through reflection: a recording never depends on when it ran.
    private static CommanderBarkOverlay NewOverlay()
    {
        var overlay = new CommanderBarkOverlay();
        FieldInfo generator = typeof(CommanderBarkOverlay).GetField("_rng", BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("CommanderBarkOverlay no longer keeps the generator its line picks start from in _rng.");
        generator.SetValue(overlay, new Random(LineSeed));
        return overlay;
    }
}
