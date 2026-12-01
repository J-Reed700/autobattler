using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>The forge panel's header: the forge's emblem and title, then the hull and Salvage readouts.</summary>
internal sealed class ForgeCampHeader
{
    private readonly Label _hull;
    private readonly Label _salvage;

    /// <summary>Builds the header into the panel's <paramref name="headerRow"/>, with placeholder readouts.</summary>
    public ForgeCampHeader(ArtLibrary art, HBoxContainer headerRow)
    {
        ArgumentNullException.ThrowIfNull(headerRow);
        headerRow.AddThemeConstantOverride("separation", 14);
        headerRow.AddChild(CardBannerBuilder.CreateEmblemBadge(art.GetMapIcon("map_icon_forge"), AstralPalette.AccentBrass, 42f));
        AddTitle(headerRow);

        // Clean HP & Salvage Telemetry Cells
        headerRow.AddChild(TelemetryTray.Create("HULL HP", "75/75", out _hull, AstralPalette.HpGreen, 16));
        headerRow.AddChild(AstralUiKit.CreateVerticalRule(30f));
        headerRow.AddChild(TelemetryTray.Create("SALVAGE", "80 ◈", out _salvage, AstralPalette.AccentBrass, 16));
    }

    public void Show(ForgeHeaderModel header)
    {
        ArgumentNullException.ThrowIfNull(header);
        _hull.Text = header.Hull;
        _hull.AddThemeColorOverride("font_color", HullColor.For(header.CurrentHp, header.MaxHp));
        _salvage.Text = header.Salvage;
    }

    private static void AddTitle(HBoxContainer headerRow)
    {
        var titleCol = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        titleCol.AddThemeConstantOverride("separation", 3);
        headerRow.AddChild(titleCol);
        titleCol.AddChild(AstralUiKit.CreateSectionHeader("ORBITAL SMITHY", "ASTRAL FORGE CAMP", AstralPalette.AccentBrass));

        var subtitleLbl = new Label { Text = "Choose one forge operation before charting your next sector jump.", AutowrapMode = TextServer.AutowrapMode.WordSmart };
        AstralUiKit.StyleBodyLabel(subtitleLbl, 12, AstralPalette.TextMuted);
        titleCol.AddChild(subtitleLbl);
    }
}
