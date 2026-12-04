using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Shrine;

/// <summary>The shrine's header: its emblem and eyebrow beside the hull and Salvage readouts, then the anomaly's title.</summary>
internal sealed class ShrineHeader
{
    private readonly HullSalvageReadout _hullSalvage;
    private readonly Label _title;

    /// <summary>Builds the header into <paramref name="rootCol"/>, with a placeholder title.</summary>
    public ShrineHeader(ArtLibrary art, VBoxContainer rootCol)
    {
        ArgumentNullException.ThrowIfNull(rootCol);

        // Dossier Header + Telemetry Readout
        var topRow = new HBoxContainer();
        topRow.AddThemeConstantOverride("separation", 12);
        rootCol.AddChild(topRow);
        topRow.AddChild(CardBannerBuilder.CreateEmblemBadge(art.GetMapIcon("map_icon_shrine"), AnomalyShrinePalette.Accent, 36f));
        var eyebrowLbl = new Label { Text = "SECTOR ANOMALY // SIGNAL INTERCEPT", SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, VerticalAlignment = VerticalAlignment.Center };
        AstralUiKit.StyleEyebrowLabel(eyebrowLbl, AnomalyShrinePalette.Accent, 10);
        topRow.AddChild(eyebrowLbl);

        _hullSalvage = new HullSalvageReadout(topRow, 14, 24f);

        // Crisp Chakra Petch Title
        _title = new Label
        {
            Text = "Astral Anomaly",
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleDisplayLabel(_title, 26, AstralPalette.TextPrimary, bold: true, letterSpacing: 1);
        rootCol.AddChild(_title);
    }

    /// <summary>Shows <paramref name="readout"/> and the anomaly's <paramref name="title"/>.</summary>
    public void Show(HullSalvageModel readout, string title)
    {
        ArgumentNullException.ThrowIfNull(readout);
        _hullSalvage.Show(readout);
        _title.Text = title;
    }
}
