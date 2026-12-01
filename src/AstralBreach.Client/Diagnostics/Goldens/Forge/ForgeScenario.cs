using AstralBreach.Application.Ports;
using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Client.Scenes.UI;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Forge;

/// <summary>
/// The forge golden's play. Each visit enters the forge afresh from the run's save on arriving there, takes one of its
/// single-use operations through the screen's controls, and leaves it for the map: the rest, an upgrade, an
/// enchantment. A fourth visit shows the states the seeded run can't reach quickly, then rests through the smoke
/// test's hook, and a last one shows a low hull. The view keeps its open tab between visits, as it does in the game.
/// </summary>
internal sealed class ForgeScenario
{
    private const string RestTab = "REPAIR HULL";
    private const string UpgradeTab = "UPGRADE SCHEMATIC";
    private const string EnchantTab = "ENCHANT CHASSIS";
    private const string ApplyEnchantment = "APPLY ENCHANTMENT";

    // Left of the forge's panel, which the screen centres at its natural width: only the screen itself lies there.
    private static readonly Vector2 Backdrop = new(24.0f, 450.0f);
    private static readonly EnchantmentDefId ShownEnchantment = new("ench_bastion");

    private readonly ForgeCampView _view;
    private readonly RoomStage _stage;
    private readonly RoomSteps _steps;
    private readonly PointerSteps _pointer;
    private readonly IContentCatalog _catalog;

    public ForgeScenario(ForgeCampView view, RoomStage stage, RoomSteps steps, PointerSteps pointer, IContentCatalog catalog)
    {
        _view = view;
        _stage = stage;
        _steps = steps;
        _pointer = pointer;
        _catalog = catalog;
    }

    public IEnumerable<GoldenCue> Play() => Rest().Concat(Upgrade()).Concat(Enchant()).Concat(MadeStates()).Concat(LowHull());

    private IEnumerable<GoldenCue> Rest() => RoomSteps.InOrder(
        () => _steps.Enter("entered the forge, on the rest tab"),
        () => _pointer.ClickAt(Backdrop, "a click on the backdrop beside the panel"),
        () => _pointer.Key(Key.Escape, "Escape, which the forge leaves alone"),
        () => _pointer.Click(Button(UpgradeTab, 0), "the upgrade tab"),
        () => _pointer.Click(Button(EnchantTab, 0), "the enchant tab"),
        () => _pointer.Click(Button(RestTab, 0), "back to the rest tab"),
        () => _pointer.Click(Button(RestTab, 1), "REPAIR HULL: rested and back on the map"));

    private IEnumerable<GoldenCue> Upgrade() => RoomSteps.InOrder(
        () => _steps.Enter("entered again, still on the rest tab"),
        () => _pointer.Click(Button(UpgradeTab, 0), "the upgrade tab"),
        () => _pointer.Click(Button(UpgradeTab, 1), "UPGRADE SCHEMATIC with nothing selected: disabled"),
        () => _pointer.Click(Pick(1), "the second card selected"),
        () => _pointer.Click(Pick(3), "the fourth card selected instead"),
        () => _pointer.Wheel(RoomControls.Scroll(_view, 0), MouseButton.WheelDown, 1, "the schematics a notch down"),
        () => _pointer.Wheel(RoomControls.Scroll(_view, 0), MouseButton.WheelDown, 7, "the schematics a row down"),
        () => _pointer.Click(Pick(5), "the sixth card selected"),
        () => _pointer.Click(Button(UpgradeTab, 1), "UPGRADE SCHEMATIC: upgraded and back on the map"));

    private IEnumerable<GoldenCue> Enchant() => RoomSteps.InOrder(
        () => _steps.Enter("entered a third time, on the upgrade tab"),
        () => _pointer.Click(Button(EnchantTab, 0), "the enchant tab"),
        () => _pointer.Click(Button(ApplyEnchantment, 0), "APPLY ENCHANTMENT with nothing selected: disabled"),
        () => _pointer.Click(Pick(0), "the first unit selected, no enchantment yet"),
        () => _pointer.Click(Pick(EnchantmentPick(1)), "the second enchantment selected: ready"),
        () => _pointer.Wheel(RoomControls.Scroll(_view, 1), MouseButton.WheelDown, 1, "the enchantments a notch down"),
        () => _pointer.Click(Pick(EnchantmentPick(3)), "the fourth enchantment selected instead"),
        () => _pointer.Click(Pick(1), "the second unit selected instead"),
        () => _pointer.Click(Button(ApplyEnchantment, 0), "APPLY ENCHANTMENT: enchanted and back on the map"));

    private IEnumerable<GoldenCue> MadeStates() => RoomSteps.InOrder(
        () => _steps.Enter("entered a fourth time, on the enchant tab"),
        () => _steps.Show(ForgeSnapshots.FirstCardEnchanted(_stage.Run.GetSnapshot(), _catalog.GetEnchantment(ShownEnchantment)), "made: the first card enchanted"),
        () => _pointer.Click(Button(UpgradeTab, 0), "the upgrade tab, showing the enchantment"),
        () => _steps.Show(ForgeSnapshots.NothingUpgradable(_stage.Run.GetSnapshot()), "made: every card upgraded as far as it goes"),
        () => _pointer.Click(Button(EnchantTab, 0), "the enchant tab"),
        () => _steps.Show(ForgeSnapshots.NoUnitOrBanner(_stage.Run.GetSnapshot()), "made: no unit or banner in the deck"),
        () => RoomSteps.Call(_view.SmokeRest, "the smoke test's rest: rested and back on the map"));

    private IEnumerable<GoldenCue> LowHull() => RoomSteps.InOrder(
        () => _steps.Enter("entered a fifth time, on the enchant tab"),
        () => _steps.Show(ForgeSnapshots.LowHull(_stage.Run.GetSnapshot()), "made: the hull low, which turns its readout red"));

    private Button Button(string label, int index) => RoomControls.Button(_view, label, index);

    // A SELECT button of the open tab, in the order the tab lists its choices, whether or not it reads selected.
    private Button Pick(int index) => RoomControls.Buttons(_view, "SELECT", "SELECTED ✓")[index];

    // The enchant tab lists its units' buttons, then the enchantments'.
    private int EnchantmentPick(int index) => RoomControls.Buttons(_view, "SELECT", "SELECTED ✓").Count - _catalog.Enchantments.Count + index;
}
