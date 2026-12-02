using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>The rest tab's page: the hull repair bay's card, saying what the rest repairs, and its REPAIR HULL button.</summary>
internal sealed class ForgeRestPage
{
    private readonly Label _detail;

    /// <summary>Builds the page into <paramref name="workspace"/> as the rest tab's, REPAIR HULL calling <paramref name="rest"/>.</summary>
    public ForgeRestPage(ArtLibrary art, Control workspace, SegmentedTabs<ForgeTab> tabs, Action rest)
    {
        ArgumentNullException.ThrowIfNull(workspace);
        ArgumentNullException.ThrowIfNull(tabs);
        ArgumentNullException.ThrowIfNull(rest);
        var center = new CenterContainer();
        center.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        workspace.AddChild(center);
        tabs.AddPage(ForgeTab.Rest, center);

        VBoxContainer box = AddRepairCard(center);
        AddHeading(art, box);
        box.AddChild(new HSeparator());

        _detail = new Label
        {
            Text = "",
            HorizontalAlignment = HorizontalAlignment.Center,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleBodyLabel(_detail, 15, AstralPalette.TextSecondary);
        box.AddChild(_detail);

        Button repair = AstralUiKit.CreatePrimaryButton("REPAIR HULL", minHeight: 46f, fontSize: 14);
        repair.CustomMinimumSize = new Vector2(260f, 46f);
        repair.SizeFlagsHorizontal = Control.SizeFlags.ShrinkCenter;
        repair.Pressed += rest;
        box.AddChild(repair);
    }

    public void Show(ForgeRestModel rest)
    {
        ArgumentNullException.ThrowIfNull(rest);
        _detail.Text = rest.Detail;
    }

    private static VBoxContainer AddRepairCard(CenterContainer center)
    {
        var repairCard = new PanelContainer { CustomMinimumSize = new Vector2(560f, 0f) };
        repairCard.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(AstralPalette.SurfaceElevated, AstralPalette.Hairline, 3, 1, 12));
        center.AddChild(repairCard);

        var cardStack = new VBoxContainer();
        cardStack.AddThemeConstantOverride("separation", 0);
        repairCard.AddChild(cardStack);
        cardStack.AddChild(AstralUiKit.CreateAccentStrip(AstralPalette.HpGreen, 2f));

        var margin = new MarginContainer();
        margin.AddThemeConstantOverride("margin_left", 28);
        margin.AddThemeConstantOverride("margin_right", 28);
        margin.AddThemeConstantOverride("margin_top", 24);
        margin.AddThemeConstantOverride("margin_bottom", 26);
        cardStack.AddChild(margin);

        var box = new VBoxContainer();
        box.AddThemeConstantOverride("separation", 14);
        margin.AddChild(box);
        return box;
    }

    private static void AddHeading(ArtLibrary art, VBoxContainer box)
    {
        var eyebrow = new Label
        {
            Text = "FIELD MAINTENANCE",
            HorizontalAlignment = HorizontalAlignment.Center
        };
        AstralUiKit.StyleEyebrowLabel(eyebrow, AstralPalette.HpGreen, 10);
        box.AddChild(eyebrow);

        var hdrRow = new HBoxContainer { Alignment = BoxContainer.AlignmentMode.Center };
        hdrRow.AddThemeConstantOverride("separation", 10);
        box.AddChild(hdrRow);
        hdrRow.AddChild(CardBannerBuilder.CreateEmblemBadge(art.GetMapIcon("map_icon_forge"), AstralPalette.HpGreen, 34f));
        var hdr = new Label { Text = "HULL REPAIR BAY" };
        AstralUiKit.StyleDisplayLabel(hdr, 22, AstralPalette.TextPrimary, bold: true, letterSpacing: 1);
        hdrRow.AddChild(hdr);
    }
}
