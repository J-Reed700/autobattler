using System.Collections.Immutable;
using AstralBreach.Application.Ports;
using AstralBreach.BalanceRunner.Scenarios;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Progression;

/// <summary>The cards and relics a drafted run can be offered.</summary>
internal static class DraftPools
{
    /// <summary>The non-starter cards of the commander's faction and of no faction, ordered by id; a commander with none throws.</summary>
    public static ImmutableArray<CardDefId> CardsFor(IContentCatalog catalog, CommanderDefinition commander)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(commander);
        ImmutableArray<CardDefId> pool =
        [
            .. catalog.Cards.Values
                .Where(c => c.Rarity != CardRarity.Starter &&
                            (string.Equals(c.FactionTag, commander.FactionTag, StringComparison.OrdinalIgnoreCase) ||
                             CommanderRoster.IsNeutral(c.FactionTag)))
                .OrderBy(c => c.Id.Value, StringComparer.Ordinal)
                .Select(c => c.Id)
        ];

        return pool.IsEmpty
            ? throw new InvalidOperationException($"Commander '{commander.Id}' has no card to draft, so a drafted run could not grow its deck.")
            : pool;
    }

    /// <summary>The relics of <paramref name="rarity"/>, ordered by id.</summary>
    public static ImmutableArray<RelicDefId> RelicsOf(IContentCatalog catalog, RelicRarity rarity)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        return
        [
            .. catalog.Relics.Values
                .Where(r => r.Rarity == rarity)
                .OrderBy(r => r.Id.Value, StringComparer.Ordinal)
                .Select(r => r.Id)
        ];
    }
}
