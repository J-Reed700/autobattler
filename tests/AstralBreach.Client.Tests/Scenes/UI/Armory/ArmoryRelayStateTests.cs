using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.Armory;
using static AstralBreach.Client.Tests.Scenes.UI.Armory.ArmorySamples;
using static AstralBreach.Client.Tests.Scenes.UI.CatalogDeckCards;

namespace AstralBreach.Client.Tests.Scenes.UI.Armory;

public sealed class ArmoryRelayStateTests
{
    private readonly ArmorySamples _samples = new(TestContent.LoadCatalog());

    [Fact]
    public void BeforeARefreshThereIsNothingToShow()
    {
        var state = new ArmoryRelayState();

        Assert.False(state.Refreshed);
        Assert.Throws<InvalidOperationException>(() => state.Run);
        Assert.Throws<InvalidOperationException>(() => state.Shown);
    }

    [Fact]
    public void TheLatestRefreshIsShownWithTheRunItWasGiven()
    {
        RunInventorySnapshot inventory = Inventory([DeckCard(4, _samples.Banner)]);
        RunSnapshot left = _samples.Run(inventory, armory: null);
        RunSnapshot arrived = _samples.Run(inventory, new ArmoryRelaySnapshot([], []));
        ArmoryRelayModel shown = ArmoryRelayMapper.Map(inventory, arrived.PhaseState.ActiveArmory, _samples.Catalog);
        var state = new ArmoryRelayState();

        state.Refresh(left, ArmoryRelayMapper.Map(inventory, armory: null, _samples.Catalog));
        state.Refresh(arrived, shown);

        Assert.True(state.Refreshed);
        Assert.Same(arrived, state.Run);
        Assert.Same(shown, state.Shown);
    }
}
