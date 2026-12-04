using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>
/// The deck viewer's built scene: the drawer's header, navigation and armed module's bar, over the open tab's page. It
/// shows what the viewer's state holds, and turns the player's picks into the state's tab, filter and armed module,
/// and into the viewer's signals.
/// </summary>
internal sealed class LiveDeckViewer
{
    private readonly ArtLibrary _art;
    private readonly DeckViewerState _state;
    private readonly DeckViewerSignals _signals;
    private readonly DeckViewerHeader _header;
    private readonly DeckNavigation _navigation;
    private readonly ArmedModuleBar _armed;
    private readonly VBoxContainer _pageHost;

    /// <summary>Builds the viewer's scene into <paramref name="overlay"/>, showing nothing yet.</summary>
    public LiveDeckViewer(ArtLibrary art, Control overlay, DeckViewerState state, DeckViewerSignals signals)
    {
        _art = art;
        ArgumentNullException.ThrowIfNull(overlay);
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(signals);
        _state = state;
        _signals = signals;
        VBoxContainer column = DeckViewerFrame.Build(overlay);
        _header = new DeckViewerHeader(column, signals.Close);
        _navigation = new DeckNavigation(column, SelectTab, SelectFilter);
        _armed = new ArmedModuleBar(column, Disarm);
        _pageHost = DeckViewerFrame.AddPageHost(column);
    }

    /// <summary>Shows what the state holds, on its open tab.</summary>
    public void Show()
    {
        DeckViewerModel viewer = DeckViewerMapper.Map(_state);
        _header.Show(viewer.Summary, viewer.InBattle);
        _navigation.Show(viewer.Tabs, viewer.Filters);
        _armed.Show(viewer.ArmedReadout);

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
                WardrobePage.Build(_pageHost, WardrobePageMapper.Map(_state.Source), _signals.DressCommander);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(_state.Tab), _state.Tab, "Unsupported manifest tab.");
        }
    }

    // A tab or filter picked before the viewer has been shown anything is kept for when it is.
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
