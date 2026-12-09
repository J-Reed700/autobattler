using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.MapNavigation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Act Star-Chart navigation screen. It takes the run it is shown, has <see cref="ActMapMapper"/> work out what the act
/// map shows of it, and builds that into the parts of <c>Scenes/UI/MapNavigation/</c>: the header bar, the star chart and the
/// toast over the painted act backdrop. Its events are what the player does there.
/// </summary>
public sealed partial class ActMapScreen : Control
{
    private readonly ActMapState _state = new();
    private ActMapView? _view;

    private readonly ArtLibrary _art;

    public ActMapScreen(ArtLibrary art)
    {
        ArgumentNullException.ThrowIfNull(art);
        _art = art;
    }

    public event Action<MapNodeId>? NodeSelected;
    public event Action? ViewDeckRequested;
    public event Action? ToggleModeRequested;
    public event Action? SaveAndReturnToTitleRequested;
    public event Action? AwakenActBossRequested;

    public override void _Ready()
    {
        ActMapView view = BuildUiIfNeeded();
        if (_state.HasSource)
        {
            Show(view);
        }
    }

    public void Refresh(RunSnapshot snapshot, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentNullException.ThrowIfNull(catalog);

        _state.Show(new ActMapSource(snapshot, catalog));
        Show(BuildUiIfNeeded());
    }

    public void Refresh(RunSnapshot snapshot, IContentCatalog catalog, HeroCosmeticsSnapshot cosmetics)
    {
        ArgumentNullException.ThrowIfNull(cosmetics);
        _state.SetCosmetics(cosmetics);
        Refresh(snapshot, catalog);
    }

    public void RefreshHeroCosmetics(HeroCosmeticsSnapshot cosmetics)
    {
        ArgumentNullException.ThrowIfNull(cosmetics);
        _state.SetCosmetics(cosmetics);
        if (_state.HasSource)
        {
            Show(BuildUiIfNeeded());
        }
    }

    private ActMapView BuildUiIfNeeded() => _view ??= new ActMapView(
        _art,
        this,
        new ActMapSignals(RaiseNodeSelected, RaiseViewDeck, RaiseToggleMode, RaiseSaveAndReturnToTitle, DismissToast, RaiseAwakenActBoss));

    private void Show(ActMapView view) => view.Show(ActMapMapper.Map(_state));

    private void DismissToast()
    {
        _state.DismissToast();
        _view?.HideToast();
    }

    private void RaiseNodeSelected(MapNodeId nodeId) => NodeSelected?.Invoke(nodeId);

    private void RaiseViewDeck() => ViewDeckRequested?.Invoke();

    private void RaiseToggleMode() => ToggleModeRequested?.Invoke();

    private void RaiseSaveAndReturnToTitle() => SaveAndReturnToTitleRequested?.Invoke();

    private void RaiseAwakenActBoss() => AwakenActBossRequested?.Invoke();

    // Smoke-test seams (Diagnostics/SmokeTestDriver): keep working when refactoring.
    internal void SmokeSelectNode(MapNodeId nodeId) => RaiseNodeSelected(nodeId);
    internal void SmokeToggleMode() => RaiseToggleMode();
    internal void SmokeOpenDeck() => RaiseViewDeck();
    internal void SmokeSaveAndReturnToTitle() => RaiseSaveAndReturnToTitle();
}
