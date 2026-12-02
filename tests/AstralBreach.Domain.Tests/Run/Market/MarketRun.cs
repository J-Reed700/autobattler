using AstralBreach.Domain.Run;
using AstralBreach.Domain.Tests.Run.Restore;

namespace AstralBreach.Domain.Tests.Run.Market;

/// <summary>Runs standing in a Void Market, restored from the fixture's run that has just entered one.</summary>
internal static class MarketRun
{
    /// <summary>A run in a Void Market holding <paramref name="salvage"/>.</summary>
    public static RunAggregate WithSalvage(int salvage) => Restored(RestoreFixture.AtShop().WithResources(resources => resources with { Salvage = salvage }));

    /// <summary>A run in a Void Market holding <paramref name="salvage"/>, whose deck is cut to its first <paramref name="deckSize"/> cards.</summary>
    public static RunAggregate WithSalvageAndDeckOf(int salvage, int deckSize) => Restored(RestoreFixture.AtShop()
        .WithDeck(deck => deck with { Cards = [.. deck.Cards.Take(deckSize)] })
        .WithResources(resources => resources with { Salvage = salvage }));

    /// <summary>A run in a Void Market with the salvage it entered with, whose deck is cut to its first <paramref name="deckSize"/> cards.</summary>
    public static RunAggregate WithDeckOf(int deckSize) =>
        Restored(RestoreFixture.AtShop().WithDeck(deck => deck with { Cards = [.. deck.Cards.Take(deckSize)] }));

    private static RunAggregate Restored(RunMemento memento) => RestoreFixture.Restore(memento, RestoreFixture.Map);
}
