using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Market;

/// <summary>
/// The market panel's header: the market's title, with the Merchant's Cipher badge beside it, then the Salvage readout
/// and LEAVE MARKET.
/// </summary>
internal sealed class VoidMarketHeader
{
    private readonly PanelContainer _cipherBadge;
    private readonly Label _salvage;

    /// <summary>Builds the header into the panel's <paramref name="headerRow"/>, with the badge hidden.</summary>
    public VoidMarketHeader(HBoxContainer headerRow, Action leave)
    {
        ArgumentNullException.ThrowIfNull(headerRow);
        ArgumentNullException.ThrowIfNull(leave);
        _cipherBadge = AddTitle(headerRow);

        // Salvage Telemetry Cell
        headerRow.AddChild(TelemetryTray.Create("SALVAGE", "0 ◈", out _salvage, AstralPalette.AccentBrass, valueFontSize: 20));

        headerRow.AddChild(AstralUiKit.CreateVerticalRule(34f));

        Button leaveBtn = AstralUiKit.CreateSecondaryButton("LEAVE MARKET", minHeight: 40f, fontSize: 13);
        leaveBtn.CustomMinimumSize = new Vector2(168f, 40f);
        leaveBtn.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
        leaveBtn.Pressed += leave;
        headerRow.AddChild(leaveBtn);
    }

    public void Show(VoidMarketHeaderModel header)
    {
        ArgumentNullException.ThrowIfNull(header);
        _cipherBadge.Visible = header.CipherShown;
        _salvage.Text = header.Salvage;
    }

    // Adds the title column and returns the Merchant's Cipher badge it holds.
    private static PanelContainer AddTitle(HBoxContainer headerRow)
    {
        var titleCol = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        titleCol.AddThemeConstantOverride("separation", 4);
        headerRow.AddChild(titleCol);

        var titleTopRow = new HBoxContainer();
        titleTopRow.AddThemeConstantOverride("separation", 12);
        titleCol.AddChild(titleTopRow);

        titleTopRow.AddChild(AstralUiKit.CreateSectionHeader("SECTOR EXCHANGE", "VOID MARKET", AstralPalette.AccentBrass));

        PanelContainer cipherBadge = AstralUiKit.CreateBadge(
            "MERCHANT'S CIPHER -20%",
            AstralPalette.AccentBrass,
            10,
            "Merchant's Cipher reduces all Void Market & Chassis Purge prices by 20%.");
        cipherBadge.Visible = false;
        titleTopRow.AddChild(cipherBadge);

        var subtitleLbl = new Label
        {
            Text = "Black-market schematics, cybernetic gear, Astral Relics, and Chassis Purge services.",
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleBodyLabel(subtitleLbl, 12, AstralPalette.TextMuted);
        titleCol.AddChild(subtitleLbl);
        return cipherBadge;
    }
}
