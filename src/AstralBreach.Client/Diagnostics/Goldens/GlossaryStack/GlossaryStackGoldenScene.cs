using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Client.Presentation.Glossary;
using AstralBreach.Client.Scenes.UI;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.GlossaryStack;

/// <summary>
/// The root of Diagnostics/Goldens/GlossaryStackGolden.tscn: the real <see cref="GlossaryStackOverlay"/>, asked to open
/// every keyword in the glossary and to stack, pop and close, recorded at fixed frames. The scene root answers the
/// glossary requests by opening them on the overlay, as GameApp does. See tools/client-goldens.sh.
/// </summary>
public sealed partial class GlossaryStackGoldenScene : Node, IGlossaryRequestHandler
{
    private GoldenSceneHost _host = null!;
    private GlossaryStackOverlay? _overlay;

    public override void _Ready()
    {
        _host = new GoldenSceneHost(this, SetUp);
    }

    public override void _Process(double delta) => _host.Advance(delta);

    /// <inheritdoc />
    public void OpenGlossary(string keywordId) =>
        (_overlay ?? throw new InvalidOperationException("The golden has no overlay yet.")).Open(keywordId);

    private GoldenSceneRunner SetUp(GoldenRecording recording)
    {
        // A headless run's window is whatever its display server makes, so the golden opens it at the game's size, where
        // the cards and their chips lie within it for the pointer to reach.
        GetWindow().Size = new Vector2I(
            ProjectSettings.GetSetting("display/window/size/viewport_width").AsInt32(),
            ProjectSettings.GetSetting("display/window/size/viewport_height").AsInt32());
        // As GameApp holds its overlays: in a full-window control, which the overlay fills.
        var app = new Control { Name = "Main" };
        app.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        AddChild(app);
        var overlay = new GlossaryStackOverlay { Name = "GlossaryStack" };
        overlay.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        _overlay = overlay;
        app.AddChild(overlay);
        var text = new GlossaryRichText { Name = "Text", Position = new Vector2(24.0f, 24.0f), Size = new Vector2(360.0f, 120.0f) };
        AddChild(text);
        var sentinel = new UnhandledInputSentinel { Name = "UnhandledInput" };
        sentinel.RecordInto(recording);
        AddChild(sentinel);
        var dump = new NodeTreeDump();
        var scenario = new GlossaryStackScenario(overlay, text, new RoomPointer(GetViewport()));
        return new GoldenSceneRunner(recording, scenario.Play(), () => dump.Capture(this));
    }
}
