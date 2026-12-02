using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Battle;

/// <summary>
/// A battle screen placed and served as GameApp places and serves it: under a full-window Control with the game's
/// theme, beside the sound manager added before it, hidden until a battle or its reward is bound, and answered as
/// GameApp answers it. Its run is a seeded run started through the Application API, with its saves kept in memory
/// and a fresh player profile.
/// </summary>
internal sealed class BattleStage
{
    // A display that can play, so the sound manager starts the recorder; on the headless display it stays silent.
    private const string StandInDisplay = "battle-golden";

    private const int BarkSeedValue = 1;

    private readonly MetaProgression _meta;
    private readonly SfxManager _sfx;
    private readonly GoldenRecording _recording;

    private BattleStage(ArtLibrary art, BattleGoldenScene scene, GoldenRecording recording, BattleBoardOverlay overlay, IContentCatalog catalog, RunSession run)
    {
        _recording = recording;
        Catalog = catalog;
        Run = run;
        _meta = MetaProgression.Unsaved(catalog);
        // The headless window is square, which would squeeze the board's camera and push the spoils past the top: the
        // window takes the size the game is laid out for.
        scene.GetWindow().Size = new Vector2I(
            ProjectSettings.GetSetting("display/window/size/viewport_width").AsInt32(),
            ProjectSettings.GetSetting("display/window/size/viewport_height").AsInt32());

        var events = new GoldenEvents(recording);
        scene.RecordGlossaryRequestsWith(events.Of<string>("GlossaryRequested"));

        // Main.tscn's root, which GameApp runs on: anchored to the whole window before it joins the tree.
        var app = new Control
        {
            Name = "Main",
            GrowHorizontal = Control.GrowDirection.Both,
            GrowVertical = Control.GrowDirection.Both,
        };
        app.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        scene.AddChild(app);
        app.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        app.Theme = AstralUiKit.BuildGlobalTheme();
        _sfx = new SfxManager(() => StandInDisplay, _ => new RecordedSfx(recording)) { Name = "SfxManager" };
        app.AddChild(_sfx);
        Screen = new BattleScreen(art) { Name = "BattleScreen", NewBoard = overlay.NewBoard };
        Screen.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        Screen.Visible = false;
        app.AddChild(Screen);
        BarkSeed.Plant(Screen, BarkSeedValue);
        Listen(events);
        Input = new BattleInput(Screen);
    }

    public IContentCatalog Catalog { get; }

    public RunSession Run { get; }

    public BattleScreen Screen { get; }

    public BattleInput Input { get; }

    public BattleSession Battle => Run.ActiveBattle ?? throw new InvalidOperationException("The run has no battle in play.");

    public BattleSnapshot Snapshot => Battle.GetSnapshot();

    /// <summary>A stage for a new run started from <paramref name="request"/>, standing on its star chart.</summary>
    public static BattleStage StartRun(ArtLibrary art, BattleGoldenScene scene, GoldenRecording recording, BattleBoardOverlay overlay, IContentCatalog catalog, NewRunRequest request)
    {
        RunSession run = RunSession.StartNewRun(request, catalog, new BattleFactory(catalog), new KeptRunSave());
        return new BattleStage(art, scene, recording, overlay, catalog, run);
    }

    /// <summary>The player picks <paramref name="node"/> on the star chart, and GameApp shows the battle it opens.</summary>
    /// <exception cref="InvalidOperationException">The run refused the node.</exception>
    public void Enter(int node)
    {
        Select(node);
        Open();
    }

    /// <summary>Enters the map node with the screen left as it is, for a room the scene doesn't show.</summary>
    /// <exception cref="InvalidOperationException">The run refused the node.</exception>
    public void Select(int node)
    {
        RoomRequire.Succeeded(Run.SelectMapNode(new MapNodeId(node)), $"map node {node}");
    }

    /// <summary>Shows the run's battle, or the reward it left, as GameApp's phase sync does.</summary>
    public void Open()
    {
        Screen.BindRunBattle(Run, Catalog, _sfx, _meta.GetSnapshot().Cosmetics, CompleteBattle);
        Screen.Visible = true;
    }

    /// <summary>Writes what the screen reports of the battle just ended, then checkpoints.</summary>
    public IEnumerable<GoldenCue> Readouts(string label)
    {
        _recording.Event($"{nameof(BattleScreen.LastKillingBlowSummary)} = {Quoted(Screen.LastKillingBlowSummary)}");
        string damage = string.Join(", ", Screen.LastCommanderDamageEvents.Select(VariantText.Text));
        _recording.Event($"{nameof(BattleScreen.LastCommanderDamageEvents)} = [{damage}]");
        yield return GoldenCue.Checkpoint(label);
    }

    /// <summary>The draft button of the offered card, which the spoils lay out in offer order.</summary>
    public Button DraftButton(string cardId)
    {
        BattleRewardSnapshot reward = Run.GetSnapshot().PhaseState.PendingReward
            ?? throw new InvalidOperationException("The run has no spoils to draft from.");
        int index = reward.CardChoices.ToList().FindIndex(choice => choice.CardDefId == new CardDefId(cardId));
        if (index < 0)
        {
            throw new InvalidOperationException($"The spoils offer no {cardId}.");
        }

        return BattleInput.Shown(Screen).OfType<Button>().Where(button => button.Text == "ADD TO DECK").ElementAt(index);
    }

    /// <summary>
    /// The column of the card offered <paramref name="index"/>th, drafted or not. Only a pointer on the column itself,
    /// over the card's name, passes up to the card's panel: the column's buttons keep the pointer to themselves.
    /// </summary>
    public VBoxContainer OfferColumn(int index) =>
        (VBoxContainer)BattleInput.Shown(Screen).OfType<Button>().Where(button => button.Text is "ADD TO DECK" or "DRAFTED")
            .ElementAt(index).GetParent();

    /// <summary>The column of the spoil claimed by the button labelled <paramref name="claimText"/>, over its title.</summary>
    public VBoxContainer SpoilColumn(string claimText) =>
        Input.Button(claimText).GetParent().GetChildren().OfType<VBoxContainer>().First();

    private static string Quoted(string? text) => text is null ? "null" : VariantText.Text(text);

    private void Listen(GoldenEvents events)
    {
        Screen.ViewDeckRequested += events.Of(nameof(BattleScreen.ViewDeckRequested));
        Screen.ReturnToMapRequested += events.Of(nameof(BattleScreen.ReturnToMapRequested));
        Screen.ReturnToMapRequested += Leave;
        Screen.RunEndedRequested += events.Of(nameof(BattleScreen.RunEndedRequested));
        Screen.RunEndedRequested += Leave;
        Screen.SaveAndMenuRequested += events.Of(nameof(BattleScreen.SaveAndMenuRequested));
        Screen.EquipCosmeticRequested +=
            events.Of<CommanderDefId, CosmeticSlot, CosmeticDefId?>(nameof(BattleScreen.EquipCosmeticRequested));
        Screen.EquipCosmeticRequested += Equip;
    }

    /// <summary>
    /// GameApp's battle completion: the player collects the cosmetic the battle dropped, and the screen hears of it.
    /// The screen calls it when its battle ends; the autopilot, when a battle it played off screen ends.
    /// </summary>
    public RunOperationResult CompleteBattle()
    {
        RunOperationResult completion = BattleCompleter.CompleteActiveBattle(Run, _meta);
        Screen.RefreshHeroCosmetics(_meta.GetSnapshot().Cosmetics);
        return completion;
    }

    // GameApp's answer to the equip toggle: the profile wears or clears it, and the screen hears of it.
    private void Equip(CommanderDefId commander, CosmeticSlot slot, CosmeticDefId? cosmetic)
    {
        CosmeticRequest.Apply(_meta, Catalog, commander, slot, cosmetic);
        Screen.RefreshHeroCosmetics(_meta.GetSnapshot().Cosmetics);
    }

    // GameApp moves on to the run's next phase: it hides every primary screen, this one included.
    private void Leave() => Screen.Visible = false;
}
