namespace AstralBreach.Application.Snapshots;

/// <summary>
/// What a Forge Camp's Ascension tribute costs in Salvage and Commander Hull to reach <paramref name="TargetTier"/>,
/// whether the run's current resources cover it, and what they would be once it is paid.
/// </summary>
public sealed record ForgeAscensionTierPriceSnapshot(
    int TargetTier,
    int SalvageCost,
    int HullHpCost,
    int MaxHpCost,
    bool CanAffordResources,
    ForgeAscensionResourcesSnapshot ResourcesAfter);
