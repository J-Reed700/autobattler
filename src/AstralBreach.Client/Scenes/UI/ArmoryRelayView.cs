using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Armory;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Armory Relay Outpost screen offering one logistics operation across three tabs:
/// Draft Cybernetic Gear, Requisition a High-Tier Schematic, or Replicate a Card in Deck.
/// </summary>
public sealed partial class ArmoryRelayView : Control
{
    private readonly ArmoryRelayState _state = new();
    private LiveArmoryRelay? _live;

    private readonly ArtLibrary _art;

    public ArmoryRelayView(ArtLibrary art)
    {
        ArgumentNullException.ThrowIfNull(art);
        _art = art;
    }

    public event Action<ItemDefId>? ClaimGearRequested;
    public event Action<CardDefId>? ClaimCardRequested;
    public event Action<RunCardId>? ReplicateDeckCardRequested;
    public event Action? LeaveRequested;

    private LiveArmoryRelay Live => _live ?? throw new InvalidOperationException("The armory's scene has not been built yet.");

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

        _state.Refresh(snapshot, ArmoryRelayMapper.Map(snapshot.Inventory, snapshot.PhaseState.Stops.ActiveArmory, catalog));
        EnsureSceneBuilt();
        Live.Show();
    }

    private void EnsureSceneBuilt() => _live ??= new LiveArmoryRelay(_art, this, _state, Signals());

    private ArmoryRelaySignals Signals() => new(
        itemId => ClaimGearRequested?.Invoke(itemId),
        cardId => ClaimCardRequested?.Invoke(cardId),
        runCardId => ReplicateDeckCardRequested?.Invoke(runCardId),
        () => LeaveRequested?.Invoke());

    // Smoke-test seam (Diagnostics/SmokeTestDriver): each member does exactly what the matching control does.
    // Keep them working when this screen is refactored; tools/smoke.sh depends on them.

    /// <summary>Presses the leave button.</summary>
    internal void SmokeLeave() => LeaveRequested?.Invoke();
}
