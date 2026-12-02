using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Client.Scenes.UI;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Deck;

/// <summary>
/// The deck viewer golden's script. It opens the drawer on the run, walks the filters and tabs, arms and puts down gear
/// modules, mounts and unmounts them on the commander and the deck's first card from the armory's rows and the deck's
/// tiles until each fills, dresses and undresses the commander, closes by the button and by Escape, shows the made
/// states, and last opens the drawer in the run's boss battle.
/// </summary>
internal sealed class DeckScenario
{
    private const string Close = "CLOSE [ESC]";
    private const string Arm = "SELECT TO EQUIP";
    private const string Disarm = "SELECTED — CLICK TO CANCEL";
    private const string CancelEquip = "CANCEL EQUIP";
    private const string MountOnCommander = "+ EQUIP TO COMMANDER";
    private const string Mount = "+ EQUIP";
    private const string Wear = "EQUIP";
    private const string TakeOff = "UNEQUIP";
    private const string DeckTab = "DECK (";
    private const string ArmoryTab = "CYBERNETIC ARMORY (";
    private const string RelicsTab = "RELICS (";
    private const string WardrobeTab = "WARDROBE (";

    // Every mounted module's button starts with the gear sign; the commander's come first, then each card's in deck order.
    private const string Mounted = "⚙ ";

    // In the margin beside the drawer, where only its backdrop lies.
    private static readonly Vector2 Backdrop = new(16, 450);
    private static readonly EnchantmentDefId ShownEnchantment = new("ench_bastion");

    private readonly DeckViewerOverlay _drawer;
    private readonly DeckStage _stage;
    private readonly PointerSteps _steps;
    private readonly IContentCatalog _catalog;

    public DeckScenario(DeckViewerOverlay drawer, DeckStage stage, PointerSteps steps, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(drawer);
        ArgumentNullException.ThrowIfNull(stage);
        ArgumentNullException.ThrowIfNull(steps);
        ArgumentNullException.ThrowIfNull(catalog);
        _drawer = drawer;
        _stage = stage;
        _steps = steps;
        _catalog = catalog;
    }

    public IEnumerable<GoldenCue> Play() =>
        Opening().Concat(Filtering()).Concat(Arming()).Concat(MountingOnCommander()).Concat(FillingFirstCard())
            .Concat(MountingFromTiles()).Concat(Dressing()).Concat(Closing()).Concat(MadeStates()).Concat(DuplicateModule())
            .Concat(InBattle());

    private IEnumerable<GoldenCue> Opening() => RoomSteps.InOrder(
        () => [GoldenCue.Checkpoint("placed as GameApp places it: built and hidden")],
        () => _steps.Key(Key.Escape, "Escape while hidden, which the drawer leaves alone"),
        () => RoomSteps.Call(_stage.Open, "opened from the map, on the deck tab with every card"),
        () => _steps.ClickAt(Backdrop, "a click on the backdrop beside the drawer, which the drawer swallows"),
        () => _steps.Wheel(Content(), MouseButton.WheelDown, 3, "the deck three notches down"),
        () => _steps.Wheel(Content(), MouseButton.WheelUp, 3, "and back up"));

    private IEnumerable<GoldenCue> Filtering() => RoomSteps.InOrder(
        () => _steps.Click(Starting("UNITS ["), "the units filter"),
        () => _steps.Click(Starting("BANNERS ["), "the banners filter"),
        () => _steps.Click(Starting("ORDERS ["), "the orders filter"),
        () => _steps.Click(Starting("AUGMENTS ["), "the augments filter"),
        () => _steps.Click(Starting("AUGMENTS ["), "the augments filter again, which changes nothing"),
        () => _steps.Click(Starting("ALL ["), "every card again"),
        () => _steps.Click(Starting(DeckTab), "the deck tab again, which changes nothing"));

    private IEnumerable<GoldenCue> Arming() => RoomSteps.InOrder(
        () => _steps.Click(Starting(ArmoryTab), "the armory tab: a bare commander, three modules and eight deployables"),
        () => _steps.Click(Button(Arm, 0), "the first module armed: the commander and every deployable offer it a slot"),
        () => _steps.Click(Button(Arm, 0), "the second module armed instead"),
        () => _steps.Click(Button(Disarm, 0), "put down from its own card"),
        () => _steps.Click(Button(Arm, 0), "the first module armed again"),
        () => _steps.Click(Button(CancelEquip, 0), "put down from the banner"),
        () => _steps.Click(Button(Arm, 2), "the third module armed"),
        () => _steps.Click(Starting(DeckTab), "the deck tab, armed: every unit and banner tile offers a slot"),
        () => _steps.Click(Button(Close, 0), "closed by its button while armed"),
        () => RoomSteps.Call(_stage.Open, "opened again: still on the deck tab, still armed"));

    // Starts armed with the third module on the deck tab, and leaves the commander full and the stash empty.
    private IEnumerable<GoldenCue> MountingOnCommander() => RoomSteps.InOrder(
        () => _steps.Reveal(Content(), Button(Mount, 0), "the first tile's free slot in view"),
        () => _steps.Click(Button(Mount, 0), "the armed module mounted on the first card from its tile"),
        () => _steps.Click(Starting(ArmoryTab), "the armory tab: the first card's row carries the module"),
        () => _steps.Click(Button(Arm, 0), "the first module armed"),
        () => _steps.Click(Button(MountOnCommander, 0), "mounted on the commander"),
        () => _steps.Click(Button(Arm, 0), "the last module armed"),
        () => _steps.Click(Button(MountOnCommander, 0), "the commander's second slot filled, and the stash empty"));

    // Starts with the commander full, leaves the first card full and the commander bare, armed with the freed module.
    private IEnumerable<GoldenCue> FillingFirstCard() => RoomSteps.InOrder(
        () => _steps.Reveal(Content(), Starting(Mounted, 2), "the first card's mounted module in view"),
        () => _steps.Click(Starting(Mounted, 2), "the first card's module taken off from its row, back in the stash"),
        () => _steps.Click(Button(Arm, 0), "armed with the commander full: only the deployables offer a slot"),
        () => _steps.Reveal(Content(), Button(Mount, 0), "the first row's free slot in view"),
        () => _steps.Click(Button(Mount, 0), "mounted on the first card from its row"),
        () => _steps.Reveal(Content(), Starting(Mounted, 0), "the commander's modules in view"),
        () => _steps.Click(Starting(Mounted, 0), "the commander's first module taken off"),
        () => _steps.Click(Button(Arm, 0), "that module armed"),
        () => _steps.Reveal(Content(), Button(Mount, 0), "the first row's last free slot in view"),
        () => _steps.Click(Button(Mount, 0), "the first card's second slot filled from its row"),
        () => _steps.Reveal(Content(), Starting(Mounted, 0), "the commander's last module in view"),
        () => _steps.Click(Starting(Mounted, 0), "the commander's last module taken off: the commander is bare"),
        () => _steps.Click(Button(Arm, 0), "armed with the first card full: its row offers no slot"));

    // Starts armed with the first card full, and leaves the stash with one module and nothing armed.
    private IEnumerable<GoldenCue> MountingFromTiles() => RoomSteps.InOrder(
        () => _steps.Click(Starting(DeckTab), "the deck tab, armed: the full first card's tile offers no slot"),
        () => _steps.Reveal(Content(), Starting(Mounted, 0), "the first tile's modules in view"),
        () => _steps.Click(Starting(Mounted, 0), "a module taken off the first card from its tile: still armed"),
        () => _steps.Reveal(Content(), Button(Mount, 0), "the first tile's freed slot in view"),
        () => _steps.Click(Button(Mount, 0), "the armed module mounted on the first card from its tile"));

    private IEnumerable<GoldenCue> Dressing() => RoomSteps.InOrder(
        () => _steps.Click(Starting(WardrobeTab), "the wardrobe tab: three trophies unlocked, none worn"),
        () => _steps.Reveal(Content(), Button(Wear, 0), "the first trophy's button in view"),
        () => _steps.Click(Button(Wear, 0), "the first trophy worn"),
        () => _steps.Reveal(Content(), Button(Wear, 0), "the next trophy's button in view"),
        () => _steps.Click(Button(Wear, 0), "the second trophy worn"),
        () => _steps.Reveal(Content(), Button(TakeOff, 0), "the first worn trophy's button in view"),
        () => _steps.Click(Button(TakeOff, 0), "the first trophy taken off"));

    private IEnumerable<GoldenCue> Closing() => RoomSteps.InOrder(
        () => _steps.Click(Starting(RelicsTab), "the relics tab: the commander's relic and the elite's"),
        () => _steps.Click(Button(Close, 0), "closed by its button"),
        () => RoomSteps.Call(_stage.Open, "opened again, still on the relics tab"),
        () => _steps.Key(Key.Escape, "closed by Escape, which the drawer handles"));

    private IEnumerable<GoldenCue> MadeStates() => RoomSteps.InOrder(
        () => RoomSteps.Call(() => _stage.Show(DeckSnapshots.EmptyDeck(Snapshot())), "made: an empty deck, on the relics tab"),
        () => _steps.Click(Starting(DeckTab), "made: the empty deck's tab, where no card matches"),
        () => _steps.Click(Starting(ArmoryTab), "made: the armory without a deployable"),
        () => RoomSteps.Call(() => _stage.Show(DeckSnapshots.NoRelics(Snapshot())), "made: no relic, on the armory tab"),
        () => _steps.Click(Starting(RelicsTab), "made: the empty relics tab"),
        () => RoomSteps.Call(
            () => _stage.Show(DeckSnapshots.EnchantedSecondCard(Snapshot(), _catalog.GetEnchantment(ShownEnchantment))),
            "made: the deck's second card enchanted, on the relics tab"),
        () => _steps.Click(Starting(DeckTab), "made: the enchanted card's tile on the deck tab"));

    private IEnumerable<GoldenCue> DuplicateModule() => RoomSteps.InOrder(
        () => RoomSteps.Call(() => _stage.Show(DeckSnapshots.FirstModuleTwice(Snapshot())), "made: the stash holding its module twice"),
        () => _steps.Click(Starting(ArmoryTab), "made: both copies on the armory tab"),
        () => _steps.Click(Button(Arm, 1), "made: the second copy armed"),
        () => RoomSteps.Call(
            () => _stage.Show(DeckSnapshots.FirstCopyGone(Snapshot())),
            "made: the first copy gone from the stash: the armed module is found at its new place"),
        () => RoomSteps.Call(_stage.Open, "opened on the run again, still armed"));

    private IEnumerable<GoldenCue> InBattle() => RoomSteps.InOrder(
        () => _steps.Click(Button(Close, 0), "closed by its button"),
        () => RoomSteps.Call(EnterBossBattle, "the run in its boss battle, the drawer closed"),
        () => RoomSteps.Call(_stage.Open, "opened in battle: the battle note shows"),
        () => _steps.Click(Button(MountOnCommander, 0), "the armed module mounted on the commander in battle"),
        () => _steps.Key(Key.Escape, "closed by Escape in battle"));

    private void EnterBossBattle()
    {
        MapNodeId boss = RoomRoute.Next(Snapshot().Map, MapNodeType.Boss);
        RoomRequire.Succeeded(_stage.Run.SelectMapNode(boss), "entering the boss battle");
    }

    private RunSnapshot Snapshot() => _stage.Run.GetSnapshot();

    private ScrollContainer Content() => RoomControls.Scroll(_drawer, 0);

    private Button Button(string label, int index) => RoomControls.Button(_drawer, label, index);

    private Button Starting(string prefix) => RoomControls.ButtonStarting(_drawer, prefix, 0);

    private Button Starting(string prefix, int index) => RoomControls.ButtonStarting(_drawer, prefix, index);
}
