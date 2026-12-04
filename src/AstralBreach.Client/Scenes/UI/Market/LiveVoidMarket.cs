using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Market;

/// <summary>
/// The market's built scene: its backdrop and panel, the header, the offers of each kind, the Chassis Purge's tray and
/// its deck picker. It shows what the market's state holds, opens and shuts the picker, and forwards the player's
/// purchases, restocks and purges as the market's signals.
/// </summary>
internal sealed class LiveVoidMarket
{
    private readonly VoidMarketState _state;
    private readonly VoidMarketSignals _signals;
    private readonly VoidMarketHeader _header;
    private readonly MarketCardOffers _cards;
    private readonly MarketGearOffers _gear;
    private readonly MarketRelicOffers _relics;
    private readonly ChassisPurgeTray _purge;
    private readonly PurgeDeckPicker _picker;

    /// <summary>Builds the market's scene into <paramref name="market"/>, with its picker shut.</summary>
    public LiveVoidMarket(ArtLibrary art, Control market, VoidMarketState state, VoidMarketSignals signals)
    {
        ArgumentNullException.ThrowIfNull(market);
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(signals);
        _state = state;
        _signals = signals;
        market.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        market.MouseFilter = Control.MouseFilterEnum.Stop;

        Control backdrop = AstralUiKit.CreateBackdropLayer(
            art,
            "bg_void_market",
            AstralPalette.VoidBg,
            scrimAlpha: 0.42f);
        market.AddChild(backdrop);

        var panel = new HeaderedScreenPanel(horizontalMargin: 40, verticalMargin: 24, fill: VoidMarketPalette.PanelFill);
        market.AddChild(panel.Root);

        _header = new VoidMarketHeader(panel.HeaderRow, signals.Leave);
        VBoxContainer body = MarketBody.Create(panel.Column);
        _cards = new MarketCardOffers(art, body, signals.Reroll, signals.BuyCard);
        _gear = new MarketGearOffers(art, body, signals.BuyItem);

        // Section 3: Relics + Card Purge
        var bottomRow = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        bottomRow.AddThemeConstantOverride("separation", 18);
        body.AddChild(bottomRow);
        _relics = new MarketRelicOffers(art, bottomRow, signals.BuyRelic);
        _purge = new ChassisPurgeTray(bottomRow, TogglePicker);

        _picker = new PurgeDeckPicker(art, body, ClosePicker, PickToPurge);
    }

    /// <summary>Shows what the state holds, with the picker open or shut as the state has it.</summary>
    public void Show()
    {
        VoidMarketModel market = _state.Shown;
        _header.Show(market.Header);
        _cards.Show(market.Restock, market.Cards);
        _gear.Show(market.Gear);
        _relics.Show(market.Relics);
        _purge.Show(market.Purge);
        _picker.Show(market.Purge.Deck);
        ShowPicker();
    }

    private void TogglePicker()
    {
        _state.TogglePicker();
        ShowPicker();
    }

    private void ClosePicker()
    {
        _state.ClosePicker();
        ShowPicker();
    }

    private void PickToPurge(RunCardId runCardId)
    {
        ClosePicker();
        _signals.RemoveCard(runCardId);
    }

    private void ShowPicker() => _picker.ShowOpen(_state.PickerOpen);
}
