using AstralBreach.Application.Ports;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;
using RunDraftUpgrade = AstralBreach.Domain.Run.DraftedCardUpgrade;

namespace AstralBreach.BalanceRunner.Simulation;

/// <summary>
/// The level a card is drafted at, by the run's own rule for a drafted card (<see cref="RunDraftUpgrade"/>): a Unit or
/// Banner card enters the deck upgraded when the run owns a relic whose modifiers upgrade drafted units.
/// </summary>
internal sealed class DraftedCardUpgrade(IContentCatalog catalog)
{
    /// <summary>The upgrade level of <paramref name="cardId"/> drafted by a run that owns <paramref name="ownedRelics"/>.</summary>
    /// <exception cref="KeyNotFoundException">The catalog lacks the card or one of the relics.</exception>
    public int LevelFor(CardDefId cardId, IEnumerable<RelicDefId> ownedRelics)
    {
        ArgumentNullException.ThrowIfNull(ownedRelics);
        CardType cardType = catalog.GetCard(cardId).CardType;
        RelicDefinition[] relics = [.. ownedRelics.Select(catalog.GetRelic)];

        return RunDraftUpgrade.Applies(cardType, relics) ? CardInstance.UpgradedLevel : 0;
    }
}
