using AstralBreach.Application.Ports;
using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI;
using AstralBreach.Client.Startup;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Title;

/// <summary>
/// The root of Diagnostics/Goldens/TitleGolden.tscn: a real <see cref="TitleScreen"/>, placed and shown as GameApp does,
/// for a first launch, for a profile that seeded runs filled with trophies and lost expeditions, and for made progress
/// no quick run reaches, driven through synthesized mouse and key input and recorded at fixed frames. See
/// tools/client-goldens.sh.
/// </summary>
public sealed partial class TitleGoldenScene : Node
{
    private GoldenSceneHost _host = null!;
    private IContentCatalog _catalog = null!;
    private TitleProfile _seasoned = null!;

    // The seasoned profile plays several fights, which allocate more than one frame may, so it is made before the first frame.
    public override void _Ready()
    {
        _catalog = GameContent.Load();
        _seasoned = CollectionFence.RunBeforeFirstFrame(() => TitleProfile.Seasoned(_catalog));
        _host = new GoldenSceneHost(this, SetUp);
    }

    public override void _Process(double delta) => _host.Advance(delta);

    private GoldenSceneRunner SetUp(GoldenRecording recording)
    {
        // Ahead of GameApp's stand-in in the tree: _UnhandledInput runs in reverse tree order, so the title sees each
        // event first and only what it leaves unhandled, such as Escape with nothing open, reaches the sentinel.
        var sentinel = new UnhandledInputSentinel { Name = "UnhandledInput" };
        sentinel.RecordInto(recording);
        AddChild(sentinel);
        var title = new TitleScreen(new ArtLibrary()) { Name = "TitleScreen" };
        var stage = new TitleStage(this, title, _catalog);
        Listen(title, stage, new GoldenEvents(recording));
        var scenario = new TitleScenario(
            title, stage, new PointerSteps(new RoomPointer(GetViewport())), new KeyboardSteps(GetViewport()), _catalog, _seasoned);
        var dump = new NodeTreeDump();
        return new GoldenSceneRunner(recording, scenario.Play(), () => dump.Capture(this));
    }

    // Each event is written down, then answered as GameApp answers it.
    private static void Listen(TitleScreen title, TitleStage stage, GoldenEvents events)
    {
        title.StartRunRequested +=
            events.Of<CommanderDefId, BattleModeKind, ulong, int>(nameof(TitleScreen.StartRunRequested));
        title.ContinueRunRequested += events.Of(nameof(TitleScreen.ContinueRunRequested));
        title.OpenLeaderboardRequested += events.Of(nameof(TitleScreen.OpenLeaderboardRequested));
        title.EquipCosmeticRequested +=
            events.Of<CommanderDefId, CosmeticSlot, CosmeticDefId?>(nameof(TitleScreen.EquipCosmeticRequested));
        title.StartRunRequested += stage.StartRun;
        title.ContinueRunRequested += stage.ContinueRun;
        title.EquipCosmeticRequested += stage.Dress;
    }
}
