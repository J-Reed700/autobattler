using AstralBreach.Domain.Content;
using AstralBreach.Domain.Run.Picking;

using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>Whether a faction's commander finds every shelf of the Void Market stocked by a card pool.</summary>
public static class ShopShelfCoverage
{
    /// <summary>The shelves of a market for a commander of <paramref name="factionTag"/> that <paramref name="cards"/> cannot fill; none when all are filled.</summary>
    public static IReadOnlyList<ShopShelf> ShortShelves(IEnumerable<CardDefinition> cards, FactionTag factionTag)
    {
        ArgumentNullException.ThrowIfNull(cards);
        return [.. ShopCardShelves.Stock([.. cards], new CommanderFaction(factionTag)).ShortShelves()];
    }
}
