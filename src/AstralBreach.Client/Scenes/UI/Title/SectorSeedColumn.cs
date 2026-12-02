using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Title;

/// <summary>The configuration strip's sector seed: the field the player types a seed into, and RANDOMIZE.</summary>
internal sealed class SectorSeedColumn
{
    private readonly LineEdit _seed;

    /// <summary>
    /// Builds the column into the configuration <paramref name="strip"/>, its field holding <paramref name="seedText"/>.
    /// RANDOMIZE calls <paramref name="roll"/>.
    /// </summary>
    public SectorSeedColumn(HBoxContainer strip, string seedText, Action roll)
    {
        ArgumentNullException.ThrowIfNull(strip);
        ArgumentNullException.ThrowIfNull(roll);

        // Column 2: Sector Seed
        var seedCol = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        seedCol.AddThemeConstantOverride("separation", 8);
        strip.AddChild(seedCol);

        var seedTitle = new Label { Text = "SECTOR SEED" };
        AstralUiKit.StyleEyebrowLabel(seedTitle, AstralPalette.TextDim, fontSize: 10);
        seedCol.AddChild(seedTitle);

        var seedRow = new HBoxContainer();
        seedRow.AddThemeConstantOverride("separation", 8);
        seedCol.AddChild(seedRow);

        _seed = CreateSeedField(seedText);
        seedRow.AddChild(_seed);

        Button randomizeBtn = AstralUiKit.CreateGhostButton("RANDOMIZE", 36, 11);
        randomizeBtn.CustomMinimumSize = new Vector2(104.0f, 36.0f);
        randomizeBtn.Pressed += roll;
        seedRow.AddChild(randomizeBtn);

        var seedHint = new Label
        {
            Text = "Identical seeds generate identical star-charts & encounters.",
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleBodyLabel(seedHint, fontSize: 12, color: AstralPalette.TextMuted);
        seedCol.AddChild(seedHint);
    }

    /// <summary>What the seed field holds, as typed.</summary>
    public string Text => _seed.Text;

    /// <summary>Puts <paramref name="seedText"/> in the seed field, replacing what it holds.</summary>
    public void ShowSeed(string seedText) => _seed.Text = seedText;

    private static LineEdit CreateSeedField(string seedText)
    {
        StyleBoxFlat seedNormalStyle = PaddedTray(AstralPalette.Hairline);
        StyleBoxFlat seedFocusStyle = PaddedTray(AstralPalette.AccentBrass);

        var seedEdit = new LineEdit
        {
            Text = seedText,
            PlaceholderText = "Numeric or text seed",
            MaxLength = SectorSeed.MaxLength,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            CustomMinimumSize = new Vector2(0.0f, 36.0f)
        };
        seedEdit.AddThemeStyleboxOverride("normal", seedNormalStyle);
        seedEdit.AddThemeStyleboxOverride("focus", seedFocusStyle);
        seedEdit.AddThemeColorOverride("font_color", AstralPalette.TextPrimary);
        seedEdit.AddThemeColorOverride("font_placeholder_color", AstralPalette.TextDim);
        seedEdit.AddThemeColorOverride("caret_color", AstralPalette.AccentBrass);
        seedEdit.AddThemeFontSizeOverride("font_size", 13);
        if (ArtRegistry.MonoFont is { } seedMonoFont)
        {
            seedEdit.AddThemeFontOverride("font", seedMonoFont);
        }

        return seedEdit;
    }

    // An inset tray padded so the seed sits clear of its border.
    private static StyleBoxFlat PaddedTray(Color border)
    {
        StyleBoxFlat tray = AstralUiKit.MakeInsetTrayStyle(border);
        tray.ContentMarginLeft = 10.0f;
        tray.ContentMarginRight = 10.0f;
        tray.ContentMarginTop = 4.0f;
        tray.ContentMarginBottom = 4.0f;
        return tray;
    }
}
