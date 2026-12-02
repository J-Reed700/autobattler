using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>The relics tab's page: the run's relics, three to a row.</summary>
internal static class RelicsPage
{
    /// <summary>Builds the page into <paramref name="host"/>.</summary>
    public static void Build(ArtLibrary art, VBoxContainer host, IReadOnlyList<RelicCardModel> relics)
    {
        ArgumentNullException.ThrowIfNull(host);
        ArgumentNullException.ThrowIfNull(relics);
        if (relics.Count == 0)
        {
            host.AddChild(DeckEmptyTray.Build("No relics recovered yet during this expedition."));
            return;
        }

        var grid = new GridContainer
        {
            Columns = 3,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        grid.AddThemeConstantOverride("h_separation", 12);
        grid.AddThemeConstantOverride("v_separation", 12);
        host.AddChild(grid);

        foreach (RelicCardModel relic in relics)
        {
            grid.AddChild(DeckRelicCard.Build(art, relic));
        }
    }
}
