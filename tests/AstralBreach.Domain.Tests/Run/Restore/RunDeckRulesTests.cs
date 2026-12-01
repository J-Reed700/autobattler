using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Run.Picking;

namespace AstralBreach.Domain.Tests.Run.Restore;

/// <summary>
/// One case per clause in RunDeckRules: the deck's size, run-card IDs, items carried, relics owned and the offer history.
/// </summary>
public sealed class RunDeckRulesTests
{
    private static readonly ImmutableArray<RestoreCase> Cases =
    [
        RestoreCase.OnMap("deck below the smallest", $"Saved deck holds {RunDeck.MinimumSize - 1} cards; a deck never drops below {RunDeck.MinimumSize}.",
            static () => RestoreFixture.Started().WithDeck(static deck => deck with { Cards = [.. deck.Cards.Take(RunDeck.MinimumSize - 1)] })),
        RestoreCase.OnMap("next run-card ID below the first", $"next run-card ID is 0; IDs count up from {RunCardEntry.FirstRunCardId}",
            static () => RestoreFixture.Started().WithDeck(static deck => deck with { NextRunCardId = 0 })),
        RestoreCase.OnMap("deck card ID below the first", $"Saved deck card 0 has an ID below {RunCardEntry.FirstRunCardId}, the first one given out.",
            static () => RestoreFixture.StartedWithFirstCard(static card => card with { RunCardId = 0 })),
        RestoreCase.OnMap("deck card ID not yet given out", $"has an ID not yet given out; the next one is {RestoreFixture.Started().Deck.NextRunCardId}.",
            static () => RestoreFixture.StartedWithFirstCard(static card => card with { RunCardId = RestoreFixture.Started().Deck.NextRunCardId })),
        RestoreCase.OnMap("deck card ID held twice", $"Saved deck holds run-card ID {RunCardEntry.FirstRunCardId + 1} twice.",
            static () => RestoreFixture.StartedWithFirstCard(static card => card with { RunCardId = RunCardEntry.FirstRunCardId + 1 })),
        RestoreCase.OnMap("commander carrying too many items", $"Saved commander carries {RunLoadout.MaxItemsPerUnit + 1} items; a unit carries at most {RunLoadout.MaxItemsPerUnit}.",
            static () => RestoreFixture.Started().WithLoadout(static loadout => loadout with { CommanderItems = [.. TooManyItems()] })),
        RestoreCase.OnMap("card carrying too many items", $"carries {RunLoadout.MaxItemsPerUnit + 1} items; a unit carries at most {RunLoadout.MaxItemsPerUnit}.",
            static () => RestoreFixture.StartedWithFirstCard(static card => card with { EquippedItemIds = TooManyItems() })),
        RestoreCase.OnMap("relic owned twice", "Saved run owns a relic twice.",
            static () => RestoreFixture.Started().WithLoadout(static loadout => loadout with { Relics = [RestoreContent.StartingRelic, RestoreContent.StartingRelic] })),
        RestoreCase.OnMap("card offered twice in the history", "Saved offer history holds a card twice.",
            static () => RestoreFixture.Started().WithOffers(static offers => offers with { RecentlyOffered = [RestoreContent.FactionUnit, RestoreContent.FactionUnit] })),
        RestoreCase.OnMap("offer history longer than kept", $"Saved offer history holds {CardOfferHistory.MaxRecentlyOffered + 1} cards; it keeps the latest",
            static () => RestoreFixture.Started().WithOffers(static offers => offers with { RecentlyOffered = [.. Enumerable.Range(0, CardOfferHistory.MaxRecentlyOffered + 1).Select(static i => new CardDefId($"card_{i}"))] }))
    ];

    public static TheoryData<string> CaseNames() => new(Cases.Select(static c => c.Name));

    [Theory]
    [MemberData(nameof(CaseNames))]
    public void TheRestoreRefusesAStateNoRunReaches(string caseName) => Cases.Single(c => c.Name == caseName).AssertRefused();

    private static IReadOnlyList<ItemDefId> TooManyItems() => [.. Enumerable.Repeat(RestoreContent.Item, RunLoadout.MaxItemsPerUnit + 1)];
}
