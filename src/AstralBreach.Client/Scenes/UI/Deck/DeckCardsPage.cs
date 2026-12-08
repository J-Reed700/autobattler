using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>The deck tab's page: the tiles of the cards the filter admits, four to a row.</summary>
internal static class DeckCardsPage
{
    /// <summary>Builds the page into <paramref name="host"/>; the tiles' gear buttons raise <paramref name="signals"/>.</summary>
    public static void Build(ArtLibrary art, VBoxContainer host, IReadOnlyList<DeckCardTileModel> tiles, DeckViewerSignals signals)
    {
        ArgumentNullException.ThrowIfNull(host);
        ArgumentNullException.ThrowIfNull(tiles);
        if (tiles.Count == 0)
        {
            host.AddChild(DeckEmptyTray.Build("No cards match the active filter."));
            return;
        }

        var grid = new GridContainer
        {
            Columns = 5,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        grid.AddThemeConstantOverride("h_separation", 10);
        grid.AddThemeConstantOverride("v_separation", 10);
        host.AddChild(grid);

        foreach (DeckCardTileModel tile in tiles)
        {
            grid.AddChild(DeckCardTile.Build(art, tile, signals));
        }
    }
}
