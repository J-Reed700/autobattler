using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Client.Scenes.UI;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Leaderboard;

/// <summary>Scripted interaction walkthrough for <see cref="LeaderboardGoldenScene"/>.</summary>
internal sealed class LeaderboardScenario
{
    private readonly LeaderboardOverlay _overlay;
    private readonly PointerSteps _steps;
    private readonly IContentCatalog _catalog;

    public LeaderboardScenario(LeaderboardOverlay overlay, PointerSteps steps, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(overlay);
        ArgumentNullException.ThrowIfNull(steps);
        ArgumentNullException.ThrowIfNull(catalog);
        _overlay = overlay;
        _steps = steps;
        _catalog = catalog;
    }

    public IEnumerable<GoldenCue> Play() =>
        EmptyWalk().Concat(FilteringAndSorting()).Concat(TabsAndDeepLinks()).Concat(Dismissal());

    private IEnumerable<GoldenCue> EmptyWalk() => RoomSteps.InOrder(
        () => RoomSteps.Call(() => _overlay.ShowLeaderboard(LeaderboardSnapshots.Empty(_catalog), _catalog, null), "opened empty leaderboard"),
        () => _steps.Click(Button("COMMANDERS"), "empty commanders tab"),
        () => _steps.Click(Button("RECORDS & MATRIX"), "empty records and matrix tab"),
        () => _steps.Click(Button("HISTORY & GUIDE"), "empty history and scoring guide tab"),
        () => _steps.Click(Button("CLOSE"), "closed via CLOSE button"));

    private IEnumerable<GoldenCue> FilteringAndSorting()
    {
        MetaSnapshot populated = LeaderboardSnapshots.Populated(_catalog);
        return RoomSteps.InOrder(
            () => RoomSteps.Call(() => _overlay.ShowLeaderboard(populated, _catalog, LeaderboardSnapshots.SeleneRunId(populated)), "opened populated leaderboard highlighting selene D3"),
            () => _steps.Click(Button("INSPECT"), "inspected #1 vaelis run dossier"),
            () => _steps.Click(Button("SELENE"), "filtered by commander Selene"),
            () => _steps.Click(Button("ALL"), "restored all commanders"),
            () => _steps.Click(Button("BLITZ"), "filtered to Real-Time Blitz"),
            () => _steps.Click(Button("VICTORIES"), "filtered to Victories"),
            () => _steps.Click(Button("D5"), "filtered to Breach Depth 5"),
            () => _steps.Click(Button("RESET FILTERS"), "filters reset to default"),
            () => _steps.Click(Button("HULL %"), "sorted by remaining hull percentage"),
            () => _steps.Click(Button("RECENT"), "sorted by completion time"),
            () => _steps.Click(Button("SCORE"), "restored score sort"));
    }

    private IEnumerable<GoldenCue> TabsAndDeepLinks() => RoomSteps.InOrder(
        () => _steps.Click(Button("COMMANDERS"), "commanders standings tab"),
        () => _steps.Click(Button("WIN RATE"), "sorted commanders by win rate"),
        () => _steps.Click(Button("VIEW RUNS", 3), "jumped from Vexia standing card to filtered rankings"),
        () => _steps.Click(Button("RESET FILTERS"), "cleared commander filter"),
        () => _steps.Click(Button("RECORDS & MATRIX"), "records, conquest matrix, grade distribution, mode split"),
        () => _steps.Click(Button("INSPECT RUN", 1), "jumped from Deepest Victory plaque to dossier"),
        () => _steps.Click(Button("HISTORY & GUIDE"), "chronological recent history and scoring rubric"),
        () => _steps.Click(Button("INSPECT", 2), "jumped from history row to dossier"),
        () => Within(() => RoomControls.Scroll(_overlay, 1), () => RoomControls.ButtonStarting(_overlay, "LOAD SEED ", 0), "loaded selected run seed onto title screen"));

    private IEnumerable<GoldenCue> Dismissal() => RoomSteps.InOrder(
        () => RoomSteps.Call(() => _overlay.ShowLeaderboard(LeaderboardSnapshots.Populated(_catalog), _catalog, null), "reopened leaderboard"),
        () => _steps.Key(Key.Escape, "closed leaderboard via Escape"),
        () => _steps.Key(Key.Escape, "Escape after closing falls through to unhandled sentinel"));

    private IEnumerable<GoldenCue> Within(Func<ScrollContainer> scroll, Func<Control> find, string label) => RoomSteps.InOrder(
        () => scroll().GetGlobalRect().Encloses(find().GetGlobalRect())
            ? []
            : _steps.Reveal(scroll(), find(), $"scrolled into view for: {label}"),
        () => _steps.Click(find(), label));

    private Button Button(string label, int index = 0) => RoomControls.Button(_overlay, label, index);
}
