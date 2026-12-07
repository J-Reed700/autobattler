using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>The pause between two acts: what finishing the act awarded, and the boss relics on offer.</summary>
/// <param name="CompletedActNumber">The act just finished.</param>
/// <param name="NextActNumber">The act the run goes on to.</param>
/// <param name="Awards">What finishing the act awarded.</param>
/// <param name="RelicChoices">The boss relics on offer.</param>
/// <param name="ClaimedRelicId">The relic claimed; null until one is.</param>
/// <param name="CosmeticReward">The cosmetic the act's boss dropped; null when it dropped none.</param>
public sealed record ActTransitionState(
    int CompletedActNumber,
    int NextActNumber,
    ActTransitionAwards Awards,
    IReadOnlyList<RelicDefId> RelicChoices,
    RelicDefId? ClaimedRelicId,
    CosmeticDefId? CosmeticReward)
{
    /// <summary>Which threshold this transition represents (standard advance, Breach Threshold, or Void Portal).</summary>
    public ActTransitionKind Kind => RunActs.TransitionKindAfter(CompletedActNumber);

    /// <summary>Whether the player may extract here to claim victory instead of descending into <see cref="NextActNumber"/>.</summary>
    public bool CanExtract => RunActs.AllowsExtractionAfterBoss(CompletedActNumber);
}
