using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// The spoils waiting after a won battle. Its <see cref="CosmeticReward"/>, an elite's trophy, is not claimed here: a
/// fight drops one cosmetic at most, so the player collects it when the battle completes.
/// </summary>
public sealed record BattleRewardState(int SalvageReward, CardDraft CardDraft, MajorSpoils MajorSpoils, CosmeticDefId? CosmeticReward);
