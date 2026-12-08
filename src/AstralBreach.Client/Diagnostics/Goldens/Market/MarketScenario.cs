using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Market;

/// <summary>
/// The market golden's script. The first visit opens, cancels, toggles and uses the deck picker, buys a schematic, a
/// gear module and the Merchant's Cipher, and restocks, which prices a relic out of reach. The second spends the salvage
/// until the schematics, the purge, the restock and the restocked gear are out of reach. Two more leave with the picker
/// open, by the button and by the smoke test's hook, and the next shows the made states, which leave the picker open.
/// The last spends the salvage with the picker still open, so the purge a pick then asks for is refused.
/// </summary>
internal sealed class MarketScenario
{
    private const string Leave = "LEAVE MARKET";
    private const string Cancel = "CANCEL";

    // In the margin the market's panel leaves around itself.
    private static readonly Vector2 Backdrop = new(16, 450);
    private static readonly EnchantmentDefId ShownEnchantment = new("ench_bastion");

    private readonly VoidMarketView _view;
    private readonly RoomStage _stage;
    private readonly RoomSteps _steps;
    private readonly PointerSteps _pointer;
    private readonly IContentCatalog _catalog;

    public MarketScenario(VoidMarketView view, RoomStage stage, RoomSteps steps, PointerSteps pointer, IContentCatalog catalog)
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

    public IEnumerable<GoldenCue> Play() =>
        Purge().Concat(Shopping()).Concat(SpendingDown()).Concat(Leaving()).Concat(MadeStates()).Concat(RefusedPurge());

    private IEnumerable<GoldenCue> Purge() => RoomSteps.InOrder(
        () => _steps.Enter("entered the market: every offer in reach"),
        () => _pointer.ClickAt(Backdrop, "a click on the backdrop beside the panel"),
        () => _pointer.Key(Key.Escape, "Escape, which the market leaves alone"),
        () => _pointer.Reveal(Body(), PurgeToggle(), "scrolled down to the purge tray"),
        () => _pointer.Click(PurgeToggle(), "PURGE CARD: the deck picker opens"),
        () => _pointer.Reveal(Body(), RoomControls.Button(_view, Cancel, 0), "scrolled down to the deck picker"),
        () => _pointer.Click(RoomControls.Button(_view, Cancel, 0), "CANCEL: the picker closes"),
        () => _pointer.Click(PurgeToggle(), "PURGE CARD again: the picker opens"),
        () => _pointer.Click(PurgeToggle(), "PURGE CARD once more: the picker closes"),
        () => _pointer.Click(PurgeToggle(), "PURGE CARD: the picker open to pick from"),
        () => _pointer.Reveal(Body(), Picker(), "scrolled down to the whole picker"),
        () => _pointer.Wheel(Picker(), MouseButton.WheelDown, 1, "the deck picker a notch down"),
        () => _pointer.Click(PickerCard(5), "a deck card picked: purged, the picker closed and the purge used"));

    private IEnumerable<GoldenCue> Shopping() => RoomSteps.InOrder(
        () => _pointer.Reveal(Body(), CardOffer(3), "scrolled up to the schematics"),
        () => _pointer.Click(CardOffer(3), "ACQUIRE a schematic: sold"),
        () => _pointer.Click(CardOffer(3), "its SOLD button, which does nothing"),
        () => _pointer.Reveal(Body(), ItemOffer(1), "scrolled down to the gear"),
        () => _pointer.Click(ItemOffer(1), "ACQUIRE a gear module: sold"),
        () => _pointer.Reveal(Body(), RelicOffer(1), "scrolled down to the relics"),
        () => _pointer.Click(RelicOffer(1), "ACQUIRE the Merchant's Cipher: sold, and its badge shows"),
        () => _pointer.Reveal(Body(), Reroll(), "scrolled up to the restock"),
        () => _pointer.Click(Reroll(), "RESTOCK: a fresh stock, the first relic restocked out of reach"),
        () => _pointer.Reveal(Body(), RelicOffer(0), "scrolled down to the relics"),
        () => _pointer.Click(RelicOffer(0), "a LOCKED relic, which does nothing"),
        () => _pointer.Click(RoomControls.Button(_view, Leave, 0), "LEAVE MARKET: back on the map"));

    private IEnumerable<GoldenCue> SpendingDown() => RoomSteps.InOrder(
        () => _steps.Enter("entered again, before the first visit's purchases"),
        () => _pointer.Reveal(Body(), RelicOffer(0), "scrolled down to the relics"),
        () => _pointer.Click(RelicOffer(0), "ACQUIRE the first relic"),
        () => _pointer.Click(RelicOffer(1), "ACQUIRE the Merchant's Cipher"),
        () => _pointer.Reveal(Body(), ItemOffer(0), "scrolled up to the gear"),
        () => _pointer.Click(ItemOffer(0), "ACQUIRE the first gear module"),
        () => _pointer.Click(ItemOffer(1), "ACQUIRE the second: the schematics and the purge out of reach"),
        () => _pointer.Reveal(Body(), CardOffer(0), "scrolled up to the schematics"),
        () => _pointer.Click(CardOffer(0), "a LOCKED schematic, which does nothing"),
        () => _pointer.Reveal(Body(), PurgeToggle(), "scrolled down to the purge tray"),
        () => _pointer.Click(PurgeToggle(), "the purge out of reach, which does nothing"),
        () => _pointer.Reveal(Body(), Reroll(), "scrolled up to the restock"),
        () => _pointer.Click(Reroll(), "RESTOCK with the last of the salvage: every new offer out of reach"),
        () => _pointer.Click(Reroll(), "RESTOCK out of reach, which does nothing"),
        () => _pointer.Reveal(Body(), ItemOffer(0), "scrolled down to the gear"),
        () => _pointer.Click(ItemOffer(0), "a LOCKED gear module, which does nothing"),
        () => _pointer.Click(RoomControls.Button(_view, Leave, 0), "LEAVE MARKET: back on the map"));

    private IEnumerable<GoldenCue> Leaving() => RoomSteps.InOrder(
        () => _steps.Enter("entered a third time"),
        () => _pointer.Reveal(Body(), PurgeToggle(), "scrolled down to the purge tray"),
        () => _pointer.Click(PurgeToggle(), "PURGE CARD: the picker opens"),
        () => _pointer.Click(RoomControls.Button(_view, Leave, 0), "LEAVE MARKET with the picker open: back on the map"),
        () => _steps.Enter("entered a fourth time: the picker starts closed"),
        () => _pointer.Reveal(Body(), PurgeToggle(), "scrolled down to the purge tray"),
        () => _pointer.Click(PurgeToggle(), "PURGE CARD: the picker opens"),
        () => RoomSteps.Call(_view.SmokeLeave, "the smoke test's leave with the picker open: back on the map"));

    private IEnumerable<GoldenCue> MadeStates() => RoomSteps.InOrder(
        () => _steps.Enter("entered a fifth time: the picker starts closed"),
        () => _pointer.Reveal(Body(), PurgeToggle(), "scrolled down to the purge tray"),
        () => _pointer.Click(PurgeToggle(), "PURGE CARD: the picker opens"),
        () => _steps.Show(MarketSnapshots.PurgeUsed(Snapshot()), "made: the purge used while the picker is open, which closes it"),
        () => _steps.Show(UpgradedOfferAndEnchantedCard(), "made: an upgraded schematic below its printed cost, and an enchanted deck card"),
        () => _pointer.Reveal(Body(), PurgeToggle(), "scrolled down to the purge tray"),
        () => _pointer.Click(PurgeToggle(), "PURGE CARD: the picker shows the enchanted card"),
        () => _steps.Show(MarketSnapshots.ExactlyEnough(Snapshot()), "made: salvage exactly the price of the purge, the restock and an offer of each kind"),
        () => _steps.Show(MarketSnapshots.DeckAtMinimum(Snapshot()), "made: the deck at its minimum size, the picker still open"),
        () => _steps.Show(MarketSnapshots.NoGear(Snapshot()), "made: a market with no gear on offer"),
        () => _steps.Show(MarketSnapshots.NoShop(Snapshot()), "made: no market in the snapshot"));

    private IEnumerable<GoldenCue> RefusedPurge() => RoomSteps.InOrder(
        () => _steps.Enter("entered a sixth time: the picker still open, as the made states left it"),
        () => _pointer.Reveal(Body(), RelicOffer(0), "scrolled to the relics"),
        () => _pointer.Click(RelicOffer(0), "ACQUIRE the first relic"),
        () => _pointer.Click(RelicOffer(1), "ACQUIRE the Merchant's Cipher"),
        () => _pointer.Reveal(Body(), ItemOffer(0), "scrolled up to the gear"),
        () => _pointer.Click(ItemOffer(0), "ACQUIRE the first gear module"),
        () => _pointer.Click(ItemOffer(1), "ACQUIRE the second: the purge out of reach, the picker still open"),
        () => _pointer.Reveal(Body(), Picker(), "scrolled down to the picker"),
        () => _pointer.Reveal(Picker(), PickerCard(0), "the picker scrolled to its first card"),
        () => _pointer.Click(PickerCard(0), "a deck card picked with the purge out of reach: refused, the picker closed"));

    private RunSnapshot UpgradedOfferAndEnchantedCard()
    {
        RunSnapshot market = Snapshot();
        CardDefinition firstOffer = _catalog.GetCard(Shop().Cards[0].Card.CardDefId);
        return MarketSnapshots.UpgradedOfferAndEnchantedCard(market, firstOffer, _catalog.GetEnchantment(ShownEnchantment));
    }

    private RunSnapshot Snapshot() => _stage.Run.GetSnapshot();

    private ShopSnapshot Shop() =>
        Snapshot().PhaseState.Stops.ActiveShop ?? throw new InvalidOperationException("The run has no market open.");

    private ScrollContainer Body() => RoomControls.Scroll(_view, 0);

    private ScrollContainer Picker() => RoomControls.Scroll(_view, 1);

    private Button PickerCard(int index) => RoomControls.AllButtons(Picker())[index];

    private Button CardOffer(int index) => Offer(index);

    private Button ItemOffer(int index) => Offer(Shop().Cards.Count + index);

    private Button RelicOffer(int index) => Offer(Shop().Cards.Count + Shop().Items.Count + index);

    // Every offer tile ends in one button, its label saying whether it can be bought, in the order the sections show.
    private Button Offer(int index) => RoomControls.Buttons(_view, "ACQUIRE", "LOCKED", "SOLD")[index];

    private Button PurgeToggle()
    {
        int price = Shop().CardRemoval.Price.Amount;
        return RoomControls.Buttons(_view, ChassisPurgeText.OfferedToggle(price, affordable: true), ChassisPurgeText.OfferedToggle(price, affordable: false), "PURGE USED").Single();
    }

    private Button Reroll() => RoomControls.Button(_view, VoidMarketText.Restock(Shop().RerollPrice.Amount), 0);
}
