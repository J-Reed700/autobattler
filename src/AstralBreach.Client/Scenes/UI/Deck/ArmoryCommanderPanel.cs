using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>
/// The commander's panel atop the armory tab: its portrait, name and slots, the items it carries, and the armed
/// module's offer.
/// </summary>
internal static class ArmoryCommanderPanel
{
    /// <summary>Builds <paramref name="commander"/>'s panel; its gear buttons raise <paramref name="signals"/>.</summary>
    public static PanelContainer Build(ArtLibrary art, ArmoryCommanderModel commander, DeckViewerSignals signals)
    {
        ArgumentNullException.ThrowIfNull(commander);
        ArgumentNullException.ThrowIfNull(signals);
        var panel = new PanelContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        panel.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(AstralPalette.SurfaceElevated, AstralPalette.Hairline, 3, 1, 8));

        var shell = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        shell.AddThemeConstantOverride("separation", 0);
        panel.AddChild(shell);
        shell.AddChild(AstralUiKit.CreateAccentStrip(AstralPalette.AccentBrass, 2.0f));

        var margin = new MarginContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        margin.AddThemeConstantOverride("margin_left", 16);
        margin.AddThemeConstantOverride("margin_right", 16);
        margin.AddThemeConstantOverride("margin_top", 12);
        margin.AddThemeConstantOverride("margin_bottom", 12);
        shell.AddChild(margin);

        var row = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        row.AddThemeConstantOverride("separation", 16);
        margin.AddChild(row);

        AddPortrait(art, row, commander);
        AddInfo(row, commander, signals);
        return panel;
    }

    // The commander's portrait, or its initial where the art has no portrait.
    private static void AddPortrait(ArtLibrary art, HBoxContainer row, ArmoryCommanderModel commander)
    {
        var portraitFrame = new PanelContainer
        {
            CustomMinimumSize = new Vector2(68f, 68f),
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter
        };
        portraitFrame.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeInsetTrayStyle(AstralPalette.HairlineStrong, cornerRadius: 2));
        row.AddChild(portraitFrame);

        var portraitPad = new MarginContainer();
        portraitPad.AddThemeConstantOverride("margin_left", 4);
        portraitPad.AddThemeConstantOverride("margin_right", 4);
        portraitPad.AddThemeConstantOverride("margin_top", 4);
        portraitPad.AddThemeConstantOverride("margin_bottom", 4);
        portraitFrame.AddChild(portraitPad);

        Texture2D? portrait = art.GetUnitPortrait(commander.Portrait);
        if (portrait is not null)
        {
            portraitPad.AddChild(new TextureRect
            {
                Texture = portrait,
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered
            });
            return;
        }

        var initialLbl = new Label
        {
            Text = commander.Initial,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        AstralUiKit.StyleDisplayLabel(initialLbl, 24, AstralPalette.AccentBrass, bold: true);
        portraitPad.AddChild(initialLbl);
    }

    private static void AddInfo(HBoxContainer row, ArmoryCommanderModel commander, DeckViewerSignals signals)
    {
        var infoCol = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter
        };
        infoCol.AddThemeConstantOverride("separation", 6);
        row.AddChild(infoCol);

        var hdrRow = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        hdrRow.AddThemeConstantOverride("separation", 10);
        infoCol.AddChild(hdrRow);

        var nameLbl = new Label
        {
            Text = commander.Name,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        AstralUiKit.StyleDisplayLabel(nameLbl, 16, AstralPalette.TextPrimary, bold: true);
        hdrRow.AddChild(nameLbl);

        var slotCountLbl = new Label
        {
            Text = commander.Slots,
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter
        };
        AstralUiKit.StyleMonoLabel(slotCountLbl, 11, AstralPalette.AccentBrass, bold: true, letterSpacing: 1);
        hdrRow.AddChild(slotCountLbl);

        AddSlots(infoCol, commander, signals);
    }

    // The items the commander carries, then the armed module's offer, or a note while the commander carries nothing.
    private static void AddSlots(VBoxContainer infoCol, ArmoryCommanderModel commander, DeckViewerSignals signals)
    {
        var slotsFlow = new HFlowContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        slotsFlow.AddThemeConstantOverride("h_separation", 8);
        slotsFlow.AddThemeConstantOverride("v_separation", 6);
        infoCol.AddChild(slotsFlow);

        foreach (MountedModuleModel module in commander.Mounted)
        {
            slotsFlow.AddChild(GearButtons.Mounted(module, () => signals.UnequipFromCommander(module.Item)));
        }

        if (commander.Offer is { } offer)
        {
            slotsFlow.AddChild(GearButtons.Offer("+ EQUIP TO COMMANDER", offer, () => signals.EquipOnCommander(offer.Item)));
        }
        else if (commander.Mounted.Count == 0)
        {
            var emptyLbl = new Label { Text = "NO GEAR EQUIPPED — SELECT STASH MODULE BELOW TO MOUNT" };
            AstralUiKit.StyleMonoLabel(emptyLbl, 10, AstralPalette.TextDim, bold: false, letterSpacing: 1);
            slotsFlow.AddChild(emptyLbl);
        }
    }
}
