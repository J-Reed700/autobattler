using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>The pause between two acts: what the cleared act granted, the relics on offer, and which threshold it opens.</summary>
public sealed record ActTransitionSnapshot(
    int CompletedActNumber,
    int NextActNumber,
    ActTransitionAwardsSnapshot Awards,
    IReadOnlyList<RelicDefId> RelicChoices,
    RelicDefId? ClaimedRelicId,
    CosmeticDefId? CosmeticReward,
    ActTransitionThresholdSnapshot Threshold);
