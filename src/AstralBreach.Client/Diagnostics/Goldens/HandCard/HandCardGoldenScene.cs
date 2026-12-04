using AstralBreach.Application.Ports;
using AstralBreach.Client.Diagnostics.Goldens.Widgets;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Presentation.Glossary;
using AstralBreach.Client.Scenes.UI;
using AstralBreach.Client.Startup;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.HandCard;

/// <summary>
/// The root of Diagnostics/Goldens/HandCardGolden.tscn: one real <see cref="CardWidget"/> on its own, showing every
/// kind of hand card from seeded battles and a few synthesized ones, driven by synthesized mouse input and by its
/// owner's calls, recorded at fixed frames. See tools/client-goldens.sh.
/// </summary>
/// <remarks>
/// In the game a card only ever stands in a <see cref="CardHandView"/>, which moves and scales it. The card never moves
/// itself, so here it stands where the stage puts it.
/// </remarks>
public sealed partial class HandCardGoldenScene : Node, IGlossaryRequestHandler
{
    // Where a hand of one card puts that card in the game's 1440 x 900 window: the hand stands at (286, 657), 920 x 243,
    // in BattleScreen's command dock, and centres a lone card 22 px above its bottom edge.
    private static readonly Vector2 StagePosition = new(286.0f, 657.0f);
    private static readonly Vector2 StageSize = new(920.0f, 243.0f);
    private static readonly Vector2 CardPosition = new(384.0f, 9.0f);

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
        CardWidget card = AddCard(recording);
        var sentinel = new UnhandledInputSentinel { Name = "UnhandledInput" };
        sentinel.RecordInto(recording);
        AddChild(sentinel);
        var dump = new NodeTreeDump();
        var scenario = new HandCardScenario(card, new WidgetPointer(this), new HandCardKinds(catalog));
        return new GoldenSceneRunner(recording, scenario.Play(), () => dump.Capture(this));
    }

    private CardWidget AddCard(GoldenRecording recording)
    {
        // A plain stage that lets every event the card doesn't stop through, as the hand does.
        var stage = new Control { Name = "Stage", MouseFilter = Control.MouseFilterEnum.Ignore };
        AddChild(stage);
        stage.Position = StagePosition;
        stage.Size = StageSize;

        var events = new CardEvents(recording);
        var card = new CardWidget(new ArtLibrary()) { Name = "Card" };
        card.CardSelected += events.Of(nameof(CardWidget.CardSelected));
        card.CardHoverChanged += events.WithFlag(nameof(CardWidget.CardHoverChanged));
        stage.AddChild(card);
        card.Position = CardPosition;
        return card;
    }
}
