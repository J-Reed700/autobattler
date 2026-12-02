using AstralBreach.Application.Ports;
using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Client.Diagnostics.Goldens.Widgets;
using AstralBreach.Client.Scenes.UI;
using AstralBreach.Client.Startup;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Inspector;

/// <summary>
/// The root of Diagnostics/Goldens/UnitInspectorGolden.tscn: a real <see cref="UnitInspectorPanel"/> in a replica of
/// BattleScreen's right dock, shown the units of seeded battles at every tier, of every kind and in every condition,
/// every kind of hand card, and the few states no seeded battle reaches, driven by synthesized mouse input and by its
/// owner's calls, recorded at fixed frames. See tools/client-goldens.sh.
/// </summary>
public sealed partial class UnitInspectorGoldenScene : Node
{
    private GoldenSceneHost _host = null!;
    private GlossaryOpens? _glossary;

    public override void _Ready()
    {
        _host = new GoldenSceneHost(this, SetUp);
    }

    public override void _Process(double delta) => _host.Advance(delta);

    public override void _ExitTree() => _glossary?.Dispose();

    private GoldenSceneRunner SetUp(GoldenRecording recording)
    {
        IContentCatalog catalog = GameContent.Load();
        _glossary = new GlossaryOpens(recording);
        var dock = new InspectorDock(this, catalog);
        var sentinel = new UnhandledInputSentinel { Name = "UnhandledInput" };
        sentinel.RecordInto(recording);
        AddChild(sentinel);
        var dump = new NodeTreeDump();
        var clicks = new InspectorClicks(dock, new RoomPointer(GetViewport()), new WidgetPointer(this));
        var scenario = new InspectorScenario(dock, clicks, catalog);
        return new GoldenSceneRunner(recording, scenario.Play(), () => dump.Capture(this));
    }
}
