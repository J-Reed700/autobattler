using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// The spoils of a won battle while the player claims them. The relic, item and cosmetic are null when the
/// battle didn't drop one. The relic and the item are the major spoils: the player may take only one of them
/// unless AllowBothMajorSpoils is set. The cosmetic is not claimed: it joined the player's collection when the battle
/// completed.
/// </summary>
public sealed record BattleRewardSnapshot(
    int SalvageReward,
    IReadOnlyList<OfferedCardSnapshot> CardChoices,
    bool CardClaimed,
    ClaimableRewardSnapshot<RelicDefId>? Relic,
    ClaimableRewardSnapshot<ItemDefId>? Item,
    CosmeticDefId? Cosmetic,
    bool AllowBothMajorSpoils);
