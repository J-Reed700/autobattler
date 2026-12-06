using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI;
using AstralBreach.Client.Startup;
using AstralBreach.Domain.Content;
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
        var events = new GoldenEvents(recording);
        scene.RecordGlossaryRequestsWith(events.Of<string>("GlossaryRequested"));

        // The headless window is square, which would squeeze the board's camera and push the spoils past the top: the
        // root opens the window at the size the game is laid out for.
        Control app = MainRoot.Build(scene);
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
        RunSession run = RunSession.StartNewRun(request, catalog, new BattleFactory(catalog), GoldenRunStore.Empty().Store);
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
        BattleRewardSnapshot reward = PendingReward();
        int index = reward.CardChoices.ToList().FindIndex(choice => choice.CardDefId == new CardDefId(cardId));
        if (index < 0)
        {
            string offered = string.Join(", ", reward.CardChoices.Select(choice => choice.CardDefId.Value));
            throw new InvalidOperationException($"The spoils offer no {cardId} (offered: {offered}).");
        }

        return DraftButtonAt(index);
    }

    /// <summary>The draft button of the first offered card matching <paramref name="prefer"/>, or the first offer when none matches.</summary>
    public Button DraftButtonPreferring(Func<CardDefinition, bool> prefer)
    {
        BattleRewardSnapshot reward = PendingReward();
        int index = reward.CardChoices.ToList().FindIndex(choice => prefer(Catalog.GetCard(choice.CardDefId)));
        return DraftButtonAt(index >= 0 ? index : 0);
    }

    /// <summary>The draft button of the <paramref name="index"/>th offered card.</summary>
    public Button DraftButtonAt(int index) =>
        BattleInput.Shown(Screen).OfType<Button>().Where(button => button.Text == "ADD TO DECK").ElementAt(index);

    private BattleRewardSnapshot PendingReward() =>
        Run.GetSnapshot().PhaseState.PendingReward ?? throw new InvalidOperationException("The run has no spoils to draft from.");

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
