using AstralBreach.Application.Ports;
using AstralBreach.Client.Diagnostics.Goldens.Drawing;
using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI;
using AstralBreach.Client.Startup;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.StarChart;

/// <summary>
/// The root of Diagnostics/Goldens/ActMapGolden.tscn: a real <see cref="ActMapScreen"/>, placed, synced and answered as
/// GameApp does, over a seeded run walked from its first map to its third act's, driven through synthesized mouse
/// input that enters as a real device's and recorded at fixed frames, with every draw of the chart's self-drawn layers.
/// See tools/client-goldens.sh.
/// </summary>
public sealed partial class ActMapGoldenScene : Node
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

        // Godot offers unhandled input to the tree's last node first: the sentinel goes before GameApp's stand-in, so it
        // hears only what the map leaves unhandled.
        var sentinel = new UnhandledInputSentinel { Name = "UnhandledInput" };
        sentinel.RecordInto(recording);
        AddChild(sentinel);
        // The chart's self-drawn layers draw through recorders from the moment they join the tree, before their first draw.
        var drawings = new CanvasDrawings();
        GetTree().NodeAdded += node => RecordDraws(node, drawings);
        var screen = new ActMapScreen(new ArtLibrary()) { Name = "ActMapScreen" };
        var stage = new ActMapStage(this, screen, catalog);
        Listen(screen, stage, new GoldenEvents(recording));

        // The sketch layer asks the engine where the mouse is, so the pointer's input enters as a real device's does.
        var steps = new PointerSteps(RoomPointer.ThroughDevice(GetViewport()));
        var chart = new ChartControls(screen);
        IEnumerable<GoldenCue> scenario =
            new ActMapTour(stage, steps, chart).Play().Concat(new ActMapJourney(screen, stage, steps, chart, catalog).Play());
        var dump = new NodeTreeDump();
        return new GoldenSceneRunner(recording, scenario, () => dump.Capture(this).Append(drawings.Blocks()));
    }

    // The three Controls of the chart that draw themselves; every other node of the map is drawn by the engine.
    private static void RecordDraws(Node node, CanvasDrawings drawings)
    {
        switch (node)
        {
            case StarChartFolioSurface folio:
                folio.DrawOn(drawings.Record(folio));
                break;
            case StarChartLanesCanvas lanes:
                lanes.DrawOn(drawings.Record(lanes));
                break;
            case StarChartSketchCanvas sketch:
                sketch.DrawOn(drawings.Record(sketch));
                break;
        }
    }

    // Each event is written down, then answered as GameApp answers it. GameApp answers the deck button by opening the
    // deck viewer over the map, which has a golden of its own, so here it is only written down.
    private static void Listen(ActMapScreen screen, ActMapStage stage, GoldenEvents events)
    {
        screen.NodeSelected += events.Of<MapNodeId>(nameof(ActMapScreen.NodeSelected));
        screen.ViewDeckRequested += events.Of(nameof(ActMapScreen.ViewDeckRequested));
        screen.ToggleModeRequested += events.Of(nameof(ActMapScreen.ToggleModeRequested));
        screen.SaveAndReturnToTitleRequested += events.Of(nameof(ActMapScreen.SaveAndReturnToTitleRequested));
        screen.NodeSelected += stage.Select;
        screen.ToggleModeRequested += stage.ToggleMode;
        screen.SaveAndReturnToTitleRequested += stage.SaveAndReturnToTitle;
    }
}
