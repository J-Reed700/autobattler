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
    bool CosmeticClaimed = false)
{
    /// <summary>The upgrade level the card offered at <paramref name="choiceIndex"/> drops with; a reward without per-choice levels drops its cards unupgraded.</summary>
    public int CardUpgradeLevel(int choiceIndex) =>
        CardUpgradeLevels is not null && choiceIndex < CardUpgradeLevels.Count ? CardUpgradeLevels[choiceIndex] : 0;
}
