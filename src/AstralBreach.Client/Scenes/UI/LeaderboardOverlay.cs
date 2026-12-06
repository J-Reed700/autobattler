using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Leaderboard;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Full-featured Hall of Records overlay presenting ranked expeditions, multi-axis filters, full run dossiers,
/// commander career standings, personal milestone plaques, the Breach Depth conquest matrix, and the scoring guide.
/// </summary>
public sealed partial class LeaderboardOverlay : Control
{
    private readonly LeaderboardState _state = new();
    private readonly ArtLibrary _art;
    private LiveLeaderboard? _live;

    public LeaderboardOverlay(ArtLibrary art)
    {
        ArgumentNullException.ThrowIfNull(art);
        _art = art;
    }

    public event Action? CloseRequested;
    public event Action<CommanderDefId, BattleModeKind, ulong, int>? ReplaySeedRequested;

    private LiveLeaderboard Live => _live ?? throw new InvalidOperationException("The leaderboard's scene has not been built yet.");

    public override void _Ready() => EnsureSceneBuilt();

    public override void _UnhandledInput(InputEvent @event)
    {
        if (!IsVisibleInTree())
        {
            return;
        }

        if (@event is InputEventKey { Pressed: true, Echo: false, Keycode: Key.Escape })
        {
            GetViewport().SetInputAsHandled();
            CloseRequested?.Invoke();
            return;
        }

        if (@event is InputEventKey
            || (@event is InputEventMouseButton mb
                && mb.ButtonIndex is not (MouseButton.WheelUp or MouseButton.WheelDown or MouseButton.WheelLeft or MouseButton.WheelRight)))
        {
            GetViewport().SetInputAsHandled();
        }
    }

    /// <summary>Opens the leaderboard overlay, optionally focusing and highlighting <paramref name="highlightRunId"/>.</summary>
    public void ShowLeaderboard(MetaSnapshot meta, IContentCatalog catalog, RunId? highlightRunId)
    {
        ArgumentNullException.ThrowIfNull(meta);
        ArgumentNullException.ThrowIfNull(catalog);
        _state.Open(meta, catalog, highlightRunId);
        EnsureSceneBuilt();
        GetViewport()?.GuiReleaseFocus();
        Live.Show();
        Visible = true;
    }

    /// <summary>Updates the leaderboard's data in place when new progress arrives while open.</summary>
    public void RefreshMeta(MetaSnapshot meta, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(meta);
        ArgumentNullException.ThrowIfNull(catalog);
        if (!_state.HasData)
        {
            return;
        }

        _state.Refresh(meta, catalog);
        if (Visible)
        {
            Live.Show();
        }
    }

    private void EnsureSceneBuilt() => _live ??= new LiveLeaderboard(_art, this, _state, Signals());

    private LeaderboardSignals Signals() => new(
        new LeaderboardNavigationSignals(
            () => CloseRequested?.Invoke(),
            tab => { _state.SelectTab(tab); Live.Show(); },
            runId => { _state.InspectRun(runId); Live.Show(); },
            commanderId => { _state.FilterByCommander(commanderId); Live.Show(); },
            (commanderId, mode, seed, depth) => ReplaySeedRequested?.Invoke(commanderId, mode, seed, depth)),
        new LeaderboardQuerySignals(
            filter => { _state.UpdateFilter(filter); Live.Show(); },
            () => { _state.ResetFilters(); Live.Show(); },
            runId => { _state.SelectRun(runId); Live.Show(); },
            sort => { _state.SortCommanders(sort); Live.Show(); }));
}
