using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Presentation;

/// <summary>Builds the Hero cosmetic drop showcase banner shared by battle reward, act transition, and end-of-run screens.</summary>
internal static class UiCosmeticShowcase
{
    public static PanelContainer Build(ArtLibrary art, CosmeticDropShowcaseModel model, Action onToggleEquip)
    {
        ArgumentNullException.ThrowIfNull(art);
        ArgumentNullException.ThrowIfNull(model);
        ArgumentNullException.ThrowIfNull(onToggleEquip);
        HeroCosmeticDefinition cosmetic = model.Cosmetic;
        bool isEquipped = model.Owned.EquippedFor(model.Commander.Id).TryGetValue(cosmetic.Slot, out CosmeticDefId worn) && worn == cosmetic.Id;
        Color rarityColor = CosmeticColor.ForRarity(cosmetic.Rarity);
        Color primarySwatch = CosmeticColor.Primary(cosmetic);

        PanelContainer panel = CreateOuterPanel(isEquipped, rarityColor);
        HBoxContainer row = AddShowcaseFrame(panel, primarySwatch);
        row.AddChild(CosmeticVisualBadge.Build(cosmetic, unlocked: true, worn: isEquipped, size: 44.0f));
        row.AddChild(BuildPreviewPortrait(art, model));
        row.AddChild(BuildInfoColumn(model, rarityColor));
        row.AddChild(BuildEquipButton(isEquipped, onToggleEquip));
        return panel;
    }

    private static CosmeticPortraitFrame BuildPreviewPortrait(ArtLibrary art, CosmeticDropShowcaseModel model)
    {
        CommanderCosmeticLook previewLook = CommanderCosmeticLook.From(model.Owned, model.Commander.Id, model.Catalog)
            .WithPreview(model.Cosmetic, model.Catalog);
        var portrait = new CosmeticPortraitFrame(44.0f, AstralPalette.HairlineStrong, margin: 1.0f);
        portrait.SetPortrait(art.GetUnitPortrait(model.Commander.UnitDefId));
        portrait.ApplyCosmetics(previewLook);
        return portrait;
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
        row.AddThemeConstantOverride("separation", 12);
        margin.AddChild(row);
        return row;
    }

    private static VBoxContainer BuildInfoColumn(CosmeticDropShowcaseModel model, Color rarityColor)
    {
        HeroCosmeticDefinition cosmetic = model.Cosmetic;
        var infoCol = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        infoCol.AddThemeConstantOverride("separation", 3);

        var hdrLbl = new Label { Text = $"{model.HeaderLabel}  ·  {BadgeText.For(cosmetic.Slot)} SLOT  ·  {BadgeText.For(cosmetic.Rarity)}" };
        AstralUiKit.StyleMonoLabel(hdrLbl, 10, rarityColor, bold: true, letterSpacing: 1);
        infoCol.AddChild(hdrLbl);

        var nameLbl = new Label { Text = cosmetic.Name };
        AstralUiKit.StyleDisplayLabel(nameLbl, 15, AstralPalette.TextPrimary, bold: true);
        infoCol.AddChild(nameLbl);

        var descLbl = new Label { Text = cosmetic.Description, AutowrapMode = TextServer.AutowrapMode.WordSmart };
        AstralUiKit.StyleBodyLabel(descLbl, 12, AstralPalette.TextSecondary);
        infoCol.AddChild(descLbl);

        AddTagStrip(infoCol, cosmetic, model.Owned, model.Catalog);
        return infoCol;
    }

    private static void AddTagStrip(VBoxContainer infoCol, HeroCosmeticDefinition cosmetic, HeroCosmeticsSnapshot owned, IContentCatalog catalog)
    {
        CosmeticSetId setId = cosmetic.Acquisition.SetId;
        HeroCosmeticDefinition[] inSet = [.. catalog.Cosmetics.Values.Where(c => c.Acquisition.SetId == setId)];
        int ownedInSet = inSet.Count(c => owned.IsUnlocked(c.Id));

        var strip = new HBoxContainer();
        strip.AddThemeConstantOverride("separation", 8);
        infoCol.AddChild(strip);

        strip.AddChild(AstralUiKit.CreateBadge(
            CosmeticText.SetMembershipChip(setId, ownedInSet, inSet.Length),
            CosmeticColor.ForSet(setId),
            fontSize: 9));

        var sourceLbl = new Label
        {
            Text = CosmeticText.UnlockRule(cosmetic.Acquisition.Unlock).ToUpperInvariant(),
            VerticalAlignment = VerticalAlignment.Center
        };
        AstralUiKit.StyleMonoLabel(sourceLbl, 9, AstralPalette.TextMuted, letterSpacing: 1);
        strip.AddChild(sourceLbl);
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
