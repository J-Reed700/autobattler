using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

public sealed record BattleRewardState(
    int SalvageReward,
    IReadOnlyList<CardDefId> CardChoices,
    RelicDefId? RelicReward,
    bool CardClaimed,
    bool RelicClaimed,
    ItemDefId? ItemReward = null,
    bool ItemClaimed = false,
    IReadOnlyList<int>? CardUpgradeLevels = null,
    bool AllowBothMajorSpoils = false,
    CosmeticDefId? CosmeticReward = null,
    bool CosmeticClaimed = false);
