using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

public sealed record ActTransitionState(
    int CompletedActNumber,
    int NextActNumber,
    int SalvageAwarded,
    int HpRestored,
    int MaxHpBonus,
    IReadOnlyList<RelicDefId> RelicChoices,
    RelicDefId? ClaimedRelicId = null,
    CosmeticDefId? CosmeticReward = null);
