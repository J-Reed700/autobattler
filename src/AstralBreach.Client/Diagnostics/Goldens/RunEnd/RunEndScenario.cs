using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Client.Scenes.UI;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.RunEnd;

/// <summary>
/// The run-end golden's script. The screen is first seen as GameApp adds it, built and hidden, no backdrop until its summary arrives.
/// The lost run then shows three times, and each time the player leaves it, by a new expedition, by the title, and
/// through the smoke test's hook. The last showing walks through the states the seeded run can't reach quickly: other
/// battle logs, losses in the other acts, fewer relics, the other battle mode, and the run won, with the final boss's
/// trophy put on and taken off.
/// </summary>
internal sealed class RunEndScenario
{
    private const string NewExpedition = "NEW EXPEDITION";
    private const string Leaderboard = "LEADERBOARD";
    private const string ReturnToTitle = "RETURN TO TITLE";
    private const string EquipOnHero = "EQUIP ON HERO";
    private const string Equipped = "EQUIPPED ✓";
    private const int FirstAct = 1;
    private const int ThirdAct = 3;
    private const int DeeperBreach = 3;

    // In the margin left of the archive, which the screen centres: only the screen itself lies there.
    private static readonly Vector2 Backdrop = new(16, 450);

    private readonly RunEndScreen _screen;
    private readonly RoomStage _stage;
    private readonly RoomSteps _steps;
    private readonly PointerSteps _pointer;
    private readonly RoomWardrobe _wardrobe;
    private readonly LastBattleLog _log;
    private readonly IContentCatalog _catalog;
    private readonly string? _lostBlow;
    private readonly IReadOnlyList<string> _lostBlows;

    public RunEndScenario(
        RunEndScreen screen,
        RoomStage stage,
        RoomSteps steps,
        PointerSteps pointer,
        RoomWardrobe wardrobe,
        LastBattleLog log,
        IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(screen);
        ArgumentNullException.ThrowIfNull(stage);
        ArgumentNullException.ThrowIfNull(steps);
        ArgumentNullException.ThrowIfNull(pointer);
        ArgumentNullException.ThrowIfNull(wardrobe);
        ArgumentNullException.ThrowIfNull(log);
        ArgumentNullException.ThrowIfNull(catalog);
        _screen = screen;
        _stage = stage;
        _steps = steps;
        _pointer = pointer;
        _wardrobe = wardrobe;
        _log = log;
        _catalog = catalog;
        _lostBlow = log.KillingBlowSummary;
        _lostBlows = log.CommanderBlows;
    }

    public IEnumerable<GoldenCue> Play() => Showings().Concat(Logs()).Concat(Losses()).Concat(Wins());

    private IEnumerable<GoldenCue> Showings() => RoomSteps.InOrder(
        () => RoomSteps.Look("added as GameApp adds it, before any run ends: built and hidden, no backdrop until its summary arrives"),
        () => _steps.Enter("the run lost in the second act: the post-mortem of its killing blow"),
        () => _pointer.ClickAt(Backdrop, "a click on the backdrop beside the archive"),
        () => _pointer.Key(Key.Escape, "Escape, which the archive leaves alone"),
        () => _pointer.Click(Button(NewExpedition), "NEW EXPEDITION: a new run begins, the archive hidden"),
        () => _steps.Enter("the lost run shown again"),
        () => _pointer.Click(Button(ReturnToTitle), "RETURN TO TITLE: the archive hidden"),
        () => _steps.Enter("the lost run shown a third time"),
        () => RoomSteps.Call(_screen.SmokeReturnToTitle, "the smoke test's return to the title: the archive hidden"));

    private IEnumerable<GoldenCue> Logs() => RoomSteps.InOrder(
        () => _steps.Enter("the lost run shown a fourth time"),
        () => RoomSteps.Call(() => ShowWithLog(null, []), "made: a battle log with no killing blow and no blow to the commander"),
        () => RoomSteps.Call(
            () => ShowWithLog("   ", [.. _lostBlows.Take(2)]), "made: a blank killing blow and two blows to the commander"),
        () => RoomSteps.Call(() => ShowWithLog(_lostBlow, _lostBlows), "the lost battle's own log back"));

    private IEnumerable<GoldenCue> Losses() => RoomSteps.InOrder(
        () => _steps.Show(RunEndSnapshots.InAct(Snapshot(), FirstAct), "made: lost in the first act, on its backdrop"),
        () => _steps.Show(RunEndSnapshots.InAct(Snapshot(), ThirdAct), "made: lost in the third act, on its backdrop"),
        () => _steps.Show(RunEndSnapshots.NoRelics(Snapshot()), "made: no relic recovered"),
        () => _steps.Show(RunEndSnapshots.OneRelic(Snapshot()), "made: a single relic recovered"),
        () => _steps.Show(RunEndSnapshots.Blitz(Snapshot()), "made: a Real-Time Blitz run"));

    private IEnumerable<GoldenCue> Wins() => RoomSteps.InOrder(
        () => _steps.Show(RunEndSnapshots.Won(Snapshot(), Trophy()), "made: the run won, the final boss's trophy shown"),
        () => _pointer.Click(Button(EquipOnHero), "EQUIP ON HERO: the trophy worn"),
        () => _pointer.Click(Button(Equipped), "EQUIPPED: the trophy taken off"),
        () => RoomSteps.Call(PutOnTrophy, "the trophy put on from another screen: GameApp redraws it worn"),
        () => _steps.Show(
            RunEndSnapshots.AtDepth(RunEndSnapshots.Won(Snapshot(), null), DeeperBreach), "made: the run won at Breach Depth 3, no trophy"),
        () => _steps.Show(Snapshot(), "the lost run shown after the wins: the post-mortem back"),
        () => _pointer.Click(Button(Leaderboard), "LEADERBOARD: asks GameApp to open the Breach Leaderboard on this run"));

    // GameApp showing the run's end after a battle whose log differs from the lost one's.
    private void ShowWithLog(string? killingBlow, IReadOnlyList<string> blows)
    {
        _log.Keep(killingBlow, blows);
        _stage.Show(Snapshot());
    }

    // The deck viewer's equip, say: GameApp dresses the commander, then redraws every screen's cosmetics.
    private void PutOnTrophy()
    {
        CosmeticDefId trophy = Trophy();
        _wardrobe.Dress(Snapshot().Commander.Definition.Id, _catalog.GetCosmetic(trophy).Slot, trophy);
    }

    // The ordinal-first of the trophies the lost run's player collected from its fights (the walk's elite and first act's
    // boss each dropped one), which stands in for the final boss's: a fixed pick, whichever order the profile lists them in.
    private CosmeticDefId Trophy() =>
        _wardrobe.Cosmetics.UnlockedIds.OrderBy(static id => id.Value, StringComparer.Ordinal).First();

    private RunSnapshot Snapshot() => _stage.Run.GetSnapshot();

    private Button Button(string label) => RoomControls.Button(_screen, label, 0);
}
