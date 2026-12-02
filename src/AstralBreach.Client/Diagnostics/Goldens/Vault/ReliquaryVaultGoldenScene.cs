using AstralBreach.Application.Ports;
using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI;
using AstralBreach.Client.Startup;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Vault;

/// <summary>
/// The root of Diagnostics/Goldens/ReliquaryVaultGolden.tscn: a real <see cref="ReliquaryVaultView"/>, placed and synced
/// as GameApp does, at the reliquary vault a seeded run walks to, driven through synthesized mouse and key input and
/// recorded at fixed frames. See tools/client-goldens.sh.
/// </summary>
public sealed partial class ReliquaryVaultGoldenScene : Node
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
        var view = new ReliquaryVaultView(new ArtLibrary()) { Name = "ReliquaryVaultView" };
        var stage = new RoomStage(
            this, view, RoomEntrance.Walk(catalog, MapNodeType.TreasureVault), RunPhase.TreasureVault, snapshot => view.Refresh(snapshot, catalog));
        Listen(view, stage, new GoldenEvents(recording));
        var sentinel = new UnhandledInputSentinel { Name = "UnhandledInput" };
        sentinel.RecordInto(recording);
        AddChild(sentinel);
        var pointer = new PointerSteps(new RoomPointer(GetViewport()));
        var scenario = new VaultScenario(view, stage, new RoomSteps(stage), pointer);
        var dump = new NodeTreeDump();
        return new GoldenSceneRunner(recording, scenario.Play(), () => dump.Capture(this));
    }

    // Each event is written down, then answered as GameApp answers it: the vault's claim, then the sync once the run
    // has taken it.
    private static void Listen(ReliquaryVaultView view, RoomStage stage, GoldenEvents events)
    {
        view.ClaimItemRequested += events.Of(nameof(ReliquaryVaultView.ClaimItemRequested));
        view.ClaimRelicRequested += events.Of(nameof(ReliquaryVaultView.ClaimRelicRequested));
        view.ClaimSalvageCacheRequested += events.Of(nameof(ReliquaryVaultView.ClaimSalvageCacheRequested));
        view.ClaimItemRequested += () => stage.SyncWhenTaken(stage.Run.ClaimVaultItem());
        view.ClaimRelicRequested += () => stage.SyncWhenTaken(stage.Run.ClaimVaultRelic());
        view.ClaimSalvageCacheRequested += () => stage.SyncWhenTaken(stage.Run.ClaimVaultSalvageCache());
    }
}
