using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Client.Scenes.UI;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Shrine;

/// <summary>
/// The shrine golden's script. The screen is first seen as GameApp adds it, built and hidden. The first visit walks
/// the pointer and the wheel over the choices and takes one by its CHOOSE button, the second by a click on its card,
/// the third through the smoke test's hook. The last visit shows the states the seeded run can't reach quickly: other
/// events of the catalog, whose choices between them list every kind of outcome, one choice listing two grants in
/// their order, a choice the run refuses, a choice out of reach, a choice that changes nothing, and a low hull.
/// </summary>
internal sealed class ShrineScenario
{
    private const string Choose = "CHOOSE";

    // A choice out of reach reads its shortfall, e.g. "NEED 60 ◈", in place of CHOOSE.
    private const string Need = "NEED ";
    private const int ShortOfSalvage = 40;

    // In the margin left of the shrine's panel, which the screen centres: only the screen itself lies there.
    private static readonly Vector2 Backdrop = new(16, 450);

    // An HP gain, a max-HP gain and loss, a Salvage cost, and gear.
    private static readonly AnomalyEventDefId MedTank = new("evt_abyssal_bloom");

    // A relic, an upgrade, a purge, a max-HP loss and a Salvage gain.
    private static readonly AnomalyEventDefId Lookout = new("evt_astral_observatory");

    // A first choice that both gains a card and upgrades one, so the order of its grants shows.
    private static readonly AnomalyEventDefId Broker = new("evt_astral_smuggler");

    // A pure random-upgrade choice, blocked when every card in the deck is already upgraded.
    private static readonly AnomalyEventDefId Crucible = new("evt_slag_crucible");

    private readonly AnomalyShrineView _view;
    private readonly RoomStage _stage;
    private readonly RoomSteps _steps;
    private readonly PointerSteps _pointer;
    private readonly IContentCatalog _catalog;

    public ShrineScenario(AnomalyShrineView view, RoomStage stage, RoomSteps steps, PointerSteps pointer, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(view);
        ArgumentNullException.ThrowIfNull(stage);
        ArgumentNullException.ThrowIfNull(steps);
        ArgumentNullException.ThrowIfNull(pointer);
        ArgumentNullException.ThrowIfNull(catalog);
        _view = view;
        _stage = stage;
        _steps = steps;
        _pointer = pointer;
        _catalog = catalog;
    }

    public IEnumerable<GoldenCue> Play() => ByButton().Concat(ByCard()).Concat(MadeStates());

    private IEnumerable<GoldenCue> ByButton() => RoomSteps.InOrder(
        () => RoomSteps.Look("added as GameApp adds it, before the run reaches a shrine: built and hidden"),
        () => _steps.Enter("entered the shrine: both choices within reach"),
        () => _pointer.ClickAt(Backdrop, "a click on the backdrop beside the panel"),
        () => _pointer.Key(Key.Escape, "Escape, which the shrine leaves alone"),
        () => _pointer.Hover(Card(0), "the pointer over the first choice's card: lit"),
        () => _pointer.Hover(Button(Choose, 0), "the pointer onto its CHOOSE button: still lit"),
        () => _pointer.Hover(Card(1), "the pointer onto the second choice's card: the first dark, the second lit"),
        () => _pointer.Wheel(
            Card(0), MouseButton.WheelDown, 1, "a wheel notch over the first choice's card: lit again, the second dark, nothing chosen"),
        () => _pointer.PointAt(Backdrop, "the pointer off the choices: both dark"),
        () => _pointer.Click(Button(Choose, 1), "CHOOSE on the second choice: taken and back on the map"));

    private IEnumerable<GoldenCue> ByCard() => RoomSteps.InOrder(
        () => _steps.Enter("entered again"),
        () => _pointer.Click(Card(0), "a click on the first choice's card: taken and back on the map"),
        () => _steps.Enter("entered a third time"),
        () => RoomSteps.Call(() => _view.SmokeChoose(0), "the smoke test's choice of the first: taken and back on the map"));

    private IEnumerable<GoldenCue> MadeStates() => RoomSteps.InOrder(
        () => _steps.Enter("entered a fourth time"),
        () => _steps.Show(ShrineSnapshots.Showing(Snapshot(), Event(MedTank)), "made: the Overgrown Med-Tank, every choice within reach"),
        () => _pointer.Click(
            Card(2),
            "a click on its third choice's card, which the run refuses, its own event having two: GameApp ignores it, the screen stays"),
        () => _steps.Show(
            ShrineSnapshots.WithSalvageShortfall(ShrineSnapshots.Showing(Snapshot(), Event(MedTank)), ShortOfSalvage, refusedChoiceIndex: 0),
            "made: the Overgrown Med-Tank with too little Salvage for its first choice"),
        () => _pointer.Hover(Card(0), "the pointer over the choice out of reach: it stays dark"),
        () => _pointer.Click(Card(0), "a click on its card, which does nothing"),
        () => _pointer.Click(RoomControls.ButtonStarting(_view, Need, 0), "its disabled NEED button, which does nothing"),
        () => _pointer.PointAt(Backdrop, "the pointer off the choices"),
        () => _steps.Show(
            ShrineSnapshots.Showing(Snapshot(), Event(Lookout)), "made: the Crooked Lookout: a relic, an upgrade and a purge"),
        () => _steps.Show(
            ShrineSnapshots.Showing(Snapshot(), Event(Broker)),
            "made: the No-Questions Salvage Broker, whose first choice both gains a card and upgrades one"),
        () => _steps.Show(
            ShrineSnapshots.WithChoiceRefused(ShrineSnapshots.Showing(Snapshot(), Event(Crucible)), choiceIndex: 0, ShrineChoiceRefusal.CardAlreadyUpgraded),
            "made: the Slag Crucible with every card upgraded, disabling its pure-upgrade choice"),
        () => _steps.Show(
            ShrineSnapshots.FirstChoiceChangesNothing(Snapshot()), "made: a first choice that changes nothing, with no outcome to list"),
        () => _steps.Show(ShrineSnapshots.LowHull(Snapshot()), "made: the hull low, which turns its readout red"));

    private RunSnapshot Snapshot() => _stage.Run.GetSnapshot();

    private AnomalyEventDefinition Event(AnomalyEventDefId id) => _catalog.GetAnomalyEvent(id);

    private Button Button(string label, int index) => RoomControls.Button(_view, label, index);

    private IReadOnlyList<Button> AllButtons() => RoomControls.AllButtons(_view);

    // A choice's card: the panel its button sits in. The shrine shows no button but its choices'.
    private PanelContainer Card(int index)
    {
        Node node = AllButtons()[index];
        while (node is not PanelContainer)
        {
            node = node.GetParent() ?? throw new InvalidOperationException($"Choice {index}'s button sits in no card.");
        }

        return (PanelContainer)node;
    }
}
