using System.Globalization;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>Maps what the deck viewer holds to what it shows around its open tab's page.</summary>
internal static class DeckViewerMapper
{
    /// <summary>The header's counts, the tabs, the filter chips and the armed module, as <paramref name="state"/> holds them.</summary>
    /// <exception cref="KeyNotFoundException">The armed module is a gear module the catalog lacks.</exception>
    public static DeckViewerModel Map(DeckViewerState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        DeckViewerSource source = state.Source;
        RunInventorySnapshot inventory = source.Run.Inventory;
        return new DeckViewerModel(
            Summary(inventory),
            source.Run.Phase == RunPhase.InBattle,
            Tabs(state.Tab, source, state.HasUnviewedCosmetics),
            Filters(state, inventory.Deck),
            ArmedReadout(state.Selection.Armed, source));
    }

    private static DeckSummaryModel Summary(RunInventorySnapshot inventory) => new(
        new SummaryCellModel("DECK", Count(inventory.Deck.Count), SummaryTone.Primary),
        [
            new SummaryCellModel("UNITS", Count(CountOf(inventory.Deck, DeckFilter.Unit)), SummaryTone.Secondary),
            new SummaryCellModel("BANNERS", Count(CountOf(inventory.Deck, DeckFilter.Banner)), SummaryTone.Secondary),
            new SummaryCellModel("ORDERS", Count(CountOf(inventory.Deck, DeckFilter.Order)), SummaryTone.Secondary),
            new SummaryCellModel("AUGMENTS", Count(CountOf(inventory.Deck, DeckFilter.Augment)), SummaryTone.Secondary)
        ],
        [Holding("STASH", inventory.ItemStash.Count), Holding("RELICS", inventory.Relics.Count)]);

    private static SummaryCellModel Holding(string eyebrow, int count) =>
        new(eyebrow, Count(count), count > 0 ? SummaryTone.Stocked : SummaryTone.Empty);

    private static ManifestTabsModel Tabs(ManifestTab open, DeckViewerSource source, bool hasUnviewedCosmetics)
    {
        RunInventorySnapshot inventory = source.Run.Inventory;
        return new ManifestTabsModel(
            open,
            string.Create(CultureInfo.InvariantCulture, $"DECK ({inventory.Deck.Count})"),
            string.Create(CultureInfo.InvariantCulture, $"CYBERNETIC ARMORY ({inventory.ItemStash.Count})"),
            string.Create(CultureInfo.InvariantCulture, $"RELICS ({inventory.Relics.Count})"),
            CosmeticText.WardrobeTabText(source.Catalog, source.Cosmetics, hasUnviewedCosmetics));
    }

    // The deck tab's chips, each with the count its filter would show; none on the other tabs.
    private static FilterBarModel Filters(DeckViewerState state, IReadOnlyList<RunCardSnapshot> deck)
    {
        if (state.Tab != ManifestTab.Deck)
        {
            return new FilterBarModel(Shown: false, Chips: []);
        }

        return new FilterBarModel(
            Shown: true,
            Chips:
            [
                Chip("ALL", DeckFilter.All, deck, state.Filter),
                Chip("UNITS", DeckFilter.Unit, deck, state.Filter),
                Chip("BANNERS", DeckFilter.Banner, deck, state.Filter),
                Chip("ORDERS", DeckFilter.Order, deck, state.Filter),
                Chip("AUGMENTS", DeckFilter.Augment, deck, state.Filter)
            ]);
    }

    private static FilterChipModel Chip(string label, DeckFilter filter, IReadOnlyList<RunCardSnapshot> deck, DeckFilter applied) =>
        new(filter, string.Create(CultureInfo.InvariantCulture, $"{label} [{CountOf(deck, filter)}]"), filter == applied);

    private static string? ArmedReadout(StashPick? armed, DeckViewerSource source)
    {
        if (armed is not { } pick)
        {
            return null;
        }

        ItemDefinition item = source.Catalog.GetItem(pick.Item);
        return $"{item.Name}: {item.Description}";
    }

    private static int CountOf(IReadOnlyList<RunCardSnapshot> deck, DeckFilter filter) =>
        deck.Count(card => DeckCardsMapper.Admits(filter, card.Definition.Play.CardType));

    private static string Count(int count) => count.ToString(CultureInfo.InvariantCulture);
}
