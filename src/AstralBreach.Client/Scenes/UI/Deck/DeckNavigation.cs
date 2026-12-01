using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>The drawer's tabs, with the deck tab's filter chips at the row's far end.</summary>
internal sealed class DeckNavigation
{
    private readonly Button _deckTab;
    private readonly Button _armoryTab;
    private readonly Button _relicsTab;
    private readonly Button _wardrobeTab;
    private readonly HBoxContainer _filterBar;
    private readonly Action<DeckFilter> _selectFilter;

    /// <summary>
    /// Builds the navigation at the foot of <paramref name="column"/>; its tabs call <paramref name="selectTab"/>, and
    /// its chips <paramref name="selectFilter"/>.
    /// </summary>
    public DeckNavigation(VBoxContainer column, Action<ManifestTab> selectTab, Action<DeckFilter> selectFilter)
    {
        ArgumentNullException.ThrowIfNull(column);
        ArgumentNullException.ThrowIfNull(selectTab);
        ArgumentNullException.ThrowIfNull(selectFilter);
        _selectFilter = selectFilter;
        var navRow = new HBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        navRow.AddThemeConstantOverride("separation", 12);
        column.AddChild(navRow);

        var tabsRow = new HBoxContainer
        {
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter
        };
        tabsRow.AddThemeConstantOverride("separation", 6);
        navRow.AddChild(tabsRow);

        _deckTab = SegmentedNavButton.Create("DECK", () => selectTab(ManifestTab.Deck));
        _armoryTab = SegmentedNavButton.Create("CYBERNETIC ARMORY", () => selectTab(ManifestTab.Armory));
        _relicsTab = SegmentedNavButton.Create("RELICS", () => selectTab(ManifestTab.Relics));
        _wardrobeTab = SegmentedNavButton.Create("WARDROBE", () => selectTab(ManifestTab.Wardrobe));

        tabsRow.AddChild(_deckTab);
        tabsRow.AddChild(_armoryTab);
        tabsRow.AddChild(_relicsTab);
        tabsRow.AddChild(_wardrobeTab);

        _filterBar = AddFilterBar(navRow);
    }

    /// <summary>Labels the tabs and lights the open one, and shows the filter chips when the deck tab is open.</summary>
    public void Show(ManifestTabsModel tabs, FilterBarModel filters)
    {
        ArgumentNullException.ThrowIfNull(tabs);
        ArgumentNullException.ThrowIfNull(filters);
        ShowTab(_deckTab, tabs.Deck, tabs.Open == ManifestTab.Deck, AstralPalette.AccentBrass);
        ShowTab(_armoryTab, tabs.Armory, tabs.Open == ManifestTab.Armory, AstralPalette.AccentBrass);
        ShowTab(_relicsTab, tabs.Relics, tabs.Open == ManifestTab.Relics, AstralPalette.AccentBrass);
        ShowTab(_wardrobeTab, tabs.Wardrobe, tabs.Open == ManifestTab.Wardrobe, AstralPalette.EclipseViolet);

        NodeChildren.Clear(_filterBar);
        _filterBar.Visible = filters.Shown;
        foreach (FilterChipModel chip in filters.Chips)
        {
            DeckFilter filter = chip.Filter;
            Button chipButton = SegmentedNavButton.Create(chip.Label, () => _selectFilter(filter));
            chipButton.CustomMinimumSize = new Vector2(0f, 30f);
            AstralUiKit.ApplySegmentedState(chipButton, chip.Active, AstralPalette.AccentBrass);
            _filterBar.AddChild(chipButton);
        }
    }

    // A spacer pushes the chips to the row's far end.
    private static HBoxContainer AddFilterBar(HBoxContainer navRow)
    {
        var spacer = new Control
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        navRow.AddChild(spacer);

        var filterBar = new HBoxContainer
        {
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter
        };
        filterBar.AddThemeConstantOverride("separation", 6);
        navRow.AddChild(filterBar);
        return filterBar;
    }

    private static void ShowTab(Button tab, string label, bool open, Color accent)
    {
        tab.Text = label;
        AstralUiKit.ApplySegmentedState(tab, open, accent);
    }
}
