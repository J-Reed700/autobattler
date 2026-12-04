using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>The forge panel's header: the forge's emblem and title, then the hull and Salvage readouts.</summary>
internal sealed class ForgeCampHeader
{
    private readonly HullSalvageReadout _hullSalvage;

    /// <summary>Builds the header into the panel's <paramref name="headerRow"/>, with readouts that read nothing until shown.</summary>
    public ForgeCampHeader(ArtLibrary art, HBoxContainer headerRow)
    {
        ArgumentNullException.ThrowIfNull(headerRow);
        headerRow.AddThemeConstantOverride("separation", 14);
        headerRow.AddChild(CardBannerBuilder.CreateEmblemBadge(art.GetMapIcon("map_icon_forge"), AstralPalette.AccentBrass, 42f));
        AddTitle(headerRow);

        // Clean HP & Salvage Telemetry Cells
        _hullSalvage = new HullSalvageReadout(headerRow, 16, 30f);
    }

    /// <summary>Shows <paramref name="header"/>.</summary>
    public void Show(HullSalvageModel header) => _hullSalvage.Show(header);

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
