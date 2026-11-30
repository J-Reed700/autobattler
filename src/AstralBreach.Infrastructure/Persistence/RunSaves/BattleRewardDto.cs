using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Infrastructure.Persistence.RunSaves;

/// <summary>
/// Save-file shape of a <see cref="BattleRewardState"/>, the spoils waiting after a won battle.
/// </summary>
internal sealed class BattleRewardDto
{
    public required int SalvageReward { get; init; }
    public required IReadOnlyList<CardDefId> CardChoices { get; init; }
    public required RelicDefId? RelicReward { get; init; }
    public required bool CardClaimed { get; init; }
    public required bool RelicClaimed { get; init; }
    public required ItemDefId? ItemReward { get; init; }
    public required bool ItemClaimed { get; init; }
    public required IReadOnlyList<int> CardUpgradeLevels { get; init; }
    public required bool AllowBothMajorSpoils { get; init; }
    public required CosmeticDefId? CosmeticReward { get; init; }
    public required bool CosmeticClaimed { get; init; }

    public static BattleRewardDto FromDomain(BattleRewardState reward)
    {
        ArgumentNullException.ThrowIfNull(reward);
        return new BattleRewardDto
        {
            SalvageReward = reward.SalvageReward,
            CardChoices = reward.CardChoices,
            RelicReward = reward.RelicReward,
            CardClaimed = reward.CardClaimed,
            RelicClaimed = reward.RelicClaimed,
            ItemReward = reward.ItemReward,
            ItemClaimed = reward.ItemClaimed,
            CardUpgradeLevels = reward.CardUpgradeLevels ?? [],
            AllowBothMajorSpoils = reward.AllowBothMajorSpoils,
            CosmeticReward = reward.CosmeticReward,
            CosmeticClaimed = reward.CosmeticClaimed
        };
    }

    public BattleRewardState ToDomain() => new(
        SalvageReward,
        CardChoices,
        RelicReward,
        CardClaimed,
        RelicClaimed,
        ItemReward,
        ItemClaimed,
        CardUpgradeLevels,
        AllowBothMajorSpoils,
        CosmeticReward,
        CosmeticClaimed);
}
