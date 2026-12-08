using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>The upgrade tab's page: a grid of the deck cards that can still take an upgrade, over its confirm bar.</summary>
internal sealed class ForgeUpgradePage
{
    private readonly ArtLibrary _art;
    private readonly Action<RunCardId> _pick;
    private readonly Label _empty;
    private readonly GridContainer _grid;
    private readonly ForgePicks<RunCardId> _picks = new();
    private readonly ForgeConfirmBar _confirm;

    /// <summary>
    /// Builds the page into <paramref name="workspace"/> as the upgrade tab's. A tile's SELECT calls
    /// <paramref name="pick"/> with its card's run card id, and UPGRADE SCHEMATIC calls <paramref name="apply"/>.
    /// </summary>
    public ForgeUpgradePage(ArtLibrary art, Control workspace, SegmentedTabs<ForgeTab> tabs, Action<RunCardId> pick, Action apply)
    {
        _art = art;
        ArgumentNullException.ThrowIfNull(workspace);
        ArgumentNullException.ThrowIfNull(tabs);
        ArgumentNullException.ThrowIfNull(pick);
        _pick = pick;
        var col = new VBoxContainer();
        col.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        col.AddThemeConstantOverride("separation", 12);
        workspace.AddChild(col);
        tabs.AddPage(ForgeTab.Upgrade, col);

        var hdr = new Label
        {
            Text = "SELECT AN UNUPGRADED SCHEMATIC TO UPGRADE",
            HorizontalAlignment = HorizontalAlignment.Left
        };
        AstralUiKit.StyleEyebrowLabel(hdr, AstralPalette.TextSecondary, 10);
        col.AddChild(hdr);

        _empty = new Label
        {
            Text = "All cards in your deck are already upgraded.",
            HorizontalAlignment = HorizontalAlignment.Center,
            Visible = false
        };
        AstralUiKit.StyleBodyLabel(_empty, 14, AstralPalette.TextMuted);
        col.AddChild(_empty);

        _grid = AddGrid(col);
        _confirm = new ForgeConfirmBar(col, ForgeSelectionText.UpgradeWaiting, "UPGRADE SCHEMATIC", apply);
    }

    /// <summary>Lists <paramref name="tiles"/>, none of them picked yet.</summary>
    public void Show(IReadOnlyList<ForgeUpgradeTileModel> tiles)
    {
        ArgumentNullException.ThrowIfNull(tiles);
        NodeChildren.Clear(_grid);
        _picks.Clear();
        _empty.Visible = tiles.Count == 0;
        foreach (ForgeUpgradeTileModel tile in tiles)
        {
            (PanelContainer panel, Button select) = ForgeUpgradeTile.Build(_art, tile, _pick);
            _grid.AddChild(panel);
            _picks.Add(tile.Card.RunCardId, panel, select);
        }
    }

    /// <summary>Restyles the tiles for the card picked to upgrade in <paramref name="selection"/>.</summary>
    public void ShowPicks(ForgeSelection selection, ForgeConfirmModel confirm)
    {
        ArgumentNullException.ThrowIfNull(selection);
        _picks.Show(key => key == selection.UpgradeCard);
        _confirm.Show(confirm);
    }

    private static GridContainer AddGrid(VBoxContainer col)
    {
        var scroll = new ScrollContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            VerticalScrollMode = ScrollContainer.ScrollMode.Auto
        };
        col.AddChild(scroll);

        var grid = new GridContainer
        {
            Columns = 5,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        grid.AddThemeConstantOverride("h_separation", 10);
        grid.AddThemeConstantOverride("v_separation", 10);
        scroll.AddChild(grid);
        return grid;
    }
}
