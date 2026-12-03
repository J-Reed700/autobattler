using AstralBreach.Client.Scenes.UI.Market;
using AstralBreach.TestSupport;
using static AstralBreach.Client.Tests.Scenes.UI.Market.MarketSamples;

namespace AstralBreach.Client.Tests.Scenes.UI.Market;

public sealed class VoidMarketStateTests
{
    private readonly MarketSamples _samples = new(ShippedContent.Catalog);
    private readonly VoidMarketState _state = new();

    [Fact]
    public void NothingIsShownBeforeTheFirstRefreshAndThePickerStartsShut()
    {
        Assert.False(_state.Refreshed);
        Assert.Throws<InvalidOperationException>(() => _state.Shown);
        Assert.False(_state.PickerOpen);
    }

    [Fact]
    public void ARefreshShowsItsMarket()
    {
        VoidMarketModel market = Market(purgeUsed: false);

        _state.Refresh(market);

        Assert.True(_state.Refreshed);
        Assert.Same(market, _state.Shown);
    }

    [Fact]
    public void TheToggleOpensThePickerAndShutsItAgain()
    {
        _state.Refresh(Market(purgeUsed: false));

        _state.TogglePicker();
        Assert.True(_state.PickerOpen);

        _state.TogglePicker();
        Assert.False(_state.PickerOpen);
    }

    [Fact]
    public void TheToggleBeforeAnyRefreshIsRefused() =>
        Assert.Throws<InvalidOperationException>(() => _state.TogglePicker());

    [Fact]
    public void ClosingShutsThePicker()
    {
        _state.Refresh(Market(purgeUsed: false));
        _state.TogglePicker();

        _state.ClosePicker();

        Assert.False(_state.PickerOpen);
    }

    [Fact]
    public void ARefreshLeavesThePickerOpenUntilThePurgeIsUsed()
    {
        _state.Refresh(Market(purgeUsed: false));
        _state.TogglePicker();

        _state.Refresh(Market(purgeUsed: false));
        Assert.True(_state.PickerOpen);

        _state.Refresh(Market(purgeUsed: true));
        Assert.False(_state.PickerOpen);
    }

    [Fact]
    public void TheToggleCannotOpenThePickerOnceThePurgeIsUsed()
    {
        _state.Refresh(Market(purgeUsed: true));

        _state.TogglePicker();

        Assert.False(_state.PickerOpen);
    }

    private VoidMarketModel Market(bool purgeUsed) => VoidMarketMapper.Map(
        _samples.Commander,
        Inventory(80, [_samples.Catalog.DeckCard(1, _samples.Banner)], []),
        EmptyShop with { CardRemoval = EmptyShop.CardRemoval with { Used = purgeUsed } },
        _samples.Catalog);
}
