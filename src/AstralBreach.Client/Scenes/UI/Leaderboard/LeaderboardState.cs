using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Leaderboard;

/// <summary>Holds the live leaderboard snapshot, active tab, filter/sort criteria, and inspected run ID.</summary>
internal sealed class LeaderboardState
{
    private MetaSnapshot? _meta;
    private IContentCatalog? _catalog;

    public bool HasData => _meta is not null && _catalog is not null;

    public MetaSnapshot Meta =>
        _meta ?? throw new InvalidOperationException("Leaderboard has not been given meta progression yet.");

    public IContentCatalog Catalog =>
        _catalog ?? throw new InvalidOperationException("Leaderboard has not been given the content catalog yet.");

    public LeaderboardTab Tab { get; private set; } = LeaderboardTab.Rankings;

    public LeaderboardFilter Filter { get; private set; } = LeaderboardFilter.Default;

    public LeaderboardCommanderSortKind CommanderSort { get; private set; } = LeaderboardCommanderSortKind.BestScore;

    public RunId? SelectedRunId { get; private set; }

    public RunId? HighlightedRunId { get; private set; }

    /// <summary>Opens the leaderboard on the Rankings tab with optional highlighted run selected.</summary>
    public void Open(MetaSnapshot meta, IContentCatalog catalog, RunId? highlightRunId)
    {
        ArgumentNullException.ThrowIfNull(meta);
        ArgumentNullException.ThrowIfNull(catalog);
        _meta = meta;
        _catalog = catalog;
        Tab = LeaderboardTab.Rankings;
        Filter = LeaderboardFilter.Default;
        CommanderSort = LeaderboardCommanderSortKind.BestScore;
        HighlightedRunId = highlightRunId;
        SelectedRunId = ResolveInitialSelection(meta, highlightRunId);
    }

    /// <summary>Refreshes snapshot data while preserving current tab, filter, and valid selection.</summary>
    public void Refresh(MetaSnapshot meta, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(meta);
        ArgumentNullException.ThrowIfNull(catalog);
        _meta = meta;
        _catalog = catalog;
        EnsureValidSelection();
    }

    public void SelectTab(LeaderboardTab tab) => Tab = tab;

    public void UpdateFilter(LeaderboardFilter filter)
    {
        ArgumentNullException.ThrowIfNull(filter);
        Filter = filter;
        EnsureValidSelection();
    }

    public void ResetFilters()
    {
        Filter = LeaderboardFilter.Default;
        EnsureValidSelection();
    }

    public void SelectRun(RunId runId) => SelectedRunId = runId;

    public void SortCommanders(LeaderboardCommanderSortKind sort) => CommanderSort = sort;

    /// <summary>Switches to Rankings filtered to <paramref name="commanderId"/>.</summary>
    public void FilterByCommander(CommanderDefId commanderId)
    {
        Tab = LeaderboardTab.Rankings;
        Filter = LeaderboardFilter.Default with { Commander = commanderId };
        IReadOnlyList<LeaderboardEntrySnapshot> filtered = FilteredEntries();
        SelectedRunId = filtered.Count > 0 ? filtered[0].Run.Settings.RunId : null;
    }

    /// <summary>Switches to Rankings and selects <paramref name="runId"/>, clearing filters if needed so it stays visible.</summary>
    public void InspectRun(RunId runId)
    {
        Tab = LeaderboardTab.Rankings;
        IReadOnlyList<LeaderboardEntrySnapshot> visible = FilteredEntries();
        if (visible.All(entry => entry.Run.Settings.RunId != runId))
        {
            Filter = LeaderboardFilter.Default;
        }

        SelectedRunId = runId;
    }

    public IReadOnlyList<LeaderboardEntrySnapshot> FilteredEntries() =>
        LeaderboardFilterEngine.FilterAndSort(Meta.Leaderboard, Filter);

    public IReadOnlyList<CommanderStandingSnapshot> SortedCommanders() =>
        LeaderboardFilterEngine.SortCommanders(Meta.CommanderStandings, CommanderSort);

    /// <summary>Resolves the currently selected run from Leaderboard or RecentRuns, along with its optional overall rank.</summary>
    public (RunHistorySnapshot Run, int? OverallRank)? ResolveSelectedRun()
    {
        if (SelectedRunId is not { } runId)
        {
            return null;
        }

        LeaderboardEntrySnapshot? ranked = Meta.Leaderboard.FirstOrDefault(entry => entry.Run.Settings.RunId == runId);
        if (ranked is not null)
        {
            return (ranked.Run, ranked.OverallRank);
        }

        RunHistorySnapshot? recent = Meta.RecentRuns.FirstOrDefault(run => run.Settings.RunId == runId);
        return recent is not null
            ? (recent, null)
            : throw new InvalidOperationException($"Selected run '{runId}' was not found in the leaderboard or recent runs.");
    }

    private void EnsureValidSelection()
    {
        IReadOnlyList<LeaderboardEntrySnapshot> filtered = FilteredEntries();
        if (SelectedRunId is { } selected
            && (filtered.Any(entry => entry.Run.Settings.RunId == selected)
                || Meta.RecentRuns.Any(run => run.Settings.RunId == selected)))
        {
            return;
        }

        SelectedRunId = filtered.Count > 0 ? filtered[0].Run.Settings.RunId : null;
    }

    private static RunId? ResolveInitialSelection(MetaSnapshot meta, RunId? highlightRunId)
    {
        if (highlightRunId is { } target
            && (meta.Leaderboard.Any(entry => entry.Run.Settings.RunId == target)
                || meta.RecentRuns.Any(run => run.Settings.RunId == target)))
        {
            return target;
        }

        return meta.Leaderboard.Count > 0 ? meta.Leaderboard[0].Run.Settings.RunId : null;
    }
}
