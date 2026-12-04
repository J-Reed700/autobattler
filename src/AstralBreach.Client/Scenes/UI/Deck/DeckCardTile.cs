using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>
/// A deck card's tile: its readouts, its art, its name and description, the enchantment it carries, and its gear slots
/// when it can carry gear.
/// </summary>
internal static class DeckCardTile
{
    /// <summary>Builds <paramref name="tile"/>; its gear buttons raise <paramref name="signals"/>.</summary>
    public static PanelContainer Build(ArtLibrary art, DeckCardTileModel tile, DeckViewerSignals signals)
    {
        ArgumentNullException.ThrowIfNull(tile);
        DeckCardLook look = tile.Look;
        Color typeColor = AstralPalette.ForCardType(look.Type);
        Color topStripColor = look.IsHero ? AstralPalette.AccentBrass : typeColor;

        var panel = new PanelContainer
        {
            CustomMinimumSize = new Vector2(216f, 240f),
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        panel.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(
                AstralPalette.SurfaceElevated,
                AstralPalette.Hairline,
                cornerRadius: 3,
                borderWidth: 1,
                shadowSize: 8));

        var shell = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        shell.AddThemeConstantOverride("separation", 0);
        panel.AddChild(shell);

        // Thin 2px top rarity/type indicator strip
        shell.AddChild(AstralUiKit.CreateAccentStrip(topStripColor, 2.0f));

        AddFace(art, AddColumn(shell), tile, typeColor, signals);
        return panel;
    }

    private static VBoxContainer AddColumn(VBoxContainer shell)
    {
        var margin = new MarginContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        margin.AddThemeConstantOverride("margin_left", 12);
        margin.AddThemeConstantOverride("margin_right", 12);
        margin.AddThemeConstantOverride("margin_top", 10);
        margin.AddThemeConstantOverride("margin_bottom", 10);
        shell.AddChild(margin);

        var col = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        col.AddThemeConstantOverride("separation", 7);
        margin.AddChild(col);
        return col;
    }

    private static void AddFace(ArtLibrary art, VBoxContainer col, DeckCardTileModel tile, Color typeColor, DeckViewerSignals signals)
    {
        // Top Mono Telemetry Row (Cost + Type + Rarity + Upgrade)
        DeckCardTelemetry.Add(col, tile.Badges, tile.Look.Rarity, typeColor);

        // Framed Portrait + Unit Stats Strip for Units / Banners, or bespoke Banner for Orders / Augments
        DeckCardArt.Add(art, col, tile.Art, typeColor);

        // Card Name
        var nameLbl = new Label
        {
            Text = tile.Name,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleDisplayLabel(
            nameLbl,
            15,
            tile.Look.IsHero ? AstralPalette.AccentBrassBright : AstralPalette.TextPrimary,
            bold: true);
        col.AddChild(nameLbl);

        // Description (clickable glossary keywords)
        var descRich = new GlossaryRichText
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        descRich.SetGlossaryText(tile.Description, 12, AstralPalette.TextSecondary);
        col.AddChild(descRich);

        // Enchantment Inset Tray
        if (tile.Enchantment is { } enchantment)
        {
            DeckCardEnchantment.Add(col, enchantment);
        }

        // Gear Slots for Units & Banners
        if (tile.Gear is { } gear)
        {
            DeckCardGearSlots.Add(col, gear, signals);
        }
    }
}
