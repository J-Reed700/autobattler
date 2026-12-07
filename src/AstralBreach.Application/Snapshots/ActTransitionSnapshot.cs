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
    ActTransitionKind Kind)
{
    /// <summary>Whether extraction is offered at this threshold instead of forcing onward.</summary>
    public bool CanExtract => Kind switch
    {
        ActTransitionKind.Standard => false,
        ActTransitionKind.BreachThreshold or ActTransitionKind.VoidPortal => true,
        _ => throw new ArgumentOutOfRangeException(nameof(Kind), Kind, "Unknown act transition kind.")
    };
}
