using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Presentation;

/// <summary>Builds the Hero cosmetic drop showcase banner shared by battle reward and end-of-run screens.</summary>
internal static class UiCosmeticShowcase
{
    public static PanelContainer Build(
        HeroCosmeticDefinition cosmetic,
        bool isEquipped,
        string headerLabel,
        Action onToggleEquip)
    {
        Color rarityColor = AstralUiKit.ForCosmeticRarity(cosmetic.Rarity);
        Color primarySwatch = AstralUiKit.ParseHexSafe(cosmetic.Look.PrimaryColorHex, rarityColor);

        PanelContainer panel = CreateOuterPanel(isEquipped, rarityColor);
        HBoxContainer row = AddShowcaseFrame(panel, primarySwatch);
        row.AddChild(BuildSwatchChip(cosmetic.Slot, primarySwatch));
        row.AddChild(BuildInfoColumn(cosmetic, headerLabel, rarityColor));
        row.AddChild(BuildEquipButton(isEquipped, onToggleEquip));
        return panel;
    }

    private static PanelContainer CreateOuterPanel(bool isEquipped, Color rarityColor)
    {
        var panel = new PanelContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            MouseFilter = Control.MouseFilterEnum.Pass
        };
        panel.AddThemeStyleboxOverride(
            "panel",
            UiPanelStyles.MakeTacticalPanel(
                AstralPalette.SurfaceElevated,
                isEquipped ? AstralPalette.AccentBrass : rarityColor,
                cornerRadius: 3,
                borderWidth: 1,
                shadowSize: 12));
        return panel;
    }

    private static HBoxContainer AddShowcaseFrame(PanelContainer panel, Color primarySwatch)
    {
        var shell = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        shell.AddThemeConstantOverride("separation", 0);
        panel.AddChild(shell);

        shell.AddChild(UiChromeBuilders.CreateAccentStrip(primarySwatch, 3.0f, vertical: true));

        var margin = new MarginContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            MouseFilter = Control.MouseFilterEnum.Pass
        };
        margin.AddThemeConstantOverride("margin_left", 14);
        margin.AddThemeConstantOverride("margin_right", 14);
        margin.AddThemeConstantOverride("margin_top", 10);
        margin.AddThemeConstantOverride("margin_bottom", 10);
        shell.AddChild(margin);

        var row = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        row.AddThemeConstantOverride("separation", 14);
        margin.AddChild(row);
        return row;
    }

    private static PanelContainer BuildSwatchChip(CosmeticSlot slot, Color primarySwatch)
    {
        var swatchChip = new PanelContainer
        {
            CustomMinimumSize = new Vector2(44f, 44f),
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        swatchChip.AddThemeStyleboxOverride(
            "panel",
            new StyleBoxSpec(
                primarySwatch.Darkened(0.65f),
                primarySwatch,
                CornerRadius: 2,
                BorderWidth: 2,
                ShadowSize: 8,
                ShadowColor: new Color(primarySwatch.R, primarySwatch.G, primarySwatch.B, 0.35f)).Build());

        var slotLbl = new Label
        {
            Text = SlotSymbol(slot),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        AstralUiKit.StyleMonoLabel(slotLbl, 18, primarySwatch, bold: true, letterSpacing: 0);
        swatchChip.AddChild(slotLbl);
        return swatchChip;
    }

    private static string SlotSymbol(CosmeticSlot slot) => slot switch
    {
        CosmeticSlot.Crown => "★",
        CosmeticSlot.Aura => "◈",
        CosmeticSlot.Frame => "◆",
        CosmeticSlot.Mantle => "✦",
        _ => throw new ArgumentOutOfRangeException(nameof(slot), slot, "Unknown cosmetic slot.")
    };

    private static VBoxContainer BuildInfoColumn(HeroCosmeticDefinition cosmetic, string headerLabel, Color rarityColor)
    {
        var infoCol = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        infoCol.AddThemeConstantOverride("separation", 3);

        var hdrRow = new HBoxContainer();
        hdrRow.AddThemeConstantOverride("separation", 8);
        infoCol.AddChild(hdrRow);

        var hdrLbl = new Label { Text = $"{headerLabel}  ·  {BadgeText.For(cosmetic.Slot)} SLOT  ·  {BadgeText.For(cosmetic.Rarity)}" };
        AstralUiKit.StyleMonoLabel(hdrLbl, 10, rarityColor, bold: true, letterSpacing: 1);
        hdrRow.AddChild(hdrLbl);

        var nameLbl = new Label { Text = cosmetic.Name };
        AstralUiKit.StyleDisplayLabel(nameLbl, 15, AstralPalette.TextPrimary, bold: true);
        infoCol.AddChild(nameLbl);

        var descLbl = new Label { Text = cosmetic.Description, AutowrapMode = TextServer.AutowrapMode.WordSmart };
        AstralUiKit.StyleBodyLabel(descLbl, 12, AstralPalette.TextSecondary);
        infoCol.AddChild(descLbl);
        return infoCol;
    }

    private static Button BuildEquipButton(bool isEquipped, Action onToggleEquip)
    {
        Button equipBtn = isEquipped
            ? AstralUiKit.CreateSecondaryButton("EQUIPPED ✓", minHeight: 36f, fontSize: 11)
            : AstralUiKit.CreatePrimaryButton("EQUIP ON HERO", minHeight: 36f, fontSize: 11);
        equipBtn.CustomMinimumSize = new Vector2(144f, 36f);
        equipBtn.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
        equipBtn.Pressed += onToggleEquip;
        return equipBtn;
    }
}
