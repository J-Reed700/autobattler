using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Client.Scenes.UI;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.ActTransition;

/// <summary>
/// The act transition golden's script. The screen is first seen as GameApp adds it, built and hidden, and hears of
/// the boss's trophy before it ever shows, as completing the boss battle tells it. Each visit then enters the
/// transition afresh from the run's save on leaving the boss battle: the first walks the pointer over the relic
/// dossiers, puts the trophy on and takes it off, claims a relic and advances; the second advances with no relic
/// claimed; the third claims and advances through the smoke test's hooks. The last visit shows the states the seeded
/// run can't reach quickly: the trophy put on from another screen, the second act cleared, scant awards on a low hull,
/// a hull on the red line, more relics than the vault shows, no relic at all and no trophy.
/// </summary>
internal sealed class ActTransitionScenario
{
    private const string ClaimRelic = "CLAIM RELIC";
    private const string Unavailable = "UNAVAILABLE";
    private const string RelicClaimed = "RELIC CLAIMED";
    private const string Advance = "ADVANCE TO NEXT ACT";
    private const string EquipOnHero = "EQUIP ON HERO";
    private const string Equipped = "EQUIPPED ✓";

    // A common relic, shown ahead of the boss's own in the state with more relics than the vault shows.
    private static readonly RelicDefId CommonRelic = new("astral_capacitor");

    // In the margin left of the dossiers, which the screen centres: only the screen itself lies there.
    private static readonly Vector2 Backdrop = new(16, 450);

    private readonly ActTransitionScreen _screen;
    private readonly RoomStage _stage;
    private readonly RoomSteps _steps;
    private readonly PointerSteps _pointer;
    private readonly RoomWardrobe _wardrobe;
    private readonly IContentCatalog _catalog;

    public ActTransitionScenario(
        ActTransitionScreen screen,
        RoomStage stage,
        RoomSteps steps,
        PointerSteps pointer,
        RoomWardrobe wardrobe,
        IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(screen);
        ArgumentNullException.ThrowIfNull(stage);
        ArgumentNullException.ThrowIfNull(steps);
        ArgumentNullException.ThrowIfNull(pointer);
        ArgumentNullException.ThrowIfNull(wardrobe);
        ArgumentNullException.ThrowIfNull(catalog);
        _screen = screen;
        _stage = stage;
        _steps = steps;
        _pointer = pointer;
        _wardrobe = wardrobe;
        _catalog = catalog;
    }

    public IEnumerable<GoldenCue> Play() => FirstVisit().Concat(Claiming()).Concat(LaterVisits()).Concat(MadeStates());

    private IEnumerable<GoldenCue> FirstVisit() => RoomSteps.InOrder(
        () => RoomSteps.Look("added as GameApp adds it, before the run reaches a transition: built and hidden"),
        () => RoomSteps.Call(_wardrobe.Redraw, "the boss battle completed: GameApp redraws the hidden screen's cosmetics"),
        () => _steps.Enter("entered the transition: three boss relics, the boss's trophy and the act's readiness"),
        () => _pointer.ClickAt(Backdrop, "a click on the backdrop beside the dossiers"),
        () => _pointer.Key(Key.Escape, "Escape, which the transition leaves alone"),
        () => _pointer.Point(RelicName(0), "the pointer over the first dossier's name: the dossier lit"),
        () => _pointer.Point(RelicName(1), "the pointer onto the second dossier's name: the first dark, the second lit"),
        () => _pointer.Point(Button(ClaimRelic, 1), "the pointer onto the second dossier's CLAIM RELIC button"),
        () => _pointer.PointAt(Backdrop, "the pointer off the dossiers"),
        () => _pointer.Click(Button(EquipOnHero, 0), "EQUIP ON HERO: the trophy worn"),
        () => _pointer.Click(Button(Equipped, 0), "EQUIPPED: the trophy taken off"));

    private IEnumerable<GoldenCue> Claiming() => RoomSteps.InOrder(
        () => _pointer.Click(Button(ClaimRelic, 1), "CLAIM RELIC on the second dossier: claimed, the others closed"),
        () => _pointer.Point(RelicName(0), "the pointer over a closed dossier's name: it stays dark"),
        () => _pointer.Click(Button(Unavailable, 0), "a closed dossier's disabled UNAVAILABLE button, which does nothing"),
        () => _pointer.Click(Button(RelicClaimed, 0), "the claimed dossier's disabled RELIC CLAIMED button, which does nothing"),
        () => _pointer.Click(Button(Advance, 0), "ADVANCE TO NEXT ACT: on to the second act's map"));

    private IEnumerable<GoldenCue> LaterVisits() => RoomSteps.InOrder(
        () => _steps.Enter("entered again, no relic claimed"),
        () => _pointer.Click(Button(Advance, 0), "ADVANCE TO NEXT ACT with no relic claimed: on to the second act's map"),
        () => _steps.Enter("entered a third time"),
        () => RoomSteps.Call(() => _screen.SmokeClaimRelic(Offered(2)), "the smoke test's claim of the third relic: claimed"),
        () => RoomSteps.Call(_screen.SmokeProceed, "the smoke test's advance: on to the second act's map"));

    private IEnumerable<GoldenCue> MadeStates() => RoomSteps.InOrder(
        () => _steps.Enter("entered a fourth time"),
        () => RoomSteps.Call(PutOnTrophy, "the trophy put on from another screen: GameApp redraws it worn"),
        () => _steps.Show(TransitionSnapshots.SecondActCleared(Snapshot()), "made: the second act cleared at Breach Depth 2, the third ahead"),
        () => _steps.Show(TransitionSnapshots.ScantAwards(Snapshot()), "made: no Salvage or max HP awarded, and the hull low"),
        () => _steps.Show(TransitionSnapshots.HullAtRedLine(Snapshot()), "made: the hull at 35 of 100, the share at which it turns red"),
        () => _steps.Show(
            TransitionSnapshots.OfferingFirst(Snapshot(), CommonRelic),
            "made: a common relic offered ahead of the boss's three, so the vault shows only the first three"),
        () => _steps.Show(TransitionSnapshots.NoRelics(Snapshot()), "made: no relic on offer, the vault depleted"),
        () => _steps.Show(TransitionSnapshots.NoTrophy(Snapshot()), "made: no trophy dropped, the showcase hidden"));

    // The deck viewer's equip, say: GameApp dresses the commander, then redraws every screen's cosmetics.
    private void PutOnTrophy()
    {
        RunSnapshot transition = Snapshot();
        CosmeticDefId trophy = TransitionSnapshots.Pending(transition).CosmeticReward
            ?? throw new InvalidOperationException("The boss dropped no trophy to put on.");
        _wardrobe.Dress(transition.Commander.Definition.Id, _catalog.GetCosmetic(trophy).Slot, trophy);
    }

    private RunSnapshot Snapshot() => _stage.Run.GetSnapshot();

    private RelicDefId Offered(int index) => TransitionSnapshots.Pending(Snapshot()).RelicChoices[index];

    // A dossier's name, which lets the pointer through to the dossier.
    private Label RelicName(int index) => RoomControls.Label(_screen, _catalog.GetRelic(Offered(index)).Name);

    private Button Button(string label, int index) => RoomControls.Button(_screen, label, index);
}
