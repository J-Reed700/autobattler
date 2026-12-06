using AstralBreach.Application.Ports;
using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI;
using AstralBreach.Client.Startup;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Leaderboard;

/// <summary>
/// Root of Diagnostics/Goldens/LeaderboardGolden.tscn: mounts a real <see cref="LeaderboardOverlay"/>,
/// exercises empty and populated leaderboards, filters, sorting, dossier inspection, all 4 tabs,
/// seed loading, and Escape/Close dismissal.
/// </summary>
public sealed partial class LeaderboardGoldenScene : Node
{
    private GoldenSceneHost _host = null!;

    public override void _Ready() => _host = new GoldenSceneHost(this, SetUp);

    public override void _Process(double delta) => _host.Advance(delta);

    private GoldenSceneRunner SetUp(GoldenRecording recording)
    {
        IContentCatalog catalog = GameContent.Load();
        var sentinel = new UnhandledInputSentinel { Name = "UnhandledInput" };
        sentinel.RecordInto(recording);
        AddChild(sentinel);

        var overlay = new LeaderboardOverlay(new ArtLibrary()) { Name = "LeaderboardOverlay" };
        ScreenPlacement.Place(this, overlay);
        Listen(overlay, new GoldenEvents(recording));

        var scenario = new LeaderboardScenario(overlay, new PointerSteps(new RoomPointer(GetViewport())), catalog);
        var dump = new NodeTreeDump();
        return new GoldenSceneRunner(recording, scenario.Play(), () => dump.Capture(this));
    }

    private static void Listen(LeaderboardOverlay overlay, GoldenEvents events)
    {
        overlay.CloseRequested += events.Of(nameof(LeaderboardOverlay.CloseRequested));
        overlay.ReplaySeedRequested += events.Of<CommanderDefId, BattleModeKind, ulong, int>(nameof(LeaderboardOverlay.ReplaySeedRequested));
        overlay.CloseRequested += () => overlay.Visible = false;
        overlay.ReplaySeedRequested += (_, _, _, _) => overlay.Visible = false;
    }
}
