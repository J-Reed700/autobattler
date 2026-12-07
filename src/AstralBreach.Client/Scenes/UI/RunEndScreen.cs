using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.RunEnd;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Monumental studio-grade Run End debrief screen displaying Victory commendation
/// or Defeat post-mortem telemetry, tabular IBM Plex Mono stats, Final Boss Cosmetic Trophy drops,
/// recovered Relics, and expedition navigation actions.
/// </summary>
public sealed partial class RunEndScreen : Control
{
    private readonly RunEndState _state = new();
    private LiveRunEnd? _live;

    private readonly ArtLibrary _art;

    public RunEndScreen(ArtLibrary art)
    {
        ArgumentNullException.ThrowIfNull(art);
        _art = art;
    }

    public event Action? PlayAgainRequested;
    public event Action? ReturnToTitleRequested;
    public event Action<RunId>? OpenLeaderboardRequested;
    /// <summary>Asks to dress the commander in a cosmetic, or (with null) to empty its slot.</summary>
    public event Action<CommanderDefId, CosmeticSlot, CosmeticDefId?>? EquipCosmeticRequested;

    private LiveRunEnd Live => _live ?? throw new InvalidOperationException("The run end's scene has not been built yet.");

    public override void _Ready()
    {
        EnsureSceneBuilt();
        if (_state.Summarised)
        {
            Live.ShowBackdrop();
            Live.Show();
        }
    }

    /// <summary>
    /// Populates the debrief screen with final run telemetry, score/rank, and the Hero cosmetics the player owns and wears. For a lost
    /// run, the post-mortem shows <paramref name="fatalSummary"/> (null when no killing blow was recorded) and the last
    /// entries of <paramref name="fatalLog"/>.
    /// </summary>
    public void ShowSummary(
        RunSnapshot snapshot,
        IContentCatalog catalog,
        HeroCosmeticsSnapshot cosmetics,
        string? fatalSummary,
        IReadOnlyList<string> fatalLog,
        RunStandingSnapshot standing) =>
        ShowSummary(snapshot, catalog, cosmetics, fatalSummary, fatalLog, standing, []);

    /// <summary>
    /// Populates the debrief screen including newly unlocked prestige mastery cosmetics queried before recording the run.
    /// </summary>
    public void ShowSummary(
        RunSnapshot snapshot,
        IContentCatalog catalog,
        HeroCosmeticsSnapshot cosmetics,
        string? fatalSummary,
        IReadOnlyList<string> fatalLog,
        RunStandingSnapshot standing,
        IReadOnlyList<CosmeticDefId> masteryUnlocks)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(cosmetics);
        ArgumentNullException.ThrowIfNull(fatalLog);
        ArgumentNullException.ThrowIfNull(standing);
        ArgumentNullException.ThrowIfNull(masteryUnlocks);

        _state.Summarise(RunEndMapper.Map(snapshot, fatalSummary, fatalLog, standing), catalog, cosmetics, masteryUnlocks);
        EnsureSceneBuilt();
        Live.ShowBackdrop();
        Live.Show();
    }

    /// <summary>Redraws the victory trophy as the commander now wears it.</summary>
    public void RefreshHeroCosmetics(HeroCosmeticsSnapshot cosmetics)
    {
        ArgumentNullException.ThrowIfNull(cosmetics);
        _state.Dress(cosmetics);
        _live?.RefreshHeroCosmetics(cosmetics);
    }

    private void EnsureSceneBuilt() => _live ??= new LiveRunEnd(_art, this, _state, Signals());

    private RunEndSignals Signals() => new(
        () => PlayAgainRequested?.Invoke(),
        () => ReturnToTitleRequested?.Invoke(),
        () => OpenLeaderboardRequested?.Invoke(_state.Shown.Telemetry.Score.RunId),
        (commander, slot, cosmetic) => EquipCosmeticRequested?.Invoke(commander, slot, cosmetic));

    // Smoke-test seam (Diagnostics/SmokeTestDriver): each member does exactly what the matching control does.
    // Keep them working when this screen is refactored; tools/smoke.sh depends on them.

    /// <summary>Presses the return-to-title button.</summary>
    internal void SmokeReturnToTitle() => ReturnToTitleRequested?.Invoke();
}
