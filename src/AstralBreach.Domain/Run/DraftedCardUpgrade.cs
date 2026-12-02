using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// A drafted card joins the deck upgraded when it is a kind that takes a draft upgrade and an owned relic upgrades
/// drafted units. The run applies this to every card the player chooses into the deck.
/// </summary>
public static class DraftedCardUpgrade
{
    /// <summary>Whether a drafted card of <paramref name="cardType"/> joins upgraded while <paramref name="ownedRelics"/> are owned.</summary>
    public static bool Applies(CardType cardType, IEnumerable<RelicDefinition> ownedRelics)
    {
        ArgumentNullException.ThrowIfNull(ownedRelics);
        return RunCardKinds.TakesDraftUpgrade(cardType) && ownedRelics.Any(static relic => relic.Modifiers?.Run.UpgradeDraftedUnits == true);
    }
}
