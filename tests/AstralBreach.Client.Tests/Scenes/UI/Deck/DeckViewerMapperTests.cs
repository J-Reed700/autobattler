using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.Deck;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;
using static AstralBreach.Client.Tests.Scenes.UI.Deck.DeckSamples;

namespace AstralBreach.Client.Tests.Scenes.UI.Deck;

public sealed class DeckViewerMapperTests
{
    private readonly DeckSamples _samples = new(ShippedContent.Catalog);

    [Fact]
    public void TheHeaderCountsTheDeckByTypeAndLightsTheHoldingsTheRunHas()
    {
        RunSnapshot run = _samples.Run(Inventory(
            [
                _samples.Catalog.DeckCard(1, _samples.Unit),
                _samples.Catalog.DeckCard(2, _samples.Unit),
                _samples.Catalog.DeckCard(3, _samples.Banner),
                _samples.Catalog.DeckCard(4, _samples.RareOrder)
            ],
            [_samples.Fang.Id],
            []));

        DeckSummaryModel summary = DeckViewerMapper.Map(Shown(_samples.Source(run))).Summary;

        Assert.Equal(new SummaryCellModel("DECK", "4", SummaryTone.Primary), summary.Deck);
        Assert.Equal(
            [
                new SummaryCellModel("UNITS", "2", SummaryTone.Secondary),
                new SummaryCellModel("BANNERS", "1", SummaryTone.Secondary),
                new SummaryCellModel("ORDERS", "1", SummaryTone.Secondary),
                new SummaryCellModel("AUGMENTS", "0", SummaryTone.Secondary)
            ],
            summary.Types);
        Assert.Equal(
            [new SummaryCellModel("STASH", "1", SummaryTone.Stocked), new SummaryCellModel("RELICS", "0", SummaryTone.Empty)],
            summary.Holdings);
    }

    [Fact]
    public void TheTabsCountWhatEachHoldsAndTheWardrobeCountsTheUnlockedCosmeticsOfAll()
    {
        RunSnapshot run = _samples.Run(
            Inventory([_samples.Catalog.DeckCard(1, _samples.Unit)], [_samples.Fang.Id, _samples.Injector.Id], [_samples.VanguardCore]));
        CosmeticDefId halo = new("cos_crown_scrapyard_halo");
        DeckViewerState state = Shown(new DeckViewerSource(run, _samples.Catalog, _samples.Cosmetics([halo], new Dictionary<CosmeticSlot, CosmeticDefId>())));
        state.Select(ManifestTab.Relics);

        ManifestTabsModel tabs = DeckViewerMapper.Map(state).Tabs;

        Assert.Equal(
            new ManifestTabsModel(
                ManifestTab.Relics,
                "DECK (1)",
                "CYBERNETIC ARMORY (2)",
                "RELICS (1)",
                $"WARDROBE (1/{_samples.Catalog.Cosmetics.Count})"),
            tabs);
    }

    [Fact]
    public void TheDeckTabShowsAChipForEachFilterWithWhatItWouldShowAndLightsTheOneApplied()
    {
        RunSnapshot run = _samples.Run(Inventory(
            [_samples.Catalog.DeckCard(1, _samples.Unit), _samples.Catalog.DeckCard(2, _samples.Augment), _samples.Catalog.DeckCard(3, _samples.Augment)],
            [],
            []));
        DeckViewerState state = Shown(_samples.Source(run));
        state.Select(DeckFilter.Augment);

        FilterBarModel filters = DeckViewerMapper.Map(state).Filters;

        Assert.True(filters.Shown);
        Assert.Equal(
            [
                new FilterChipModel(DeckFilter.All, "ALL [3]", Active: false),
                new FilterChipModel(DeckFilter.Unit, "UNITS [1]", Active: false),
                new FilterChipModel(DeckFilter.Banner, "BANNERS [0]", Active: false),
                new FilterChipModel(DeckFilter.Order, "ORDERS [0]", Active: false),
                new FilterChipModel(DeckFilter.Augment, "AUGMENTS [2]", Active: true)
            ],
            filters.Chips);
    }

    [Fact]
    public void OtherTabsShowNoChips()
    {
        ManifestTab[] others = [ManifestTab.Armory, ManifestTab.Relics, ManifestTab.Wardrobe];

        Assert.All(others, tab =>
        {
            FilterBarModel filters = FiltersOn(tab);
            Assert.False(filters.Shown);
            Assert.Empty(filters.Chips);
        });
    }

    [Fact]
    public void TheArmedModuleIsNamedWithWhatItDoes()
    {
        DeckViewerState state = Shown(_samples.Source(_samples.Run(Inventory([], [_samples.Fang.Id], []))));
        Assert.Null(DeckViewerMapper.Map(state).ArmedReadout);

        state.Selection.Toggle(new StashPick(_samples.Fang.Id, 0));

        Assert.Equal($"{_samples.Fang.Name}: {_samples.Fang.Description}", DeckViewerMapper.Map(state).ArmedReadout);
    }

    [Fact]
    public void AnArmedModuleTheCatalogLacksStopsTheViewer()
    {
        var missing = new ItemDefId("item_not_in_the_catalog");
        DeckViewerState state = Shown(_samples.Source(_samples.Run(Inventory([], [missing], []))));
        state.Selection.Toggle(new StashPick(missing, 0));

        Assert.Throws<KeyNotFoundException>(() => DeckViewerMapper.Map(state));
    }

    [Theory]
    [InlineData(RunPhase.InBattle, true)]
    [InlineData(RunPhase.MapNavigation, false)]
    [InlineData(RunPhase.ForgeCamp, false)]
    public void TheBattleNoteShowsOnlyInBattle(RunPhase phase, bool noted)
    {
        RunSnapshot run = _samples.Run(Inventory([], [], [])) with { Phase = phase };

        Assert.Equal(noted, DeckViewerMapper.Map(Shown(_samples.Source(run))).InBattle);
    }

    private FilterBarModel FiltersOn(ManifestTab tab)
    {
        DeckViewerState state = Shown(_samples.Source(_samples.Run(Inventory([_samples.Catalog.DeckCard(1, _samples.Unit)], [], []))));
        state.Select(tab);
        return DeckViewerMapper.Map(state).Filters;
    }
}
