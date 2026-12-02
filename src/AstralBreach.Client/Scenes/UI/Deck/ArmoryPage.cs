using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>
/// The armory tab's page: the commander's gear, the stash's modules, and the gear slots of the deck's cards that can
/// carry gear.
/// </summary>
internal static class ArmoryPage
{
    /// <summary>
    /// Builds the page into <paramref name="host"/>; a stash module's button calls <paramref name="toggle"/>, and the
    /// gear buttons raise <paramref name="signals"/>.
    /// </summary>
    public static void Build(ArtLibrary art, VBoxContainer host, ArmoryPageModel page, DeckViewerSignals signals, Action<StashPick> toggle)
    {
        ArgumentNullException.ThrowIfNull(host);
        ArgumentNullException.ThrowIfNull(page);

        // Commander Loadout Panel
        host.AddChild(ArmoryCommanderPanel.Build(art, page.Commander, signals));

        // Cybernetic Gear Stash Section
        AddStash(host, page.Stash, toggle);

        // Direct Unit / Banner Loadout Table inside Armory Tab
        if (page.Deployables is { } deployables)
        {
            AddDeployables(host, deployables, signals);
        }
    }

    private static void AddStash(VBoxContainer host, ArmoryStashModel stash, Action<StashPick> toggle)
    {
        var stashHeaderRow = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        stashHeaderRow.AddThemeConstantOverride("separation", 12);
        host.AddChild(stashHeaderRow);

        var stashTitle = new Label
        {
            Text = stash.Title,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        AstralUiKit.StyleMonoLabel(stashTitle, 11, AstralPalette.TextSecondary, bold: true, letterSpacing: 2);
        stashHeaderRow.AddChild(stashTitle);

        var stashHint = new Label { Text = stash.Hint };
        AstralUiKit.StyleMonoLabel(
            stashHint,
            10,
            stash.Armed ? AstralPalette.AccentBrass : AstralPalette.TextDim,
            bold: true,
            letterSpacing: 1);
        stashHeaderRow.AddChild(stashHint);

        if (stash.Modules.Count == 0)
        {
            host.AddChild(DeckEmptyTray.Build("No unequipped cybernetic gear in stash. Loot modules from Elite encounters and Void Markets."));
            return;
        }

        GridContainer stashGrid = AddGrid(host, columns: 3, verticalSeparation: 12);
        foreach (StashModuleModel module in stash.Modules)
        {
            stashGrid.AddChild(StashModuleCard.Build(module, toggle));
        }
    }

    private static void AddDeployables(VBoxContainer host, ArmoryDeployablesModel deployables, DeckViewerSignals signals)
    {
        var unitsHdr = new Label
        {
            Text = deployables.Title
        };
        AstralUiKit.StyleMonoLabel(unitsHdr, 11, AstralPalette.TextSecondary, bold: true, letterSpacing: 2);
        host.AddChild(unitsHdr);

        GridContainer targetsGrid = AddGrid(host, columns: 2, verticalSeparation: 10);
        foreach (ArmoryTargetRowModel row in deployables.Rows)
        {
            targetsGrid.AddChild(ArmoryTargetRow.Build(row, signals));
        }
    }

    private static GridContainer AddGrid(VBoxContainer host, int columns, int verticalSeparation)
    {
        var grid = new GridContainer
        {
            Columns = columns,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        grid.AddThemeConstantOverride("h_separation", 12);
        grid.AddThemeConstantOverride("v_separation", verticalSeparation);
        host.AddChild(grid);
        return grid;
    }
}
