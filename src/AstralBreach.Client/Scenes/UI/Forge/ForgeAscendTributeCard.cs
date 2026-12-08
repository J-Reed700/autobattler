using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>
/// Builds one selectable Tribute Option Card for the strip at the top of the Forge Camp's Ascend Unit tab.
/// </summary>
internal static class ForgeAscendTributeCard
{
    public static (PanelContainer Panel, Button Select) Build(
        ForgeAscendOfferModel offer,
        int optionNumber,
        Action<ForgeAscensionTributeKind> pick)
    {
        ArgumentNullException.ThrowIfNull(offer);
        ArgumentNullException.ThrowIfNull(pick);

        var card = new PanelContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            CustomMinimumSize = new Vector2(0, 88)
        };
        card.AddThemeStyleboxOverride("panel", AstralUiKit.MakeAccentCardStyle(
            AstralPalette.AccentBrass, false, AstralPalette.SurfaceElevated, 3));

        var pad = new MarginContainer();
        pad.AddThemeConstantOverride("margin_left", 12);
        pad.AddThemeConstantOverride("margin_right", 12);
        pad.AddThemeConstantOverride("margin_top", 8);
        pad.AddThemeConstantOverride("margin_bottom", 8);
        card.AddChild(pad);

        var col = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        col.AddThemeConstantOverride("separation", 4);
        pad.AddChild(col);

        Button select = AddHeaderRow(col, offer, optionNumber, pick);
        AddCostLine(col, offer.VeteranLine, AstralPalette.TextPrimary);
        AddCostLine(col, offer.ApexLine, AstralPalette.AccentBrassBright);
        return (card, select);
    }

    private static Button AddHeaderRow(
        VBoxContainer col,
        ForgeAscendOfferModel offer,
        int optionNumber,
        Action<ForgeAscensionTributeKind> pick)
    {
        var header = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        header.AddThemeConstantOverride("separation", 8);
        col.AddChild(header);

        var titleCol = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        titleCol.AddThemeConstantOverride("separation", 1);
        header.AddChild(titleCol);

        var eyebrow = new Label { Text = ForgeAscensionText.OptionEyebrow(optionNumber) };
        AstralUiKit.StyleEyebrowLabel(eyebrow, AstralPalette.AccentBrass, 9);
        titleCol.AddChild(eyebrow);

        var title = new Label { Text = offer.TributeTitle, AutowrapMode = TextServer.AutowrapMode.WordSmart };
        AstralUiKit.StyleDisplayLabel(title, 13, AstralPalette.AccentBrassBright, bold: true);
        titleCol.AddChild(title);

        ForgeAscensionTributeKind tribute = offer.Tribute;
        return ForgeListRow.AddSelect(header, () => pick(tribute));
    }

    private static void AddCostLine(VBoxContainer col, string text, Color color)
    {
        var lbl = new Label { Text = text, AutowrapMode = TextServer.AutowrapMode.WordSmart };
        AstralUiKit.StyleMonoLabel(lbl, 11, color);
        col.AddChild(lbl);
    }
}
