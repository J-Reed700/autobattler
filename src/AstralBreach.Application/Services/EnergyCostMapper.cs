using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;

namespace AstralBreach.Application.Services;

/// <summary>
/// Copies the card rules' Energy cost at an upgrade level, and what an upgrade would make a card, into the snapshots
/// screens show them from.
/// </summary>
internal static class EnergyCostMapper
{
    public static EnergyCostSnapshot AtUpgradeLevel(CardDefinition definition, int upgradeLevel) => new(
        CardInstance.CostAtUpgradeLevel(definition, upgradeLevel),
        definition.Cost.IsXCost,
        CardInstance.XBonusAtUpgradeLevel(definition, upgradeLevel));

    /// <summary>The Energy a card in battle costs at its upgrade level.</summary>
    public static EnergyCostSnapshot Of(CardInstance card) => AtUpgradeLevel(card.Definition, card.UpgradeLevel);

    /// <summary>The upgrade a card at <paramref name="upgradeLevel"/> can still take; null once it can take none.</summary>
    public static CardUpgradeSnapshot? UpgradeFrom(CardDefinition definition, int upgradeLevel) =>
        CardInstance.CanBeUpgradedFrom(upgradeLevel)
            ? new CardUpgradeSnapshot(CardInstance.UpgradedLevel, AtUpgradeLevel(definition, CardInstance.UpgradedLevel))
            : null;
}
