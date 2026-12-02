using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Rooms;

/// <summary>
/// GameApp's part in a room golden. It stands in for Main.tscn's GameApp: the full-rect Control with the game's global
/// theme that every screen sits in, with the room's screen added as GameApp's AddScreen adds it. It holds the run the
/// room belongs to and syncs the screen as GameApp's SyncCurrentPhaseScreen does: hidden, then refreshed and shown
/// while the run is in the room.
/// </summary>
internal sealed class RoomStage
{
    private readonly Control _screen;
    private readonly RoomEntrance _entrance;
    private readonly RunPhase _phase;
    private readonly Action<RunSnapshot> _refresh;
    private RunSession? _run;

    /// <param name="scene">The golden scene, which the stand-in for GameApp is added to.</param>
    /// <param name="screen">The room's screen, added to the stand-in as GameApp adds it.</param>
    /// <param name="entrance">The way into the room, which every visit takes.</param>
    /// <param name="phase">The run phase that shows the screen.</param>
    /// <param name="refresh">The screen's refresh, as GameApp calls it with a snapshot.</param>
    public RoomStage(Node scene, Control screen, RoomEntrance entrance, RunPhase phase, Action<RunSnapshot> refresh)
    {
        ArgumentNullException.ThrowIfNull(scene);
        ArgumentNullException.ThrowIfNull(screen);
        ArgumentNullException.ThrowIfNull(entrance);
        ArgumentNullException.ThrowIfNull(refresh);
        _screen = screen;
        _entrance = entrance;
        _phase = phase;
        _refresh = refresh;

        // The game opens its window at the project's size, which GameApp fills; a headless run's window is whatever its
        // display server makes, so the stage opens it at the game's.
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

    /// <summary>The run of the room's latest visit.</summary>
    /// <exception cref="InvalidOperationException">No visit has entered the room yet.</exception>
    public RunSession Run => _run ?? throw new InvalidOperationException("The golden hasn't entered the room yet.");

    /// <summary>Enters the room afresh from the run's save on entering it, and syncs the screen as arriving there does.</summary>
    public void Enter()
    {
        _run = _entrance.Enter();
        Sync();
    }

    /// <summary>GameApp's sync: hides the screen, then refreshes and shows it while the run is still in the room.</summary>
    public void Sync()
    {
        _screen.Visible = false;
        RunSnapshot snapshot = Run.GetSnapshot();
        if (snapshot.Phase == _phase)
        {
            _refresh(snapshot);
            _screen.Visible = true;
        }
    }

    /// <summary>GameApp's answer to most of a room's operations: the sync, only once the run has taken the operation.</summary>
    public void SyncWhenTaken(RunOperationResult result)
    {
        if (result.Succeeded)
        {
            Sync();
        }
    }

    /// <summary>Shows a snapshot the golden made, the way the sync shows a real one.</summary>
    public void Show(RunSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        _screen.Visible = false;
        _refresh(snapshot);
        _screen.Visible = true;
    }
}
