using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// What a Forge Camp's rolled Ascension tribute costs in Salvage and Commander Hull to reach <paramref name="TargetTier"/>,
/// and whether the run's current resources cover it.
/// </summary>
public sealed record ForgeAscensionTierPriceSnapshot(
    int TargetTier,
    int SalvageCost,
    int HullHpCost,
    int MaxHpCost,
    bool CanAffordResources)
{
    public PromotionStage TargetStage => PromotionTiers.StageOf(TargetTier);
}
