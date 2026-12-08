using AstralBreach.Application.Ports;
using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Client.Diagnostics.Goldens.Trophies;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI;
using AstralBreach.Client.Startup;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Deck;

/// <summary>
/// The root of Diagnostics/Goldens/DeckViewerGolden.tscn: a real <see cref="DeckViewerOverlay"/>, placed and answered as
/// GameApp does, on a seeded run that has beaten three elites and upgraded a card at a forge, driven through synthesized
/// mouse and key input and recorded at fixed frames. See tools/client-goldens.sh.
/// </summary>
public sealed partial class DeckViewerGoldenScene : Node
{
    private GoldenSceneHost _host = null!;
    private IContentCatalog _catalog = null!;
    private TrophyWalk _walk = null!;

    // The walk plays several fights, which allocate more than one frame may, so it is taken before the first frame.
    public override void _Ready()
    {
        _catalog = GameContent.Load();
        _walk = CollectionFence.RunBeforeFirstFrame(() => TrophyWalk.Take(_catalog));
        _host = new GoldenSceneHost(this, SetUp);
    }

    public override void _Process(double delta) => _host.Advance(delta);

    private GoldenSceneRunner SetUp(GoldenRecording recording)
    {
        ForgeStop.UpgradeFirstCard(_walk.Run, _walk.Meta);

        // Godot offers unhandled input to the tree's last node first, and the drawer marks the Escape it closes on as
        // handled: the sentinel goes before GameApp's stand-in, so it hears only what the drawer leaves unhandled.
        var sentinel = new UnhandledInputSentinel { Name = "UnhandledInput" };
        sentinel.RecordInto(recording);
        AddChild(sentinel);
        var drawer = new DeckViewerOverlay(new ArtLibrary()) { Name = "DeckViewerOverlay", ZIndex = 200 };
        var stage = new DeckStage(this, drawer, _walk.Run, _walk.Meta, _catalog);
        Listen(drawer, stage, new GoldenEvents(recording));
        var scenario = new DeckScenario(drawer, stage, new PointerSteps(new RoomPointer(GetViewport())), _catalog);
        var dump = new NodeTreeDump();
        return new GoldenSceneRunner(recording, scenario.Play(), () => dump.Capture(this));
    }

    // Each event is written down, then answered as GameApp answers it.
    private static void Listen(DeckViewerOverlay drawer, DeckStage stage, GoldenEvents events)
    {
        drawer.CloseRequested += events.Of(nameof(DeckViewerOverlay.CloseRequested));
        drawer.EquipItemOnCardRequested += events.Of<RunCardId, ItemDefId>(nameof(DeckViewerOverlay.EquipItemOnCardRequested));
        drawer.UnequipItemFromCardRequested += events.Of<RunCardId, ItemDefId>(nameof(DeckViewerOverlay.UnequipItemFromCardRequested));
        drawer.EquipItemOnCommanderRequested += events.Of<ItemDefId>(nameof(DeckViewerOverlay.EquipItemOnCommanderRequested));
        drawer.UnequipItemFromCommanderRequested += events.Of<ItemDefId>(nameof(DeckViewerOverlay.UnequipItemFromCommanderRequested));
        drawer.EquipCosmeticRequested +=
            events.Of<CommanderDefId, CosmeticSlot, CosmeticDefId?>(nameof(DeckViewerOverlay.EquipCosmeticRequested));
        drawer.CloseRequested += stage.Close;
        drawer.EquipItemOnCardRequested += (runCardId, itemId) => stage.RedrawWhenTaken(stage.Run.EquipItemOnCard(runCardId, itemId));
        drawer.UnequipItemFromCardRequested +=
            (runCardId, itemId) => stage.RedrawWhenTaken(stage.Run.UnequipItemFromCard(runCardId, itemId));
        drawer.EquipItemOnCommanderRequested += itemId => stage.RedrawWhenTaken(stage.Run.EquipItemOnCommander(itemId));
        drawer.UnequipItemFromCommanderRequested += itemId => stage.RedrawWhenTaken(stage.Run.UnequipItemFromCommander(itemId));
        drawer.EquipCosmeticRequested += stage.Dress;
    }
}
