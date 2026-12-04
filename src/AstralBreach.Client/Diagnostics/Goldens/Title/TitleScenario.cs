using AstralBreach.Application.Ports;
using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using AstralBreach.Client.Scenes.UI;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Title;

/// <summary>
/// The title golden's script. A first launch opens and closes the empty codex and wardrobe, walks every commander, both
/// modes and the breach depth's range, and embarks with typed seeds, coming back to the title after each run it starts,
/// then continues the saved run by the button and by the smoke test's hooks. A seasoned profile then shows its lost
/// expeditions and dresses a commander in its trophies, with stray keys and a held Escape on the way, and made progress
/// shows the victories no quick run reaches. Last, the wardrobe opened over a typed seed closes by Escape.
/// </summary>
internal sealed class TitleScenario
{
    private const string SelectCommander = "SELECT COMMANDER";
    private const string Selected = "SELECTED";
    private static readonly string Tactical = BattleModeText.Name(BattleModeKind.TacticalClash);
    private static readonly string Blitz = BattleModeText.Name(BattleModeKind.RealtimeBlitz);
    private const string Shallower = "-";
    private const string Deeper = "+";
    private const string Embark = "EMBARK INTO THE BREACH";
    private const string Continue = "CONTINUE SAVED RUN";
    private const string Codex = "RUN CODEX";
    private const string Wardrobe = "WARDROBE";
    private const string Close = "CLOSE";
    private const string Equip = "EQUIP";
    private const string Unequip = "UNEQUIP";

    // The commanders' cards, in the order the title lists them.
    private const int Vaelis = 0;
    private const int Kaelen = 1;
    private const int Vexia = 2;
    private const int Solarius = 3;
    private const int Selene = 4;
    private const int Varek = 5;

    private const ulong SmokeSeed = 99;

    // In the margin around a modal's card, where the scrim behind the card shows.
    private static readonly Vector2 Backdrop = new(20, 450);

    private readonly TitleScreen _title;
    private readonly TitleStage _stage;
    private readonly PointerSteps _steps;
    private readonly KeyboardSteps _keyboard;
    private readonly IContentCatalog _catalog;

    public TitleScenario(TitleScreen title, TitleStage stage, PointerSteps steps, KeyboardSteps keyboard, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(title);
        ArgumentNullException.ThrowIfNull(stage);
        ArgumentNullException.ThrowIfNull(steps);
        ArgumentNullException.ThrowIfNull(keyboard);
        ArgumentNullException.ThrowIfNull(catalog);
        _title = title;
        _stage = stage;
        _steps = steps;
        _keyboard = keyboard;
        _catalog = catalog;
    }

    public IEnumerable<GoldenCue> Play() =>
        FirstLaunch().Concat(Commanders()).Concat(ModesAndDepths()).Concat(TypedSeeds()).Concat(Continuing())
            .Concat(SeasonedProfile()).Concat(Dressing()).Concat(MadeProgress()).Concat(TypedUnderTheWardrobe());

    private IEnumerable<GoldenCue> FirstLaunch() => RoomSteps.InOrder(
        () => RoomSteps.Call(
            () => _stage.Launch(TitleProfile.FirstLaunch(_catalog)),
            "first launch: nothing owned, no expedition finished and none saved, so no CONTINUE"),
        () => _steps.Key(Key.Escape, "Escape with nothing open, which the title leaves unhandled"),
        () => OnPage(() => Starting(Codex), "RUN CODEX: an empty archive"),
        () => _steps.Click(Button(Close, 0), "the codex closed by its CLOSE"),
        () => OnPage(() => Starting(Wardrobe), "WARDROBE: every trophy locked"),
        () => _steps.Key(Key.Escape, "the wardrobe closed by Escape"));

    private IEnumerable<GoldenCue> Commanders() => RoomSteps.InOrder(
        () => OnPage(() => Commander(Kaelen), "SELECT COMMANDER on Kaelen"),
        () => OnPage(() => Commander(Vexia), "SELECT COMMANDER on Vexia"),
        () => OnPage(() => Commander(Solarius), "SELECT COMMANDER on Solarius"),
        () => OnPage(() => Commander(Selene), "SELECT COMMANDER on Selene"),
        () => OnPage(() => Commander(Varek), "SELECT COMMANDER on Varek"),
        () => OnPage(() => Commander(Vaelis), "SELECT COMMANDER on Vaelis again"));

    private IEnumerable<GoldenCue> ModesAndDepths() => RoomSteps.InOrder(
        () => OnPage(() => Button(Blitz, 0), "Real-Time Blitz"),
        () => OnPage(() => Button(Tactical, 0), "Tactical Clash again"),
        () => OnPage(() => Button(Blitz, 0), "Real-Time Blitz for the first expedition"),
        () => OnPage(() => Button(Shallower, 0), "- at depth 0, disabled: nothing changes"),
        () => OnPage(() => Button(Deeper, 0), "+: depth 1"),
        () => OnPage(() => Button(Deeper, 0), "+: depth 2"),
        () => OnPage(() => Button(Deeper, 0), "+: depth 3"),
        () => OnPage(() => Button(Deeper, 0), "+: depth 4"),
        () => OnPage(() => Button(Deeper, 0), "+: depth 5, the deepest"),
        () => OnPage(() => Button(Deeper, 0), "+ at depth 5, disabled: nothing changes"),
        () => OnPage(() => Button(Shallower, 0), "-: back to depth 4"));

    private IEnumerable<GoldenCue> TypedSeeds() => RoomSteps.InOrder(
        () => OnPage(() => Commander(Kaelen), "Kaelen for the first expedition"),
        () => OnPage(SeedField, "the seed field focused, for the numeric seed 424242"),
        () => _keyboard.Retype(SeedField(), "424242", "the numeric seed 424242 typed"),
        () => OnPage(() => Starting(Codex), "RUN CODEX, which takes the focus from the seed field"),
        () => _steps.Key(Key.Escape, "the codex closed by Escape, which the seed field no longer takes"),
        () => _steps.Key(Key.Escape, "Escape with the codex closed, which the title leaves unhandled"),
        () => Embarking("the numeric seed 424242"),
        () => OnPage(() => Button(Tactical, 0), "Tactical Clash for the next expeditions"),
        () => Expedition("astral tide ", "the text seed 'astral tide ', hashed"),
        () => OnPage(() => Commander(Selene), "Selene for the next expeditions"),
        () => Expedition(string.Empty, "an empty seed, which falls back to the title's own"),
        () => Expedition("0", "the seed 0, hashed as text"));

    private IEnumerable<GoldenCue> Continuing() => RoomSteps.InOrder(
        () => OnPage(() => Button(Continue, 0), "CONTINUE SAVED RUN: the saved run resumes and the title hides"),
        () => RoomSteps.Call(_stage.ShowTitle, "back on the title"),
        () => RoomSteps.Call(() => _title.SmokeEmbark(SmokeSeed), "the smoke test's embark with seed 99: the run starts and the title hides"),
        () => RoomSteps.Call(_stage.ShowTitle, "back on the title"),
        () => RoomSteps.Call(_title.SmokeContinue, "the smoke test's continue: the saved run resumes and the title hides"),
        () => RoomSteps.Call(_stage.ShowTitle, "back on the title"));

    private IEnumerable<GoldenCue> SeasonedProfile() => RoomSteps.InOrder(
        () => RoomSteps.Call(
            () => _stage.Launch(TitleProfile.Seasoned(_catalog)),
            "launched with a seasoned profile: three trophies, two lost expeditions, no saved run"),
        () => OnPage(() => Starting(Codex), "RUN CODEX: two lost expeditions"),
        () => _steps.ClickAt(Backdrop, "a click on the codex's backdrop, which leaves the codex open"),
        () => _steps.Key(Key.Enter, "Enter, which leaves the codex open: only Escape closes it"),
        () => _steps.Key(Key.Escape, "the codex closed by Escape"));

    private IEnumerable<GoldenCue> Dressing() => RoomSteps.InOrder(
        () => OnPage(() => Commander(Kaelen), "Kaelen selected"),
        () => OnPage(() => Starting(Wardrobe), "WARDROBE for Kaelen: three trophies to wear"),
        () => InWardrobe(() => Button(Equip, 0), "EQUIP the crown: Kaelen wears it"),
        () => InWardrobe(() => Button(Equip, 0), "EQUIP the aura"),
        () => InWardrobe(() => Button(Unequip, 0), "UNEQUIP the crown"),
        () => InWardrobe(() => Button(Equip, 1), "EQUIP the mantle"),
        () => _steps.ClickAt(Backdrop, "a click on the wardrobe's backdrop, which leaves the wardrobe open"),
        () => _steps.Click(Button(Close, 0), "the wardrobe closed by its CLOSE"),
        () => OnPage(() => Commander(Vaelis), "Vaelis selected"),
        () => _keyboard.Hold(Key.Escape, "Escape held down with nothing open, which the title leaves unhandled"),
        () => OnPage(() => Starting(Wardrobe), "WARDROBE for Vaelis, who wears nothing, opened with Escape still held"),
        () => _keyboard.Repeat(Key.Escape, "the held Escape's repeat, which leaves the wardrobe open"),
        () => _keyboard.Release(Key.Escape, "the held Escape's release, which leaves the wardrobe open"),
        () => _steps.Key(Key.Escape, "the wardrobe closed by Escape"));

    private IEnumerable<GoldenCue> MadeProgress() => RoomSteps.InOrder(
        () => RoomSteps.Call(
            () => _stage.ShowMade(meta => TitleSnapshots.TwoVictories(meta, _catalog)),
            "made: two victories before the latest loss, with cleared depths on Selene's and Solarius's cards"),
        () => OnPage(() => Starting(Codex), "RUN CODEX: two victories and a defeat"),
        () => _steps.Click(Button(Close, 0), "the codex closed by its CLOSE"));

    // A modal opened over the seed field the player typed in takes the keyboard from it, so Escape closes the modal: the
    // codex's case in TypedSeeds, the wardrobe's here.
    private IEnumerable<GoldenCue> TypedUnderTheWardrobe() => RoomSteps.InOrder(
        () => OnPage(SeedField, "the seed field focused, for the seed 7"),
        () => _keyboard.Retype(SeedField(), "7", "the seed 7 typed"),
        () => OnPage(() => Starting(Wardrobe), "WARDROBE, which takes the focus from the seed field"),
        () => _steps.Key(Key.Escape, "the wardrobe closed by Escape, which the seed field no longer takes"));

    // Types a seed over the field's text and embarks with it.
    private IEnumerable<GoldenCue> Expedition(string typed, string seed) => RoomSteps.InOrder(
        () => OnPage(SeedField, $"the seed field focused, for {seed}"),
        () => _keyboard.Retype(SeedField(), typed, $"{seed} typed"),
        () => Embarking(seed));

    // Presses EMBARK, which starts the run and hides the title, then comes back to the title as a player does, where
    // CONTINUE now offers the run just saved.
    private IEnumerable<GoldenCue> Embarking(string seed) => RoomSteps.InOrder(
        () => OnPage(() => Button(Embark, 0), $"EMBARK with {seed}: the run starts and the title hides"),
        () => RoomSteps.Call(_stage.ShowTitle, "back on the title, with CONTINUE"));

    // A click on a control of the title's page, scrolled into view first when the page doesn't show it whole.
    private IEnumerable<GoldenCue> OnPage(Func<Control> find, string label) => Within(Page, find, label);

    // A click on a control in the open wardrobe's list, scrolled into view first when the list doesn't show it whole.
    private IEnumerable<GoldenCue> InWardrobe(Func<Control> find, string label) => Within(WardrobeList, find, label);

    private IEnumerable<GoldenCue> Within(Func<ScrollContainer> scroll, Func<Control> find, string label) => RoomSteps.InOrder(
        () => scroll().GetGlobalRect().Encloses(find().GetGlobalRect())
            ? []
            : _steps.Reveal(scroll(), find(), $"scrolled into view for: {label}"),
        () => _steps.Click(find(), label));

    // The page is the first scroll area that shows, the open modal's list the second.
    private ScrollContainer Page() => RoomControls.Scroll(_title, 0);

    private ScrollContainer WardrobeList() => RoomControls.Scroll(_title, 1);

    private Button Button(string label, int index) => RoomControls.Button(_title, label, index);

    // A commander card's select button, which reads SELECTED on the selected commander's card.
    private Button Commander(int card) => RoomControls.Buttons(_title, SelectCommander, Selected)[card];

    // The button whose label starts with the text it always shows, before the counts it adds.
    private Button Starting(string text) => RoomControls.ButtonStarting(_title, text, 0);

    private LineEdit SeedField() =>
        _title.FindChildren("*", nameof(LineEdit), recursive: true, owned: false).OfType<LineEdit>().Single();
}
