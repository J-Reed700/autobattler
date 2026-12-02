using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Market;

/// <summary>
/// The market panel's header: the market's title, with the discount badge beside it while the run's relics discount
/// the market, then the Salvage readout and LEAVE MARKET.
/// </summary>
internal sealed class VoidMarketHeader
{
    private readonly PanelContainer _discountBadge;
    private readonly Label _discountLabel;
    private readonly Label _salvage;

    /// <summary>Builds the header into the panel's <paramref name="headerRow"/>, with the badge hidden.</summary>
    public VoidMarketHeader(HBoxContainer headerRow, Action leave)
    {
        ArgumentNullException.ThrowIfNull(headerRow);
        ArgumentNullException.ThrowIfNull(leave);
        _discountBadge = AddTitle(headerRow);

        // The kit builds a badge as a panel holding a margin that holds its label.
        _discountLabel = _discountBadge.GetChild(0).GetChild<Label>(0);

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
        _discountBadge.Visible = header.Discount is not null;
        if (header.Discount is { } discount)
        {
            _discountLabel.Text = discount.Badge;
            _discountBadge.TooltipText = discount.Tooltip;
        }

        _salvage.Text = header.Salvage;
    }

    // Adds the title column and returns the discount badge it holds.
    private static PanelContainer AddTitle(HBoxContainer headerRow)
    {
        var titleCol = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        titleCol.AddThemeConstantOverride("separation", 4);
        headerRow.AddChild(titleCol);

        var titleTopRow = new HBoxContainer();
        titleTopRow.AddThemeConstantOverride("separation", 12);
        titleCol.AddChild(titleTopRow);

        titleTopRow.AddChild(AstralUiKit.CreateSectionHeader("SECTOR EXCHANGE", "VOID MARKET", AstralPalette.AccentBrass));

        // Built hidden and worded for no discount, as a refresh words it for the market's discount before it shows. It
        // has a tooltip from the start, since the kit lets only a badge built with one take the pointer.
        PanelContainer discountBadge = AstralUiKit.CreateBadge(
            VoidMarketText.DiscountBadge(0),
            AstralPalette.AccentBrass,
            10,
            VoidMarketText.DiscountTooltip(0));
        discountBadge.Visible = false;
        titleTopRow.AddChild(discountBadge);

        var subtitleLbl = new Label
        {
            Text = "Black-market schematics, cybernetic gear, Astral Relics, and Chassis Purge services.",
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleBodyLabel(subtitleLbl, 12, AstralPalette.TextMuted);
        titleCol.AddChild(subtitleLbl);
        return discountBadge;
    }
}
