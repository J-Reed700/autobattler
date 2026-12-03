using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.Vault;
using AstralBreach.Client.Tests.Scenes.UI.Armory;
using AstralBreach.TestSupport;
using static AstralBreach.Client.Tests.Scenes.UI.Armory.ArmorySamples;

namespace AstralBreach.Client.Tests.Scenes.UI.Vault;

public sealed class ReliquaryVaultStateTests
{
    private readonly ArmorySamples _samples = new(ShippedContent.Catalog);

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
        ReliquaryVaultModel shown = CacheAlone(60, latest.Inventory.Deck);
        var state = new ReliquaryVaultState();

        state.Refresh(first, CacheAlone(40, first.Inventory.Deck));
        state.Refresh(latest, shown);

        Assert.True(state.Refreshed);
        Assert.Same(latest, state.Run);
        Assert.Same(shown, state.Shown);
    }

    // A vault offering only its cache, of salvage Salvage, to a run holding deck.
    private static ReliquaryVaultModel CacheAlone(int salvage, IReadOnlyList<RunCardSnapshot> deck) =>
        new(Gear: null, Relic: null, ReliquaryVaultMapper.Cache(salvage, deck));
}
