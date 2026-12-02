using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Vault;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Mid-Act Reliquary Vault screen presenting three mutually exclusive spoils:
/// Cybernetic Gear, an Ancient Relic, or a Salvage &amp; Schematic Calibration cache.
/// </summary>
public sealed partial class ReliquaryVaultView : Control
{
    private readonly ReliquaryVaultState _state = new();
    private LiveReliquaryVault? _live;

    private readonly ArtLibrary _art;

    public ReliquaryVaultView(ArtLibrary art)
    {
        ArgumentNullException.ThrowIfNull(art);
        _art = art;
    }

    public event Action? ClaimItemRequested;
    public event Action? ClaimRelicRequested;
    public event Action? ClaimSalvageCacheRequested;

    private LiveReliquaryVault Live => _live ?? throw new InvalidOperationException("The reliquary vault's scene has not been built yet.");

    public override void _Ready()
    {
        EnsureSceneBuilt();
        if (_state.Refreshed)
        {
            Live.Show();
        }
    }

    public void Refresh(RunSnapshot snapshot, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentNullException.ThrowIfNull(catalog);

        _state.Refresh(snapshot, ReliquaryVaultMapper.Map(snapshot, catalog));
        EnsureSceneBuilt();
        Live.Show();
    }

    private void EnsureSceneBuilt() => _live ??= new LiveReliquaryVault(_art, this, _state, Signals());

    private ReliquaryVaultSignals Signals() => new(
        () => ClaimItemRequested?.Invoke(),
        () => ClaimRelicRequested?.Invoke(),
        () => ClaimSalvageCacheRequested?.Invoke());

    // Smoke-test seam (Diagnostics/SmokeTestDriver): each member does exactly what the matching control does.
    // Keep them working when this screen is refactored; tools/smoke.sh depends on them.

    /// <summary>Presses the salvage cache's extract button.</summary>
    internal void SmokeClaimSalvageCache() => ClaimSalvageCacheRequested?.Invoke();
}
