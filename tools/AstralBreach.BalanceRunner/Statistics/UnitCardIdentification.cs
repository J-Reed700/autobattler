using AstralBreach.Application.Ports;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Statistics;

/// <summary>Names the unit each unit card deploys, so the unit report can name a unit by the one card that deploys it.</summary>
internal static class UnitCardIdentification
{
    /// <summary>The unit each card of <paramref name="unitCards"/> deploys, in card order.</summary>
    /// <exception cref="InvalidOperationException">A card deploys no unit, or two cards deploy the same unit.</exception>
    public static Dictionary<UnitDefId, UnitIdentity> Identify(IContentCatalog catalog, IEnumerable<CardDefinition> unitCards)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(unitCards);

        Dictionary<UnitDefId, UnitIdentity> units = [];
        Dictionary<UnitDefId, CardDefId> deployedBy = [];

        foreach (CardDefinition card in unitCards)
        {
            UnitDefId unitDefId = card.Play.DeployUnitDefId
                ?? throw new InvalidOperationException($"The {card.Play.CardType} card '{card.Id}' deploys no unit.");

            if (!deployedBy.TryAdd(unitDefId, card.Id))
            {
                throw new InvalidOperationException(
                    $"The cards '{deployedBy[unitDefId]}' and '{card.Id}' both deploy the unit '{unitDefId}', which the unit report would attribute to only one of them.");
            }

            units.Add(unitDefId, new UnitIdentity(unitDefId.Value, card.FactionTag.ToString().ToLowerInvariant(), catalog.GetUnit(unitDefId).Profile.UnitClass, card.Cost.Energy));
        }

        return units;
    }
}
