using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>
/// The wardrobe tab's page: a header naming the commander and what it wears in each slot, then each slot's shelf of
/// cosmetics, two to a row.
/// </summary>
internal static class WardrobePage
{
    /// <summary>Builds the page into <paramref name="host"/>; a cosmetic's button calls <paramref name="dress"/>.</summary>
    public static void Build(
        VBoxContainer host,
        WardrobePageModel wardrobe,
        Action<CommanderDefId, CosmeticSlot, CosmeticDefId?> dress)
    {
        ArgumentNullException.ThrowIfNull(host);
        ArgumentNullException.ThrowIfNull(wardrobe);
        ArgumentNullException.ThrowIfNull(dress);
        AddHeader(host, wardrobe);

        foreach (WardrobeShelfModel shelf in wardrobe.Shelves)
        {
            var slotHdr = new Label { Text = shelf.Header };
            AstralUiKit.StyleMonoLabel(slotHdr, 11, AstralPalette.AccentBrass, bold: true, letterSpacing: 2);
            host.AddChild(slotHdr);

            var grid = new GridContainer { Columns = 2, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
            grid.AddThemeConstantOverride("h_separation", 10);
            grid.AddThemeConstantOverride("v_separation", 10);
            host.AddChild(grid);

            foreach (CosmeticCardModel trophy in shelf.Trophies)
            {
                CosmeticCard.Add(grid, trophy, request => dress(wardrobe.Commander, trophy.Slot, request));
            }
        }
    }

    private static void AddHeader(VBoxContainer host, WardrobePageModel wardrobe)
    {
        var headerTray = new PanelContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        headerTray.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeInsetTrayStyle(AstralPalette.EclipseViolet, cornerRadius: 2));
        host.AddChild(headerTray);

        var hdrMargin = new MarginContainer();
        hdrMargin.AddThemeConstantOverride("margin_left", 16);
        hdrMargin.AddThemeConstantOverride("margin_right", 16);
        hdrMargin.AddThemeConstantOverride("margin_top", 12);
        hdrMargin.AddThemeConstantOverride("margin_bottom", 12);
        headerTray.AddChild(hdrMargin);

        var hdrRow = new HBoxContainer();
        hdrRow.AddThemeConstantOverride("separation", 16);
        hdrMargin.AddChild(hdrRow);

        AddTitle(hdrRow, wardrobe.Title);
        foreach (WornCellModel worn in wardrobe.Worn)
        {
            hdrRow.AddChild(AstralUiKit.CreateTelemetryCell(
                worn.Slot,
                worn.Worn,
                out _,
                worn.IsWorn ? AstralPalette.AccentBrass : AstralPalette.TextMuted,
                valueFontSize: 12));
        }
    }

    private static void AddTitle(HBoxContainer hdrRow, string title)
    {
        var infoCol = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        infoCol.AddThemeConstantOverride("separation", 4);
        hdrRow.AddChild(infoCol);

        var titleLbl = new Label { Text = title };
        AstralUiKit.StyleDisplayLabel(titleLbl, 16, AstralPalette.TextPrimary, bold: true);
        infoCol.AddChild(titleLbl);

        var subLbl = new Label
        {
            Text = "Pure visual trophies earned on top of Elite & Boss rewards. Zero combat stats — updates your 3D Commander standee live."
        };
        AstralUiKit.StyleBodyLabel(subLbl, 12, AstralPalette.TextSecondary);
        infoCol.AddChild(subLbl);
    }
}
