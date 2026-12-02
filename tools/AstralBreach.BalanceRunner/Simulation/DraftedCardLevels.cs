using AstralBreach.Application.Ports;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.BalanceRunner.Simulation;

/// <summary>
/// The level a card is drafted at, by the run's own rule for a drafted card (<see cref="DraftedCardUpgrade"/>): a Unit or
/// Banner card enters the deck upgraded when the run owns a relic whose modifiers upgrade drafted units.
/// </summary>
internal sealed class DraftedCardLevels(IContentCatalog catalog)
{
    /// <summary>The upgrade level of <paramref name="cardId"/> drafted by a run that owns <paramref name="ownedRelics"/>.</summary>
    /// <exception cref="KeyNotFoundException">The catalog lacks the card or one of the relics.</exception>
    public int LevelFor(CardDefId cardId, IEnumerable<RelicDefId> ownedRelics)
    {
        ArgumentNullException.ThrowIfNull(ownedRelics);
        CardType cardType = catalog.GetCard(cardId).Play.CardType;
        RelicDefinition[] relics = [.. ownedRelics.Select(catalog.GetRelic)];

        return DraftedCardUpgrade.Applies(cardType, relics) ? CardInstance.UpgradedLevel : 0;
    }
}
