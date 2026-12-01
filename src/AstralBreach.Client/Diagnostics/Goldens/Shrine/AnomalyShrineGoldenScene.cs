using AstralBreach.Application.Ports;
using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI;
using AstralBreach.Client.Startup;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Shrine;

/// <summary>
/// The root of Diagnostics/Goldens/AnomalyShrineGolden.tscn: a real <see cref="AnomalyShrineView"/>, placed and synced
/// as GameApp does, at the anomaly shrine a seeded run walks to, driven through synthesized mouse and key input and
/// recorded at fixed frames. See tools/client-goldens.sh.
/// </summary>
public sealed partial class AnomalyShrineGoldenScene : Node
{
    private GoldenSceneHost _host = null!;

    public override void _Ready()
    {
        _host = new GoldenSceneHost(this, SetUp);
    }

    public override void _Process(double delta) => _host.Advance(delta);

    private GoldenSceneRunner SetUp(GoldenRecording recording)
    {
        IContentCatalog catalog = GameContent.Load();
        var view = new AnomalyShrineView(new ArtLibrary()) { Name = "AnomalyShrineView" };
        var stage = new RoomStage(
            this, view, RoomEntrance.Walk(catalog, MapNodeType.AnomalyShrine), RunPhase.AnomalyShrine, snapshot => view.Refresh(snapshot, catalog));
        Listen(view, stage, new GoldenEvents(recording));
        var sentinel = new UnhandledInputSentinel { Name = "UnhandledInput" };
        sentinel.RecordInto(recording);
        AddChild(sentinel);
        var pointer = new PointerSteps(new RoomPointer(GetViewport()));
        var scenario = new ShrineScenario(view, stage, new RoomSteps(stage), pointer, catalog);
        var dump = new NodeTreeDump();
        return new GoldenSceneRunner(recording, scenario.Play(), () => dump.Capture(this));
    }

    // Each choice is written down, then answered as GameApp answers it: the shrine resolves it, then the sync once the
    // run has taken it.
    private static void Listen(AnomalyShrineView view, RoomStage stage, GoldenEvents events)
    {
        view.ChoiceSelected += events.Of<int>(nameof(AnomalyShrineView.ChoiceSelected));
        view.ChoiceSelected += choice => stage.SyncWhenTaken(stage.Run.ResolveAnomalyChoice(choice));
    }
}
