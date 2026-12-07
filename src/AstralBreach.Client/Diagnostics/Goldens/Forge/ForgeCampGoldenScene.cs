using AstralBreach.Application.Ports;
using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI;
using AstralBreach.Client.Startup;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Forge;

/// <summary>
/// The root of Diagnostics/Goldens/ForgeCampGolden.tscn: a real <see cref="ForgeCampView"/>, placed and synced as
/// GameApp does, at the forge camp a seeded run walks to, driven through synthesized mouse and key input and recorded
/// at fixed frames. See tools/client-goldens.sh.
/// </summary>
public sealed partial class ForgeCampGoldenScene : Node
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
        var view = new ForgeCampView(new ArtLibrary()) { Name = "ForgeCampView" };
        var stage = new RoomStage(
            this, view, RoomEntrance.Walk(catalog, MapNodeType.ForgeCamp), RunPhase.ForgeCamp, snapshot => view.Refresh(snapshot, catalog));
        Listen(view, stage, new GoldenEvents(recording));
        var sentinel = new UnhandledInputSentinel { Name = "UnhandledInput" };
        sentinel.RecordInto(recording);
        AddChild(sentinel);
        var pointer = new PointerSteps(new RoomPointer(GetViewport()));
        var scenario = new ForgeScenario(view, stage, new RoomSteps(stage), pointer, catalog);
        var dump = new NodeTreeDump();
        return new GoldenSceneRunner(recording, scenario.Play(), () => dump.Capture(this));
    }

    // Each event is written down, then answered as GameApp answers it: the forge's operation, then the sync.
    private static void Listen(ForgeCampView view, RoomStage stage, GoldenEvents events)
    {
        view.RestRequested += events.Of(nameof(ForgeCampView.RestRequested));
        view.UpgradeCardRequested += events.Of<RunCardId>(nameof(ForgeCampView.UpgradeCardRequested));
        view.EnchantCardRequested += events.Of<RunCardId, EnchantmentDefId>(nameof(ForgeCampView.EnchantCardRequested));
        view.RestRequested += () =>
        {
            stage.Run.UseForgeRest();
            stage.Sync();
        };
        view.UpgradeCardRequested += runCardId =>
        {
            stage.Run.UseForgeUpgrade(runCardId);
            stage.Sync();
        };
        view.EnchantCardRequested += (runCardId, enchantmentId) =>
        {
            stage.Run.UseForgeEnchant(runCardId, enchantmentId);
            stage.Sync();
        };
        view.AscendCardRequested += (runCardId, payment) =>
        {
            stage.Run.UseForgeAscend(runCardId, payment);
            stage.Sync();
        };
    }
}
