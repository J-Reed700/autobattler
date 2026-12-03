using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Parts;

/// <summary>
/// A relic's card: its emblem, rarity and faction, its name and its description, in a strip of its rarity's color.
/// </summary>
internal static class RelicCard
{
    /// <summary>How tall a relic's card stands, on every screen that shows one.</summary>
    public const float Height = 116f;

    /// <summary>Builds <paramref name="relic"/>'s card, which fills the width it is given.</summary>
    public static PanelContainer Build(ArtLibrary art, RelicCardModel relic)
    {
        ArgumentNullException.ThrowIfNull(relic);
        Color rarityColor = RelicRarityColor.For(relic.Rarity);

        var panel = new PanelContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            CustomMinimumSize = new Vector2(0f, Height),
            MouseFilter = Control.MouseFilterEnum.Pass,
            TooltipText = relic.Tooltip
        };
        panel.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(AstralPalette.SurfaceElevated, AstralPalette.Hairline, 3, 1, 8));

        var shell = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        shell.AddThemeConstantOverride("separation", 0);
        panel.AddChild(shell);
        shell.AddChild(AstralUiKit.CreateAccentStrip(rarityColor, 2.0f));

        var margin = new MarginContainer
        {
            MouseFilter = Control.MouseFilterEnum.Pass,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        margin.AddThemeConstantOverride("margin_left", 14);
        margin.AddThemeConstantOverride("margin_right", 14);
        margin.AddThemeConstantOverride("margin_top", 10);
        margin.AddThemeConstantOverride("margin_bottom", 10);
        shell.AddChild(margin);

        AddFace(art, margin, relic, rarityColor);
        return panel;
    }

    private static void AddFace(ArtLibrary art, MarginContainer margin, RelicCardModel relic, Color rarityColor)
    {
        var col = new VBoxContainer
        {
            MouseFilter = Control.MouseFilterEnum.Pass,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        col.AddThemeConstantOverride("separation", 6);
        margin.AddChild(col);

        var topRow = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        topRow.AddThemeConstantOverride("separation", 8);
        col.AddChild(topRow);
        topRow.AddChild(CardBannerBuilder.CreateEmblemBadge(art.GetCardArt(CardArtResolver.ResolveRelicKey(relic.Name, relic.Description)), rarityColor, 34f));

        var rarityLbl = new Label { Text = relic.RarityBadge, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, VerticalAlignment = VerticalAlignment.Center, MouseFilter = Control.MouseFilterEnum.Ignore };
        AstralUiKit.StyleMonoLabel(rarityLbl, 10, rarityColor, bold: true, letterSpacing: 1);
        topRow.AddChild(rarityLbl);

        var factionLbl = new Label { Text = FactionText.FullName(relic.FactionTag), VerticalAlignment = VerticalAlignment.Center, MouseFilter = Control.MouseFilterEnum.Ignore };
        AstralUiKit.StyleMonoLabel(factionLbl, 9, AstralPalette.TextDim, bold: true, letterSpacing: 1);
        topRow.AddChild(factionLbl);

        var nameLbl = new Label { Text = relic.Name, AutowrapMode = TextServer.AutowrapMode.WordSmart, MouseFilter = Control.MouseFilterEnum.Ignore };
        AstralUiKit.StyleDisplayLabel(nameLbl, 15, AstralPalette.TextPrimary, bold: true);
        col.AddChild(nameLbl);

        var descRich = new GlossaryRichText
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        descRich.SetGlossaryText(relic.Description, fontSize: 12, baseColor: AstralPalette.TextSecondary);
        col.AddChild(descRich);
    }
}
