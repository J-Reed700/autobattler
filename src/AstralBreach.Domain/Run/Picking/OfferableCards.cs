using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run.Picking;

/// <summary>Which cards a reward can offer a commander, for the game's rewards and for anything that audits them.</summary>
public static class OfferableCards
{
    /// <summary>Whether any reward offers <paramref name="card"/>: a starter card only ever begins a deck.</summary>
    public static bool IsOffered(CardDefinition card)
    {
        ArgumentNullException.ThrowIfNull(card);
        return !card.IsStarter;
    }

    /// <summary>
    /// Whether a reward for a commander of faction <paramref name="commanderFactionTag"/> can offer <paramref name="card"/>:
    /// a non-starter card of the commander's faction or of none.
    /// </summary>
    public static bool IsOfferedTo(CardDefinition card, FactionTag commanderFactionTag) =>
        IsOfferedTo(card, new CommanderFaction(commanderFactionTag));

    internal static bool IsOfferedTo(CardDefinition card, CommanderFaction faction) =>
        IsOffered(card) && faction.Fits(card.FactionTag);
}
