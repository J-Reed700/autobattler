using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.Vault;
using AstralBreach.Client.Tests.Scenes.UI.Armory;
using static AstralBreach.Client.Tests.Scenes.UI.Armory.ArmorySamples;

namespace AstralBreach.Client.Tests.Scenes.UI.Vault;

public sealed class ReliquaryVaultStateTests
{
    private readonly ArmorySamples _samples = new(TestContent.LoadCatalog());

    [Fact]
    public void BeforeARefreshThereIsNothingToShow()
    {
        var state = new ReliquaryVaultState();

        Assert.False(state.Refreshed);
        Assert.Throws<InvalidOperationException>(() => state.Run);
        Assert.Throws<InvalidOperationException>(() => state.Shown);
    }

    [Fact]
    public void TheLatestRefreshIsShownWithTheRunItWasGiven()
    {
        RunSnapshot first = _samples.Run(Inventory([]), armory: null);
        RunSnapshot latest = _samples.Run(Inventory([_samples.Catalog.DeckCard(4, _samples.Banner)]), armory: null);
        ReliquaryVaultModel shown = ReliquaryVaultMapper.Map(new VaultCacheSnapshot(null, null, SalvageOffer: 60), latest.Inventory.Deck, _samples.Catalog);
        var state = new ReliquaryVaultState();

        state.Refresh(first, ReliquaryVaultMapper.Map(vault: null, first.Inventory.Deck, _samples.Catalog));
        state.Refresh(latest, shown);

        Assert.True(state.Refreshed);
        Assert.Same(latest, state.Run);
        Assert.Same(shown, state.Shown);
    }
}
