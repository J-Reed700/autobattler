using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

public sealed record ArmoryRelayState(
    IReadOnlyList<ItemDefId> GearChoices,
    IReadOnlyList<CardDefId> RequisitionCards,
    int RequisitionUpgradeLevel)
{
    /// <summary>The starting tier a requisitioned card joins the deck at: the armory never promotes its cards.</summary>
    public const int RequisitionStartingTier = PromotionTiers.Base;
}
