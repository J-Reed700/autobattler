using AstralBreach.Application.Ports;
using AstralBreach.Client.Diagnostics.Goldens.Widgets;
using AstralBreach.Client.Presentation.Glossary;
using AstralBreach.Client.Scenes.UI;
using AstralBreach.Client.Scenes.UI.Battle;
using AstralBreach.Client.Startup;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.CombatLog;

/// <summary>
/// The root of Diagnostics/Goldens/CombatLogGolden.tscn: a real <see cref="CombatLogPanel"/> in a replica of
/// BattleScreen's right dock, fed three seeded battles the way BattleScreen feeds it and batches of synthesized events
/// for what they never bring, driven by synthesized mouse input, recorded at fixed frames. See tools/client-goldens.sh.
/// </summary>
public sealed partial class CombatLogGoldenScene : Node, IGlossaryRequestHandler
{
    private GoldenSceneHost _host = null!;
    private GlossaryOpens? _glossary;

    public override void _Ready()
    {
        _host = new GoldenSceneHost(this, SetUp);
    }

    public override void _Process(double delta) => _host.Advance(delta);

    public void OpenGlossary(string keywordId) =>
        (_glossary ?? throw new InvalidOperationException("The scene is not set up yet.")).Write(keywordId);

    private GoldenSceneRunner SetUp(GoldenRecording recording)
    {
        IContentCatalog catalog = GameContent.Load();
        _glossary = new GlossaryOpens(recording);

        Control app = MainRoot.Build(this);

        // Built as BattleScreen builds its log, with a name and a minimum size of its own so it holds its place in the dock
        // beside the inspector's stand-in.
        var log = new CombatLogPanel
        {
            Name = "Log",
            CustomMinimumSize = new Vector2(304.0f, 170.0f),
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            SizeFlagsStretchRatio = 1.0f,
        };
        VBoxContainer dock = CombatLogDock.Around(log);
        app.AddChild(dock);
        Rect2 place = BattleLayout.RightDock(MainRoot.WindowSize);
        dock.Position = place.Position;
        dock.Size = place.Size;
        var sentinel = new UnhandledInputSentinel { Name = "UnhandledInput" };
        sentinel.RecordInto(recording);
        AddChild(sentinel);
        var stage = new CombatLogStage(log, dock, new WidgetPointer(this), catalog);
        return new GoldenSceneRunner(recording, new CombatLogScenario(stage).Play(), new CombatLogCapture(this, stage).Capture);
    }
}
