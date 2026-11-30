using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// The spoils waiting after a won battle. <see cref="CardUpgradeLevels"/> holds the upgrade level each card choice drops
/// with, one per choice, in the same order.
/// </summary>
public sealed record BattleRewardState(
    int SalvageReward,
    IReadOnlyList<CardDefId> CardChoices,
    RelicDefId? RelicReward,
    bool CardClaimed,
    bool RelicClaimed,
    ItemDefId? ItemReward,
    bool ItemClaimed,
    IReadOnlyList<int> CardUpgradeLevels,
    bool AllowBothMajorSpoils,
    CosmeticDefId? CosmeticReward,
    bool CosmeticClaimed)
{
    /// <summary>The upgrade level the card offered at <paramref name="choiceIndex"/> drops with.</summary>
    public int CardUpgradeLevel(int choiceIndex) => CardUpgradeLevels[choiceIndex];
}
