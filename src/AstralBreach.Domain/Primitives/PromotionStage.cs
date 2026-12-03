namespace AstralBreach.Domain.Primitives;

/// <summary>
/// Where a unit stands on its promotion path, in the order it climbs it. A unit's tier maps to a stage in one place,
/// <see cref="PromotionTiers.StageOf"/>.
/// </summary>
public enum PromotionStage
{
    /// <summary>The tier a unit starts at, before any promotion.</summary>
    Base = 0,

    /// <summary>After the first promotion, which unlocks the movement archetype's bonus and augment.</summary>
    Veteran = 1,

    /// <summary>After the second promotion, which unlocks the apex bonus and augment.</summary>
    Apex = 2,

    /// <summary>A third promotion or more: nothing new unlocks, but abilities hit harder.</summary>
    PastApex = 3
}
