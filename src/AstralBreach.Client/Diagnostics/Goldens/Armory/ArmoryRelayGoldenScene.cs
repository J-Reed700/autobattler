using AstralBreach.Application.Ports;
using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI;
using AstralBreach.Client.Startup;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Armory;

/// <summary>
/// The root of Diagnostics/Goldens/ArmoryRelayGolden.tscn: a real <see cref="ArmoryRelayView"/>, placed and synced as
/// GameApp does, at the armory relay a seeded run walks to, driven through synthesized mouse and key input and recorded
/// at fixed frames. See tools/client-goldens.sh.
/// </summary>
public sealed partial class ArmoryRelayGoldenScene : Node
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
        var view = new ArmoryRelayView(new ArtLibrary()) { Name = "ArmoryRelayView" };
        var stage = new RoomStage(
            this, view, RoomEntrance.Walk(catalog, MapNodeType.ArmoryRelay), RunPhase.ArmoryRelay, snapshot => view.Refresh(snapshot, catalog));
        Listen(view, stage, new GoldenEvents(recording));
        var sentinel = new UnhandledInputSentinel { Name = "UnhandledInput" };
        sentinel.RecordInto(recording);
        AddChild(sentinel);
        var pointer = new PointerSteps(new RoomPointer(GetViewport()));
        var scenario = new ArmoryScenario(view, stage, new RoomSteps(stage), pointer, catalog);
        var dump = new NodeTreeDump();
        return new GoldenSceneRunner(recording, scenario.Play(), () => dump.Capture(this));
    }

    // Each event is written down, then answered as GameApp answers it: the armory's operation, then the sync once the
    // run has taken it; leaving syncs whatever the run says.
    private static void Listen(ArmoryRelayView view, RoomStage stage, GoldenEvents events)
    {
        view.ClaimGearRequested += events.Of<ItemDefId>(nameof(ArmoryRelayView.ClaimGearRequested));
        view.ClaimCardRequested += events.Of<CardDefId>(nameof(ArmoryRelayView.ClaimCardRequested));
        view.ReplicateDeckCardRequested += events.Of<RunCardId>(nameof(ArmoryRelayView.ReplicateDeckCardRequested));
        view.LeaveRequested += events.Of(nameof(ArmoryRelayView.LeaveRequested));
        view.ClaimGearRequested += itemId => stage.SyncWhenTaken(stage.Run.ClaimArmoryGear(itemId));
        view.ClaimCardRequested += cardId => stage.SyncWhenTaken(stage.Run.ClaimArmoryCard(cardId));
        view.ReplicateDeckCardRequested += runCardId => stage.SyncWhenTaken(stage.Run.ReplicateDeckCardAtArmory(runCardId));
        view.LeaveRequested += () =>
        {
            stage.Run.LeaveArmoryRelay();
            stage.Sync();
        };
    }
}
