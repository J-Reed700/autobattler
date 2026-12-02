using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Client.Scenes.UI;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Armory;

/// <summary>
/// The armory golden's script. The first visit walks the tabs and claims a gear module, the second drafts a schematic,
/// the third replicates a deck card, the fourth and fifth leave by the button and by the smoke test's hook, and the
/// last shows the made states.
/// </summary>
internal sealed class ArmoryScenario
{
    private const string GearTab = "DRAFT GEAR";
    private const string RequisitionTab = "REQUISITION CARD";
    private const string ReplicateTab = "REPLICATE CARD";
    private const string ClaimModule = "CLAIM MODULE";
    private const string DraftSchematic = "DRAFT SCHEMATIC";
    private const string Replicate = "REPLICATE";
    private const string Leave = "SKIP & DEPART";

    // In the margin around the dossier, below the top bar.
    private static readonly Vector2 Backdrop = new(16, 450);
    private static readonly EnchantmentDefId ShownEnchantment = new("ench_bastion");

    private readonly ArmoryRelayView _view;
    private readonly RoomStage _stage;
    private readonly RoomSteps _steps;
    private readonly PointerSteps _pointer;
    private readonly IContentCatalog _catalog;

    public ArmoryScenario(ArmoryRelayView view, RoomStage stage, RoomSteps steps, PointerSteps pointer, IContentCatalog catalog)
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

    public IEnumerable<GoldenCue> Play() => Gear().Concat(Requisition()).Concat(Replication()).Concat(Leaving()).Concat(MadeStates());

    private IEnumerable<GoldenCue> Gear() => RoomSteps.InOrder(
        () => _steps.Enter("entered the armory, on the gear tab"),
        () => _pointer.ClickAt(Backdrop, "a click on the backdrop beside the dossier"),
        () => _pointer.Key(Key.Escape, "Escape, which the armory leaves alone"),
        () => _pointer.Click(Button(RequisitionTab, 0), "the requisition tab"),
        () => _pointer.Click(Button(ReplicateTab, 0), "the replicate tab"),
        () => _pointer.Wheel(Deck(), MouseButton.WheelDown, 1, "the deck a notch down"),
        () => _pointer.Click(Button(GearTab, 0), "back to the gear tab"),
        () => _pointer.Click(Button(ClaimModule, 1), "CLAIM MODULE on the second module: claimed and back on the map"));

    private IEnumerable<GoldenCue> Requisition() => RoomSteps.InOrder(
        () => _steps.Enter("entered again, still on the gear tab"),
        () => _pointer.Click(Button(RequisitionTab, 0), "the requisition tab"),
        () => _pointer.Click(Button(DraftSchematic, 2), "DRAFT SCHEMATIC on the third schematic: drafted and back on the map"));

    private IEnumerable<GoldenCue> Replication() => RoomSteps.InOrder(
        () => _steps.Enter("entered a third time, on the requisition tab"),
        () => _pointer.Click(Button(ReplicateTab, 0), "the replicate tab"),
        () => _pointer.Reveal(Deck(), Button(Replicate, 7), "the deck scrolled to its eighth card"),
        () => _pointer.Click(Button(Replicate, 7), "REPLICATE on the eighth card: replicated and back on the map"));

    private IEnumerable<GoldenCue> Leaving() => RoomSteps.InOrder(
        () => _steps.Enter("entered a fourth time, on the replicate tab"),
        () => _pointer.Click(Button(Leave, 0), "SKIP & DEPART: back on the map"),
        () => _steps.Enter("entered a fifth time"),
        () => RoomSteps.Call(_view.SmokeLeave, "the smoke test's leave: back on the map"));

    private IEnumerable<GoldenCue> MadeStates() => RoomSteps.InOrder(
        () => _steps.Enter("entered a sixth time"),
        () => _steps.Show(UpgradedOfferAndEnchantedCard(), "made: an upgraded schematic on offer, and an enchanted deck card"),
        () => _pointer.Click(Button(RequisitionTab, 0), "the requisition tab, showing the upgrade"),
        () => _steps.Show(ArmorySnapshots.NoArmory(Snapshot()), "made: no armory in the snapshot"),
        () => _pointer.Click(Button(ReplicateTab, 0), "the replicate tab, with nothing to replicate with"),
        () => _pointer.Click(Button(Replicate, 0), "a disabled REPLICATE, which does nothing"),
        () => _steps.Show(ArmorySnapshots.EmptyDeck(Snapshot()), "made: an empty deck"),
        () => _pointer.Click(Button(GearTab, 0), "the gear tab"));

    private RunSnapshot UpgradedOfferAndEnchantedCard() =>
        ArmorySnapshots.UpgradedOfferAndEnchantedCard(Snapshot(), _catalog.GetEnchantment(ShownEnchantment));

    private RunSnapshot Snapshot() => _stage.Run.GetSnapshot();

    private ScrollContainer Deck() => RoomControls.Scroll(_view, 0);

    private Button Button(string label, int index) => RoomControls.Button(_view, label, index);
}
