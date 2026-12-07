using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Infrastructure.Persistence.RunSaves;

/// <summary>
/// Save-file shape of a <see cref="BattleRewardState"/>, the spoils waiting after a won battle. It stays flat: the
/// members of the card draft and of the major spoils are written beside the Salvage and the cosmetic.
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
    public required IReadOnlyList<int> CardStartingTiers { get; init; }
    public required bool AllowBothMajorSpoils { get; init; }
    public required CosmeticDefId? CosmeticReward { get; init; }

    public static BattleRewardDto FromDomain(BattleRewardState reward)
    {
        ArgumentNullException.ThrowIfNull(reward);
        CardDraft cards = reward.CardDraft;
        MajorSpoils spoils = reward.MajorSpoils;
        return new BattleRewardDto
        {
            SalvageReward = reward.SalvageReward,
            CardChoices = cards.Choices,
            RelicReward = spoils.Relic,
            CardClaimed = cards.Claimed,
            RelicClaimed = spoils.RelicClaimed,
            ItemReward = spoils.Item,
            ItemClaimed = spoils.ItemClaimed,
            CardUpgradeLevels = cards.UpgradeLevels,
            CardStartingTiers = cards.StartingTiers,
            AllowBothMajorSpoils = spoils.AllowBoth,
            CosmeticReward = reward.CosmeticReward
        };
    }

    public BattleRewardState ToDomain() => new(
        SalvageReward,
        new CardDraft(CardChoices, CardUpgradeLevels, CardStartingTiers, CardClaimed),
        new MajorSpoils(RelicReward, RelicClaimed, ItemReward, ItemClaimed, AllowBothMajorSpoils),
        CosmeticReward);
}
