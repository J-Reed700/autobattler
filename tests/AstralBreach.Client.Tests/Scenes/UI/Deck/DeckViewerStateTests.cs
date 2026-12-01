using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.Deck;
using static AstralBreach.Client.Tests.Scenes.UI.CatalogDeckCards;
using static AstralBreach.Client.Tests.Scenes.UI.Deck.DeckSamples;

namespace AstralBreach.Client.Tests.Scenes.UI.Deck;

public sealed class DeckViewerStateTests
{
    private readonly DeckSamples _samples = new(TestContent.LoadCatalog());

    [Fact]
    public void BeforeItIsShownARunTheViewerHasNothingToShowOnTheDeckTabUnfiltered()
    {
        var state = new DeckViewerState();

        Assert.False(state.HasSource);
        Assert.Throws<InvalidOperationException>(() => state.Source);
        Assert.Equal((ManifestTab.Deck, DeckFilter.All), (state.Tab, state.Filter));
        Assert.Null(state.Selection.Armed);
    }

    [Fact]
    public void TheLatestRunShownIsTheOneItHolds()
    {
        DeckViewerSource first = _samples.Source(_samples.Run(Inventory([], [], [])));
        DeckViewerSource latest = _samples.Source(_samples.Run(Inventory([DeckCard(1, _samples.Unit)], [], [])));
        var state = new DeckViewerState();

        state.Show(first);
        state.Show(latest);

        Assert.True(state.HasSource);
        Assert.Same(latest, state.Source);
    }

    [Fact]
    public void ANewRunKeepsTheArmedModuleInStepWithItsStash()
    {
        RunSnapshot run = _samples.Run(Inventory([], [_samples.Injector.Id, _samples.Fang.Id], []));
        DeckViewerState state = Shown(_samples.Source(run));
        state.Selection.Toggle(new StashPick(_samples.Fang.Id, 1));

        state.Show(_samples.Source(run with { Inventory = run.Inventory with { ItemStash = [_samples.Fang.Id] } }));

        Assert.Equal(new StashPick(_samples.Fang.Id, 0), state.Selection.Armed);
    }

    [Fact]
    public void TheTabAndFilterPickedAreKept()
    {
        var state = new DeckViewerState();

        state.Select(ManifestTab.Wardrobe);
        state.Select(DeckFilter.Banner);

        Assert.Equal((ManifestTab.Wardrobe, DeckFilter.Banner), (state.Tab, state.Filter));
    }
}
