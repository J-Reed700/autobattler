using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// The spoils of a won battle while the player claims them: the salvage it paid, the card draft, the major spoils and
/// the cosmetic, which is null when the battle didn't drop one. The cosmetic is not claimed: it joined the player's
/// collection when the battle completed.
/// </summary>
public sealed record BattleRewardSnapshot(
    int SalvageReward,
    IReadOnlyList<OfferedCardSnapshot> CardChoices,
    bool CardClaimed,
    MajorSpoilsSnapshot MajorSpoils,
    CosmeticDefId? Cosmetic);
