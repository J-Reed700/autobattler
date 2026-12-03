using System.Collections.Immutable;
using AstralBreach.Application.Ports;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run.Picking;

namespace AstralBreach.BalanceRunner.Progression;

/// <summary>The cards and relics a drafted run can be offered.</summary>
internal static class DraftPools
{
    /// <summary>The cards a reward offers the commander, ordered by id; a commander with none throws.</summary>
    public static ImmutableArray<CardDefId> CardsFor(IContentCatalog catalog, CommanderDefinition commander)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(commander);
        ImmutableArray<CardDefId> pool =
        [
            .. catalog.Cards.Values
                .Where(c => OfferableCards.IsOfferedTo(c, commander.FactionTag))
                .OrderBy(c => c.Id.Value, StringComparer.Ordinal)
                .Select(c => c.Id)
        ];

        return pool.IsEmpty
            ? throw new InvalidOperationException($"Commander '{commander.Id}' has no card to draft, so a drafted run could not grow its deck.")
            : pool;
    }

    /// <summary>Every relic, ordered by id.</summary>
    public static ImmutableArray<RelicDefinition> Relics(IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        return [.. catalog.Relics.Values.OrderBy(r => r.Id.Value, StringComparer.Ordinal)];
    }
}
