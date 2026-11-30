using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>The pause between two acts: what the cleared act granted, and the relics on offer before moving on.</summary>
public sealed record ActTransitionSnapshot(
    int CompletedActNumber,
    int NextActNumber,
    ActTransitionAwardsSnapshot Awards,
    IReadOnlyList<RelicDefId> RelicChoices,
    RelicDefId? ClaimedRelicId,
    CosmeticDefId? CosmeticReward);
