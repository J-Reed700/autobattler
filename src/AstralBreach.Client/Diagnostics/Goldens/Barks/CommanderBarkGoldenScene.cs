using AstralBreach.Application.Ports;
using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Client.Scenes.UI;
using AstralBreach.Client.Startup;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Barks;

/// <summary>
/// The root of Diagnostics/Goldens/CommanderBarkGolden.tscn: a real <see cref="CommanderBarkOverlay"/> on a stand-in
/// for the battle screen that hosts it, asked for every bark of every commander and every boss's taunt the way
/// BattleScreen asks, its line picks seeded, and watched frame by frame as a bark slides in, holds, fades and hides.
/// See tools/client-goldens.sh.
/// </summary>
public sealed partial class CommanderBarkGoldenScene : Node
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
        var stage = new BarkStage(this);
        var sentinel = new UnhandledInputSentinel { Name = "UnhandledInput" };
        sentinel.RecordInto(recording);
        AddChild(sentinel);
        var dump = new NodeTreeDump();
        var scenario = new BarkScenario(stage, new BarkWatch(recording), new RoomPointer(GetViewport()), catalog);
        return new GoldenSceneRunner(recording, scenario.Play(), () => dump.Capture(this));
    }
}
