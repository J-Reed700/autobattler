using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

public sealed record ArmoryRelayState(
    IReadOnlyList<ItemDefId> GearChoices,
    IReadOnlyList<CardDefId> RequisitionCards,
    int RequisitionUpgradeLevel,
    IReadOnlyList<int> RequisitionStartingTiers)
{
    /// <summary>The starting deployment tier the requisition card offered at <paramref name="choiceIndex"/> joins with.</summary>
    public int StartingTier(int choiceIndex) => RequisitionStartingTiers[choiceIndex];

    /// <summary>The starting tier an offered requisition card joins with; a card offered twice joins with its first offer's.</summary>
    internal int StartingTierOf(CardDefId cardId) => StartingTier(RequisitionCards.ToList().IndexOf(cardId));
}
