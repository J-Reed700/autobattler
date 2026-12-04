using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>
/// A card that can carry gear, as a row on the armory tab: its name and slots, the items it carries, and the armed
/// module's offer, edged in brass while it offers one.
/// </summary>
internal static class ArmoryTargetRow
{
    /// <summary>Builds <paramref name="row"/>; its gear buttons raise <paramref name="signals"/>.</summary>
    public static PanelContainer Build(ArmoryTargetRowModel row, DeckViewerSignals signals)
    {
        ArgumentNullException.ThrowIfNull(row);
        CardGearModel gear = row.Gear;
        var panel = new PanelContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        panel.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(
                AstralPalette.SurfaceElevated,
                gear.Offer is not null ? AstralPalette.AccentBrass : AstralPalette.Hairline,
                cornerRadius: 3,
                borderWidth: 1,
                shadowSize: 6));

        var shell = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        shell.AddThemeConstantOverride("separation", 0);
        panel.AddChild(shell);
        shell.AddChild(AstralUiKit.CreateAccentStrip(AstralPalette.ForCardType(row.Type), 2.0f));

        var margin = new MarginContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        margin.AddThemeConstantOverride("margin_left", 12);
        margin.AddThemeConstantOverride("margin_right", 12);
        margin.AddThemeConstantOverride("margin_top", 10);
        margin.AddThemeConstantOverride("margin_bottom", 10);
        shell.AddChild(margin);

        var col = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        col.AddThemeConstantOverride("separation", 8);
        margin.AddChild(col);

        AddHeader(col, row.Name, gear.Header);
        AddGear(col, gear, signals);
        return panel;
    }

    private static void AddHeader(VBoxContainer col, string name, string slots)
    {
        var hdrRow = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        hdrRow.AddThemeConstantOverride("separation", 8);
        col.AddChild(hdrRow);

        var nameLbl = new Label
        {
            Text = name,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        AstralUiKit.StyleDisplayLabel(nameLbl, 14, AstralPalette.TextPrimary, bold: true);
        hdrRow.AddChild(nameLbl);

        var slotsLbl = new Label
        {
            Text = slots
        };
        AstralUiKit.StyleMonoLabel(slotsLbl, 10, AstralPalette.TextDim, bold: true, letterSpacing: 1);
        hdrRow.AddChild(slotsLbl);
    }

    // The items the card carries, then the armed module's offer, or OPEN SLOTS while the card carries nothing.
    private static void AddGear(VBoxContainer col, CardGearModel gear, DeckViewerSignals signals)
    {
        var gearFlow = new HFlowContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        gearFlow.AddThemeConstantOverride("h_separation", 6);
        gearFlow.AddThemeConstantOverride("v_separation", 6);
        col.AddChild(gearFlow);

        GearButtons.AddCardGear(gearFlow, gear, signals);
        if (gear.Offer is null && gear.Mounted.Count == 0)
        {
            var emptyLbl = new Label { Text = "OPEN SLOTS" };
            AstralUiKit.StyleMonoLabel(emptyLbl, 10, AstralPalette.TextDim);
            gearFlow.AddChild(emptyLbl);
        }
    }
}
