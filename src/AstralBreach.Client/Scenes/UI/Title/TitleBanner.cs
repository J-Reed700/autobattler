using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Title;

/// <summary>The title's banner: the game's name over a brass filigree and its tagline.</summary>
internal static class TitleBanner
{
    /// <summary>Adds the banner to the title's <paramref name="page"/>.</summary>
    public static void AddTo(VBoxContainer page)
    {
        ArgumentNullException.ThrowIfNull(page);

        // Monumental Architectural Title Banner
        var titleBox = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ShrinkCenter,
            CustomMinimumSize = new Vector2(560.0f, 0.0f)
        };
        titleBox.AddThemeConstantOverride("separation", 6);
        page.AddChild(titleBox);

        var titleLbl = new Label
        {
            Text = "ASTRAL BREACH",
            HorizontalAlignment = HorizontalAlignment.Center
        };
        AstralUiKit.StyleDisplayLabel(
            titleLbl,
            fontSize: 40,
            color: AstralPalette.TextPrimary,
            bold: true,
            letterSpacing: 6);
        titleBox.AddChild(titleLbl);

        titleBox.AddChild(AstralUiKit.CreateFiligreeDivider(AstralPalette.AccentBrass, 0.55f));

        var subtitleLbl = new Label
        {
            Text = "TACTICAL HEX-GRID DECKBUILDER",
            HorizontalAlignment = HorizontalAlignment.Center
        };
        AstralUiKit.StyleMonoLabel(
            subtitleLbl,
            fontSize: 11,
            color: AstralPalette.TextSecondary,
            bold: false,
            letterSpacing: 4);
        titleBox.AddChild(subtitleLbl);
    }
}
