using AstralBreach.Application.Ports;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Simulation;

/// <summary>
/// The level a card is drafted at. It mirrors the run's rule for a drafted card (<c>RunAggregate.ShouldAutoUpgradeDraftedCard</c>):
/// a Unit or Banner card enters the deck upgraded when the run owns a relic whose modifiers upgrade drafted units.
/// </summary>
internal sealed class DraftedCardUpgrade(IContentCatalog catalog)
{
    /// <summary>The upgrade level of <paramref name="cardId"/> drafted by a run that owns <paramref name="ownedRelics"/>.</summary>
    public int LevelFor(CardDefId cardId, IEnumerable<RelicDefId> ownedRelics)
    {
        ArgumentNullException.ThrowIfNull(ownedRelics);
        bool isUnitOrBanner = catalog.GetCard(cardId).CardType is CardType.Unit or CardType.Banner;
        bool ownsUpgradingRelic = ownedRelics.Any(id => catalog.GetRelic(id).Modifiers?.UpgradeDraftedUnits == true);

        return isUnitOrBanner && ownsUpgradingRelic ? CardInstance.UpgradedLevel : 0;
    }
}
