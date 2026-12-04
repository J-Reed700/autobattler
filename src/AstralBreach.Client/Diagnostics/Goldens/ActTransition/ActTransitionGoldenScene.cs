using AstralBreach.Application.Ports;
using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI;
using AstralBreach.Client.Startup;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.ActTransition;

/// <summary>
/// The root of Diagnostics/Goldens/ActTransitionGolden.tscn: a real <see cref="ActTransitionScreen"/>, placed and synced
/// as GameApp does, at the transition a seeded run reaches by beating the first act's boss, driven through synthesized
/// mouse and key input and recorded at fixed frames. See tools/client-goldens.sh.
/// </summary>
public sealed partial class ActTransitionGoldenScene : Node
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
        RoomEntrance transition = RoomEntrance.Walk(catalog, MapNodeType.Boss).AfterWinning();
        var screen = new ActTransitionScreen(new ArtLibrary()) { Name = "ActTransitionScreen" };
        var wardrobe = new RoomWardrobe(transition.Meta, catalog, screen.RefreshHeroCosmetics);
        var stage = new RoomStage(
            this, screen, transition, RunPhase.ActTransition, snapshot => screen.Refresh(snapshot, catalog, wardrobe.Cosmetics));
        Listen(screen, stage, wardrobe, new GoldenEvents(recording));
        var sentinel = new UnhandledInputSentinel { Name = "UnhandledInput" };
        sentinel.RecordInto(recording);
        AddChild(sentinel);
        var pointer = new PointerSteps(new RoomPointer(GetViewport()));
        var scenario = new ActTransitionScenario(screen, stage, new RoomSteps(stage), pointer, wardrobe, catalog);
        var dump = new NodeTreeDump();
        return new GoldenSceneRunner(recording, scenario.Play(), () => dump.Capture(this));
    }

    // Each event is written down, then answered as GameApp answers it: the claim or the advance, then the sync once the
    // run has taken it; an equip, then the screen redrawn with the profile's cosmetics.
    private static void Listen(ActTransitionScreen screen, RoomStage stage, RoomWardrobe wardrobe, GoldenEvents events)
    {
        screen.RelicSelected += events.Of<RelicDefId>(nameof(ActTransitionScreen.RelicSelected));
        screen.ProceedToNextActRequested += events.Of(nameof(ActTransitionScreen.ProceedToNextActRequested));
        screen.EquipCosmeticRequested +=
            events.Of<CommanderDefId, CosmeticSlot, CosmeticDefId?>(nameof(ActTransitionScreen.EquipCosmeticRequested));
        screen.RelicSelected += relic => stage.SyncWhenTaken(stage.Run.ClaimActTransitionRelic(relic));
        screen.ProceedToNextActRequested += () => stage.SyncWhenTaken(stage.Run.ProceedToNextAct());
        screen.EquipCosmeticRequested += wardrobe.Dress;
    }
}
