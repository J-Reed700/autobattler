using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>The shape, floor dimensions, milestone floors, sector spans, and required encounter tiers for an act's star-chart.</summary>
public sealed record ActMapSpec(
    ActMapShape Shape,
    int TotalFloors,
    int LanesPerFloor,
    int BossFloor,
    ActMapMilestones Milestones,
    ImmutableArray<ActMapSectorSpan> SectorSpans,
    ImmutableArray<EncounterTier> RequiredEncounterTiers)
{
    /// <summary>
    /// Whether the act's floors are rolled, so its paths are held to the pacing and density budgets. A fixed layout's
    /// floor roles are pinned by <see cref="FloorRoleConstraintRule"/> instead.
    /// </summary>
    public bool RollsFloors => Shape switch
    {
        ActMapShape.RolledStarChart => true,
        ActMapShape.MythicGauntlet or ActMapShape.VoidAscent => false,
        _ => throw new InvalidOperationException($"Undefined act map shape {Shape}.")
    };
}
