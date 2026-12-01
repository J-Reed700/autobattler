using AstralBreach.Application.Ports;
using AstralBreach.Client.Diagnostics.Goldens.Widgets;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Presentation.Glossary;
using AstralBreach.Client.Scenes.UI;
using AstralBreach.Client.Startup;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Hand;

/// <summary>
/// The root of Diagnostics/Goldens/HandGolden.tscn: a real <see cref="CardHandView"/> in a replica of BattleScreen's
/// command dock, dealt seeded hands and synthesized ones, driven by synthesized mouse input and by an owner answering
/// it as BattleScreen does, recorded at fixed frames. See tools/client-goldens.sh.
/// </summary>
public sealed partial class HandGoldenScene : Node, IGlossaryRequestHandler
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
        CardHandView hand = BuildHand(recording);
        PanelContainer dock = HandDock.Around(hand);
        AddChild(dock);
        dock.Position = HandDock.DockPosition;
        dock.Size = HandDock.DockSize;
        var sentinel = new UnhandledInputSentinel { Name = "UnhandledInput" };
        sentinel.RecordInto(recording);
        AddChild(sentinel);
        var stage = new HandStage(hand, dock, new HandOwner(hand), new WidgetPointer(this));
        return new GoldenSceneRunner(recording, new HandScenario(stage, catalog).Play(), new HandCapture(this, hand).Capture);
    }

    private static CardHandView BuildHand(GoldenRecording recording)
    {
        // Built the way BattleScreen builds it, and listened to through the same public events, before its owner.
        var hand = new CardHandView(new ArtLibrary())
        {
            Name = "Hand",
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
        };
        var events = new CardEvents(recording);
        hand.CardClicked += events.Of(nameof(CardHandView.CardClicked));
        hand.CardHovered += events.Of(nameof(CardHandView.CardHovered));
        return hand;
    }
}
