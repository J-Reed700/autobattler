using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>
/// The deck viewer's built scene: the drawer's header, navigation and armed module's bar, over the open tab's page and
/// optional side-by-side 3D/2D Wardrobe preview.
/// </summary>
internal sealed class LiveDeckViewer
{
    private readonly ArtLibrary _art;
    private readonly Control _overlay;
    private readonly DeckViewerState _state;
    private readonly DeckViewerSignals _signals;
    private readonly DeckViewerHeader _header;
    private readonly DeckNavigation _navigation;
    private readonly ArmedModuleBar _armed;
    private readonly HBoxContainer _bodyRow;
    private readonly VBoxContainer _pageHost;
    private HeroWardrobePreview? _wardrobePreview;

    /// <summary>Builds the viewer's scene into <paramref name="overlay"/>, showing nothing yet.</summary>
    public LiveDeckViewer(ArtLibrary art, Control overlay, DeckViewerState state, DeckViewerSignals signals)
    {
        ArgumentNullException.ThrowIfNull(art);
        ArgumentNullException.ThrowIfNull(overlay);
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(signals);
        _art = art;
        _overlay = overlay;
        _state = state;
        _signals = signals;
        VBoxContainer column = DeckViewerFrame.Build(overlay);
        _header = new DeckViewerHeader(column, signals.Close);
        _navigation = new DeckNavigation(column, SelectTab, SelectFilter);
        _armed = new ArmedModuleBar(column, Disarm);
        (_bodyRow, _pageHost) = DeckViewerFrame.AddPageHost(column);
    }

    /// <summary>Shows what the state holds, on its open tab.</summary>
    public void Show()
    {
        DeckViewerModel viewer = DeckViewerMapper.Map(_state);
        _header.Show(viewer.Summary, viewer.InBattle);
        _navigation.Show(viewer.Tabs, viewer.Filters);
        _armed.Show(viewer.ArmedReadout);

        SyncWardrobePreview();
        NodeChildren.Clear(_pageHost);
        switch (_state.Tab)
        {
            case ManifestTab.Deck:
                DeckCardsPage.Build(_art, _pageHost, DeckCardsMapper.Map(_state), _signals);
                break;
            case ManifestTab.Armory:
                ArmoryPage.Build(_art, _pageHost, ArmoryPageMapper.Map(_state), _signals, Toggle);
                break;
            case ManifestTab.Relics:
                RelicsPage.Build(_art, _pageHost, RelicsPageMapper.Map(_state.Source.Run.Inventory.Relics));
                break;
            case ManifestTab.Wardrobe:
                WardrobePage.Build(_pageHost, WardrobePageMapper.Map(_state.Source, _state.IsCosmeticNew), _signals.DressCommander, OnWardrobeHover);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(_state.Tab), _state.Tab, "Unsupported manifest tab.");
        }
    }

    /// <summary>Updates the 3D Wardrobe preview active state when the overlay opens or closes.</summary>
    public void SetPreviewActive(bool active)
    {
        if (!active)
        {
            _wardrobePreview?.PreviewCosmetic(null, unlocked: false);
        }

        _wardrobePreview?.SetActive(active && _state.Tab == ManifestTab.Wardrobe);
    }

    private void SyncWardrobePreview()
    {
        bool onWardrobe = _state.Tab == ManifestTab.Wardrobe;
        if (!onWardrobe)
        {
            if (_wardrobePreview is not null)
            {
                _wardrobePreview.Visible = false;
                _wardrobePreview.PreviewCosmetic(null, unlocked: false);
                _wardrobePreview.SetActive(false);
            }

            return;
        }

        DeckViewerSource source = _state.Source;
        CommanderDefinition commander = source.Run.Commander.Definition;
        if (_wardrobePreview is null)
        {
            _wardrobePreview = new HeroWardrobePreview(_art, source.Catalog) { Name = "WardrobePreview" };
            _bodyRow.AddChild(_wardrobePreview);
            _bodyRow.MoveChild(_wardrobePreview, 0);
        }

        _wardrobePreview.Visible = true;
        _wardrobePreview.ShowCommander(
            commander,
            CommanderCosmeticLook.From(source.Cosmetics, commander.Id, source.Catalog),
            source.Catalog);
        _wardrobePreview.SetActive(_overlay.Visible);
    }

    private void OnWardrobeHover(CosmeticDefId id, bool entered)
    {
        if (entered && _state.HasSource)
        {
            DeckViewerSource source = _state.Source;
            _wardrobePreview?.PreviewCosmetic(source.Catalog.GetCosmetic(id), source.Cosmetics.IsUnlocked(id));
        }
        else
        {
            _wardrobePreview?.PreviewCosmetic(null, unlocked: false);
        }
    }

    private void SelectTab(ManifestTab tab)
    {
        if (_state.Tab == tab)
        {
            return;
        }

        _state.Select(tab);
        if (_state.HasSource)
        {
            Show();
        }
    }

    private void SelectFilter(DeckFilter filter)
    {
        if (_state.Filter == filter)
        {
            return;
        }

        _state.Select(filter);
        if (_state.HasSource)
        {
            Show();
        }
    }

    private void Toggle(StashPick pick)
    {
        _state.Selection.Toggle(pick);
        Show();
    }

    private void Disarm()
    {
        _state.Selection.Clear();
        Show();
    }
}
