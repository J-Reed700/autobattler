using AstralBreach.Application.Ports;
using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI;
using AstralBreach.Client.Startup;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Market;

/// <summary>
/// The root of Diagnostics/Goldens/VoidMarketGolden.tscn: a real <see cref="VoidMarketView"/>, placed and synced as
/// GameApp does, at the Void Market a seeded run walks to, driven through synthesized mouse and key input and recorded
/// at fixed frames. See tools/client-goldens.sh.
/// </summary>
public sealed partial class VoidMarketGoldenScene : Node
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
        var view = new VoidMarketView(new ArtLibrary()) { Name = "VoidMarketView" };
        var stage = new RoomStage(
            this, view, RoomEntrance.Walk(catalog, MapNodeType.VoidMarket), RunPhase.VoidMarket, snapshot => view.Refresh(snapshot, catalog));
        Listen(view, stage, new GoldenEvents(recording));
        var sentinel = new UnhandledInputSentinel { Name = "UnhandledInput" };
        sentinel.RecordInto(recording);
        AddChild(sentinel);
        var pointer = new PointerSteps(new RoomPointer(GetViewport()));
        var scenario = new MarketScenario(view, stage, new RoomSteps(stage), pointer, catalog);
        var dump = new NodeTreeDump();
        return new GoldenSceneRunner(recording, scenario.Play(), () => dump.Capture(this));
    }

    // Each event is written down, then answered as GameApp answers it: the market's operation, then the sync once the
    // run has taken it; leaving syncs whatever the run says.
    private static void Listen(VoidMarketView view, RoomStage stage, GoldenEvents events)
    {
        view.BuyCardRequested += events.Of<int>(nameof(VoidMarketView.BuyCardRequested));
        view.BuyItemRequested += events.Of<int>(nameof(VoidMarketView.BuyItemRequested));
        view.BuyRelicRequested += events.Of<int>(nameof(VoidMarketView.BuyRelicRequested));
        view.RemoveCardRequested += events.Of<RunCardId>(nameof(VoidMarketView.RemoveCardRequested));
        view.RerollShopRequested += events.Of(nameof(VoidMarketView.RerollShopRequested));
        view.LeaveShopRequested += events.Of(nameof(VoidMarketView.LeaveShopRequested));
        view.BuyCardRequested += offerIndex => stage.SyncWhenTaken(stage.Run.BuyShopCard(offerIndex));
        view.BuyItemRequested += offerIndex => stage.SyncWhenTaken(stage.Run.BuyShopItem(offerIndex));
        view.BuyRelicRequested += offerIndex => stage.SyncWhenTaken(stage.Run.BuyShopRelic(offerIndex));
        view.RemoveCardRequested += runCardId => stage.SyncWhenTaken(stage.Run.RemoveShopCard(runCardId));
        view.RerollShopRequested += () => stage.SyncWhenTaken(stage.Run.RerollShop());
        view.LeaveShopRequested += () =>
        {
            stage.Run.LeaveShop();
            stage.Sync();
        };
    }
}
