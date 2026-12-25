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
    /// <exception cref="KeyNotFoundException"><paramref name="cardId"/> is not in <see cref="RequisitionCards"/>.</exception>
    internal int StartingTierOf(CardDefId cardId)
    {
        for (int i = 0; i < RequisitionCards.Count; i++)
        {
            if (RequisitionCards[i] == cardId)
            {
                return StartingTier(i);
            }
        }

        throw new KeyNotFoundException($"Requisition card '{cardId.Value}' is not offered in this armory relay.");
    }
}
