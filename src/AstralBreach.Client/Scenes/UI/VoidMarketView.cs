using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Market;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Void Market merchant screen with Card offers, Cybernetic Gear offers, Astral Relic offers,
/// inline Card Purge deck picker, clickable GlossaryRichText descriptions, and Salvage affordability enforcement.
/// </summary>
public sealed partial class VoidMarketView : Control
{
    private readonly VoidMarketState _state = new();
    private LiveVoidMarket? _live;

    private readonly ArtLibrary _art;

    public VoidMarketView(ArtLibrary art)
    {
        ArgumentNullException.ThrowIfNull(art);
        _art = art;
    }

    public event Action<int>? BuyCardRequested;
    public event Action<int>? BuyItemRequested;
    public event Action<int>? BuyRelicRequested;
    public event Action<RunCardId>? RemoveCardRequested;
    public event Action? RerollShopRequested;
    public event Action? LeaveShopRequested;

    private LiveVoidMarket Live => _live ?? throw new InvalidOperationException("The market's scene has not been built yet.");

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

        _state.Refresh(VoidMarketMapper.Map(snapshot.Commander, snapshot.Inventory, snapshot.PhaseState.Stops.ActiveShop, catalog));
        EnsureSceneBuilt();
        Live.Show();
    }

    private void EnsureSceneBuilt() => _live ??= new LiveVoidMarket(_art, this, _state, Signals());

    private VoidMarketSignals Signals() => new(
        offerIndex => BuyCardRequested?.Invoke(offerIndex),
        offerIndex => BuyItemRequested?.Invoke(offerIndex),
        offerIndex => BuyRelicRequested?.Invoke(offerIndex),
        runCardId => RemoveCardRequested?.Invoke(runCardId),
        () => RerollShopRequested?.Invoke(),
        Leave);

    // Leaving shuts the deck picker for the next visit. It stays on screen until the next refresh, which shows it shut.
    private void Leave()
    {
        _state.ClosePicker();
        LeaveShopRequested?.Invoke();
    }

    // Smoke-test seam (Diagnostics/SmokeTestDriver): each member does exactly what the matching control does.
    // Keep them working when this screen is refactored; tools/smoke.sh depends on them.

    /// <summary>Presses LEAVE MARKET.</summary>
    internal void SmokeLeave() => Leave();
}
